import * as THREE from 'three';
import { RoomEnvironment } from 'three/examples/jsm/environments/RoomEnvironment.js';
import { PlayerStats } from '../types';
import { soundManager } from '../utils/audio';

export interface GameCallbacks {
  onUpdateStats: (stats: Partial<PlayerStats>) => void;
  onPalaceHealthChange: (health: number, maxHealth: number) => void;
  onGameOver: (victory: boolean, score: number) => void;
  onSpawnWave: (wave: number) => void;
}

export class GameEngine {
  private container: HTMLDivElement;
  private renderer!: THREE.WebGLRenderer;
  private scene!: THREE.Scene;
  private camera!: THREE.PerspectiveCamera;
  private callbacks: GameCallbacks;

  private isRunning: boolean = false;
  private animationFrameId: number = 0;
  private clock: THREE.Clock = new THREE.Clock();

  // Game entities
  private playerGroup!: THREE.Group;
  private castleGroup!: THREE.Group;
  private lanePositions: number[] = [-7, 0, 7]; // Left, Center, Right
  private currentLaneIndex: number = 1; // Start in Center
  private targetPlayerX: number = 0;
  private playerX: number = 0;

  // Stats & Combat
  private playerStats: PlayerStats;
  private palaceMaxHealth: number = 1000;
  private palaceHealth: number = 1000;
  private lastShotTime: number = 0;
  private enemies: Array<{
    mesh: THREE.Group;
    lane: number;
    z: number;
    speed: number;
    health: number;
    maxHealth: number;
    type: 'drone' | 'mech' | 'turret';
    shootTimer: number;
  }> = [];

  private projectiles: Array<{
    mesh: THREE.Mesh;
    lane: number;
    z: number;
    speed: number;
    isPlayer: boolean;
    damage: number;
  }> = [];

  private particles: Array<{
    mesh: THREE.Mesh;
    velocity: THREE.Vector3;
    life: number;
    maxLife: number;
  }> = [];

  private waveTimer: number = 0;
  private enemiesSpawnedInWave: number = 0;
  private totalEnemiesInWave: number = 10;
  private isSoftwareGl: boolean = false;

  constructor(container: HTMLDivElement, initialStats: PlayerStats, callbacks: GameCallbacks) {
    this.container = container;
    this.playerStats = { ...initialStats };
    this.callbacks = callbacks;
    this.palaceMaxHealth = 1000 + (this.playerStats.wave - 1) * 300;
    this.palaceHealth = this.palaceMaxHealth;

    this.initThree();
    this.initScene();
    this.initEventListeners();
  }

  private initThree() {
    // Software WebGL detection
    const canvas = document.createElement('canvas');
    const gl = canvas.getContext('webgl2');
    if (gl) {
      const ext = gl.getExtension('WEBGL_debug_renderer_info');
      const param = ext ? ext.UNMASKED_RENDERER_WEBGL : gl.RENDERER;
      const gpu = String(gl.getParameter(param));
      gl.getExtension('WEBGL_lose_context')?.loseContext();
      this.isSoftwareGl = /SwiftShader|llvmpipe|softpipe|Software|Basic Render/i.test(gpu);
    } else {
      this.isSoftwareGl = true;
    }

    this.renderer = new THREE.WebGLRenderer({
      antialias: !this.isSoftwareGl,
      powerPreference: 'high-performance',
      alpha: false,
    });
    this.renderer.setSize(this.container.clientWidth, this.container.clientHeight);
    this.renderer.setPixelRatio(this.isSoftwareGl ? 1 : Math.min(window.devicePixelRatio, 2));
    this.renderer.outputColorSpace = THREE.SRGBColorSpace;
    this.renderer.toneMapping = THREE.ACESFilmicToneMapping;
    this.renderer.toneMappingExposure = 1.2;
    this.renderer.shadowMap.enabled = !this.isSoftwareGl;
    this.renderer.shadowMap.type = THREE.PCFSoftShadowMap;

    this.container.appendChild(this.renderer.domElement);

    this.scene = new THREE.Scene();
    this.scene.background = new THREE.Color(0x050508);
    this.scene.fog = new THREE.FogExp2(0x050508, 0.007);

    this.camera = new THREE.PerspectiveCamera(
      60,
      this.container.clientWidth / this.container.clientHeight,
      0.1,
      1000
    );
    // Position camera behind player looking forward at the castle
    this.camera.position.set(0, 8, 75);
    this.camera.lookAt(0, 3, -20);
  }

  private initScene() {
    // Environment lighting
    const pmremGenerator = new THREE.PMREMGenerator(this.renderer);
    this.scene.environment = pmremGenerator.fromScene(new RoomEnvironment(), 0.04).texture;
    pmremGenerator.dispose();

    // Lights
    const ambientLight = new THREE.HemisphereLight(0x404060, 0x101015, 1.2);
    this.scene.add(ambientLight);

    const dirLight = new THREE.DirectionalLight(0xffeedd, 2.5);
    dirLight.position.set(30, 50, 30);
    dirLight.castShadow = !this.isSoftwareGl;
    dirLight.shadow.mapSize.width = 2048;
    dirLight.shadow.mapSize.height = 2048;
    dirLight.shadow.camera.near = 0.5;
    dirLight.shadow.camera.far = 200;
    const d = 50;
    dirLight.shadow.camera.left = -d;
    dirLight.shadow.camera.right = d;
    dirLight.shadow.camera.top = d;
    dirLight.shadow.camera.bottom = -d;
    this.scene.add(dirLight);

    const pointLight = new THREE.PointLight(0xd4af37, 5, 100);
    pointLight.position.set(0, 20, -90);
    this.scene.add(pointLight);

    // 1. Build Battleground Floor & Lanes
    this.createBattleground();

    // 2. Build Massive Dark-Gold Castle / Palace
    this.createCastle();

    // 3. Build Player Mech
    this.createPlayer();
  }

  private createBattleground() {
    // Ground plane
    const groundGeo = new THREE.PlaneGeometry(120, 250);
    const groundMat = new THREE.MeshStandardMaterial({
      color: 0x0a0a12,
      roughness: 0.8,
      metalness: 0.2,
    });
    const ground = new THREE.Mesh(groundGeo, groundMat);
    ground.rotation.x = -Math.PI / 2;
    ground.position.set(0, 0, -25);
    ground.receiveShadow = true;
    this.scene.add(ground);

    // Lane glow lines (Left, Center, Right)
    this.lanePositions.forEach((x) => {
      const lineGeo = new THREE.PlaneGeometry(0.6, 250);
      const lineMat = new THREE.MeshBasicMaterial({
        color: 0xd4af37,
        transparent: true,
        opacity: 0.25,
      });
      const line = new THREE.Mesh(lineGeo, lineMat);
      line.rotation.x = -Math.PI / 2;
      line.position.set(x, 0.05, -25);
      this.scene.add(line);
    });

    // Side walls / canyon pillars for cinematic outdoor battlefield
    for (let i = 0; i < 12; i++) {
      const zPos = -120 + i * 20;
      this.createCanyonPillar(-22, zPos);
      this.createCanyonPillar(22, zPos);
    }
  }

  private createCanyonPillar(x: number, z: number) {
    const height = 15 + Math.random() * 20;
    const pillarGeo = new THREE.BoxGeometry(6, height, 10);
    const pillarMat = new THREE.MeshStandardMaterial({
      color: 0x151520,
      roughness: 0.9,
      metalness: 0.1,
    });
    const pillar = new THREE.Mesh(pillarGeo, pillarMat);
    pillar.position.set(x, height / 2, z);
    pillar.castShadow = true;
    pillar.receiveShadow = true;
    this.scene.add(pillar);
  }

  private createCastle() {
    this.castleGroup = new THREE.Group();

    // Main Keep / Palace structure
    const keepGeo = new THREE.BoxGeometry(32, 28, 20);
    const goldMaterial = new THREE.MeshPhysicalMaterial({
      color: 0x221c08,
      emissive: 0xd4af37,
      emissiveIntensity: 0.2,
      metalness: 0.9,
      roughness: 0.2,
      clearcoat: 1.0,
    });
    const keep = new THREE.Mesh(keepGeo, goldMaterial);
    keep.position.set(0, 14, -105);
    keep.castShadow = true;
    keep.receiveShadow = true;
    this.castleGroup.add(keep);

    // Tall Towers (Left, Center, Right)
    [-14, 0, 14].forEach((x, idx) => {
      const towerHeight = idx === 1 ? 40 : 32;
      const towerGeo = new THREE.CylinderGeometry(4, 5, towerHeight, 8);
      const tower = new THREE.Mesh(towerGeo, goldMaterial);
      tower.position.set(x, towerHeight / 2, -100);
      tower.castShadow = true;
      tower.receiveShadow = true;
      this.castleGroup.add(tower);

      // Spire roof
      const roofGeo = new THREE.ConeGeometry(5.5, 12, 8);
      const roofMat = new THREE.MeshStandardMaterial({
        color: 0xd4af37,
        metalness: 0.8,
        roughness: 0.3,
      });
      const roof = new THREE.Mesh(roofGeo, roofMat);
      roof.position.set(x, towerHeight + 6, -100);
      roof.castShadow = true;
      this.castleGroup.add(roof);
    });

    // Scary Glowing Gate
    const gateGeo = new THREE.BoxGeometry(10, 14, 2);
    const gateMat = new THREE.MeshStandardMaterial({
      color: 0xff3300,
      emissive: 0xff1100,
      emissiveIntensity: 0.8,
      roughness: 0.2,
    });
    const gate = new THREE.Mesh(gateGeo, gateMat);
    gate.position.set(0, 7, -95);
    this.castleGroup.add(gate);

    this.scene.add(this.castleGroup);
  }

  private createPlayer() {
    this.playerGroup = new THREE.Group();

    // Mech Hull
    const hullGeo = new THREE.BoxGeometry(2.5, 1.2, 3.5);
    const hullMat = new THREE.MeshStandardMaterial({
      color: 0x1e293b,
      metalness: 0.8,
      roughness: 0.3,
    });
    const hull = new THREE.Mesh(hullGeo, hullMat);
    hull.position.y = 0.8;
    hull.castShadow = true;
    this.playerGroup.add(hull);

    // Cockpit Canopy (Glass)
    const canopyGeo = new THREE.SphereGeometry(1, 16, 16, 0, Math.PI * 2, 0, Math.PI / 2);
    const canopyMat = new THREE.MeshPhysicalMaterial({
      color: 0x06b6d4,
      transmission: 0.9,
      opacity: 1,
      transparent: true,
      roughness: 0.1,
      ior: 1.5,
    });
    const canopy = new THREE.Mesh(canopyGeo, canopyMat);
    canopy.position.set(0, 1.2, -0.2);
    this.playerGroup.add(canopy);

    // Dual Cannons
    [-0.9, 0.9].forEach((x) => {
      const cannonGeo = new THREE.CylinderGeometry(0.2, 0.2, 3, 8);
      const cannonMat = new THREE.MeshStandardMaterial({
        color: 0x06b6d4,
        emissive: 0x06b6d4,
        emissiveIntensity: 0.5,
        metalness: 0.9,
        roughness: 0.1,
      });
      const cannon = new THREE.Mesh(cannonGeo, cannonMat);
      cannon.rotation.x = Math.PI / 2;
      cannon.position.set(x, 1, 0.5);
      this.playerGroup.add(cannon);
    });

    // Engine glow thrusters
    [-0.8, 0.8].forEach((x) => {
      const thrusterGeo = new THREE.ConeGeometry(0.4, 1.5, 8);
      const thrusterMat = new THREE.MeshBasicMaterial({ color: 0x3b82f6 });
      const thruster = new THREE.Mesh(thrusterGeo, thrusterMat);
      thruster.rotation.x = Math.PI / 2;
      thruster.position.set(x, 0.8, 2);
      this.playerGroup.add(thruster);
    });

    this.playerGroup.position.set(0, 0, 60);
    this.scene.add(this.playerGroup);
  }

  private initEventListeners() {
    window.addEventListener('keydown', this.handleKeyDown);
  }

  private handleKeyDown = (e: KeyboardEvent) => {
    if (!this.isRunning) return;

    if (e.key === 'ArrowLeft' || e.key === 'a' || e.key === 'A') {
      this.switchLane(-1);
    } else if (e.key === 'ArrowRight' || e.key === 'd' || e.key === 'D') {
      this.switchLane(1);
    } else if (e.key === ' ' || e.key === 'ArrowUp' || e.key === 'w' || e.key === 'W') {
      this.shootPlayerProjectile();
    }
  };

  public switchLane(direction: number) {
    this.currentLaneIndex = Math.max(0, Math.min(2, this.currentLaneIndex + direction));
    this.targetPlayerX = this.lanePositions[this.currentLaneIndex];
    this.playerStats.lane = this.currentLaneIndex;
    soundManager.playClick();
  }

  public setLane(laneIndex: number) {
    if (laneIndex >= 0 && laneIndex <= 2) {
      this.currentLaneIndex = laneIndex;
      this.targetPlayerX = this.lanePositions[this.currentLaneIndex];
      this.playerStats.lane = this.currentLaneIndex;
      soundManager.playClick();
    }
  }

  public shootPlayerProjectile() {
    const now = performance.now();
    const interval = 1000 / this.playerStats.fireRate;
    if (now - this.lastShotTime < interval) return;
    this.lastShotTime = now;

    // Create projectile mesh
    const projGeo = new THREE.CylinderGeometry(0.15, 0.15, 1.5, 8);
    const projMat = new THREE.MeshBasicMaterial({ color: 0x06b6d4 });
    const mesh = new THREE.Mesh(projGeo, projMat);
    mesh.rotation.x = Math.PI / 2;
    mesh.position.set(this.playerX, 1, this.playerGroup.position.z - 2);
    this.scene.add(mesh);

    this.projectiles.push({
      mesh,
      lane: this.currentLaneIndex,
      z: this.playerGroup.position.z - 2,
      speed: 80,
      isPlayer: true,
      damage: this.playerStats.damage,
    });

    soundManager.playLaser();
  }

  public triggerSpecialAbility(abilityType: 'laser' | 'shield' | 'emp') {
    if (abilityType === 'shield') {
      this.playerStats.shield = this.playerStats.maxShield;
      soundManager.playPowerup();
      this.createExplosion(this.playerGroup.position, 0x3b82f6, 15);
    } else if (abilityType === 'laser') {
      // Clear all enemies in current lane
      this.enemies.forEach((en) => {
        if (en.lane === this.currentLaneIndex) {
          en.health = 0;
          this.createExplosion(en.mesh.position, 0xd4af37, 25);
          this.playerStats.score += 200;
        }
      });
      soundManager.playExplosion();
    } else if (abilityType === 'emp') {
      // Damage castle and all enemies
      this.palaceHealth = Math.max(0, this.palaceHealth - 250);
      this.enemies.forEach((en) => {
        en.health -= 50;
      });
      soundManager.playExplosion();
      this.createExplosion(new THREE.Vector3(0, 15, -100), 0xff3300, 40);
    }
    this.callbacks.onUpdateStats({ ...this.playerStats });
    this.callbacks.onPalaceHealthChange(this.palaceHealth, this.palaceMaxHealth);
  }

  public start() {
    if (this.isRunning) return;
    this.isRunning = true;
    this.clock.start();
    this.animate();
  }

  public pause() {
    this.isRunning = false;
    cancelAnimationFrame(this.animationFrameId);
  }

  public resume() {
    if (this.isRunning) return;
    this.isRunning = true;
    this.clock.start();
    this.animate();
  }

  public destroy() {
    this.isRunning = false;
    cancelAnimationFrame(this.animationFrameId);
    window.removeEventListener('keydown', this.handleKeyDown);
    if (this.renderer && this.renderer.domElement) {
      this.container.removeChild(this.renderer.domElement);
      this.renderer.dispose();
    }
  }

  public resize(width: number, height: number) {
    if (!this.camera || !this.renderer) return;
    this.camera.aspect = width / height;
    this.camera.updateProjectionMatrix();
    this.renderer.setSize(width, height);
  }

  private animate = () => {
    if (!this.isRunning) return;
    this.animationFrameId = requestAnimationFrame(this.animate);

    const delta = this.clock.getDelta();

    // 1. Smooth Player Lane Movement
    this.playerX = THREE.MathUtils.damp(this.playerX, this.targetPlayerX, 15, delta);
    this.playerGroup.position.x = this.playerX;

    // Subtle floating animation for player
    this.playerGroup.position.y = Math.sin(performance.now() * 0.005) * 0.2;

    // 2. Wave / Enemy Spawning
    this.waveTimer += delta;
    if (this.waveTimer > 2.0 && this.enemiesSpawnedInWave < this.totalEnemiesInWave) {
      this.waveTimer = 0;
      this.spawnEnemy();
      this.enemiesSpawnedInWave++;
    }

    // Check wave completion
    if (this.enemiesSpawnedInWave >= this.totalEnemiesInWave && this.enemies.length === 0) {
      // Wave completed! Proceed to Shop or Next Wave
      this.playerStats.wave++;
      this.enemiesSpawnedInWave = 0;
      this.totalEnemiesInWave += 5;
      this.palaceMaxHealth += 300;
      this.palaceHealth = this.palaceMaxHealth;
      this.callbacks.onSpawnWave(this.playerStats.wave);
      soundManager.playPowerup();
    }

    // 3. Update Projectiles
    for (let i = this.projectiles.length - 1; i >= 0; i--) {
      const p = this.projectiles[i];
      if (p.isPlayer) {
        p.z -= p.speed * delta;
        p.mesh.position.z = p.z;

        // Check collision with Castle
        if (p.z <= -95 && Math.abs(p.lane - this.currentLaneIndex) < 0.5) {
          this.palaceHealth = Math.max(0, this.palaceHealth - p.damage);
          this.createExplosion(new THREE.Vector3(this.lanePositions[p.lane], 10, -95), 0xd4af37, 10);
          soundManager.playHit();
          this.scene.remove(p.mesh);
          this.projectiles.splice(i, 1);

          this.callbacks.onPalaceHealthChange(this.palaceHealth, this.palaceMaxHealth);

          if (this.palaceHealth <= 0) {
            this.callbacks.onGameOver(true, this.playerStats.score + 5000);
            this.isRunning = false;
            return;
          }
          continue;
        }

        // Check collision with Enemies
        let hitEnemy = false;
        for (let j = this.enemies.length - 1; j >= 0; j--) {
          const en = this.enemies[j];
          if (en.lane === p.lane && Math.abs(en.z - p.z) < 2.5) {
            en.health -= p.damage;
            hitEnemy = true;
            this.createExplosion(en.mesh.position, 0x06b6d4, 8);
            soundManager.playHit();

            if (en.health <= 0) {
              this.createExplosion(en.mesh.position, 0xff5500, 20);
              this.scene.remove(en.mesh);
              this.enemies.splice(j, 1);
              this.playerStats.score += 50;
              this.playerStats.credits += 20;
            }
            break;
          }
        }

        if (hitEnemy || p.z < -110) {
          this.scene.remove(p.mesh);
          this.projectiles.splice(i, 1);
        }
      } else {
        // Enemy projectile moving towards player
        p.z += p.speed * delta;
        p.mesh.position.z = p.z;

        if (p.z >= 55 && p.lane === this.currentLaneIndex && Math.abs(p.z - 60) < 3) {
          // Hit player!
          if (this.playerStats.shield > 0) {
            this.playerStats.shield = Math.max(0, this.playerStats.shield - 20);
          } else {
            this.playerStats.health = Math.max(0, this.playerStats.health - 20);
          }
          this.createExplosion(this.playerGroup.position, 0xff0000, 15);
          soundManager.playHit();
          this.callbacks.onUpdateStats({ ...this.playerStats });

          this.scene.remove(p.mesh);
          this.projectiles.splice(i, 1);

          if (this.playerStats.health <= 0) {
            this.callbacks.onGameOver(false, this.playerStats.score);
            this.isRunning = false;
            return;
          }
          continue;
        }

        if (p.z > 70) {
          this.scene.remove(p.mesh);
          this.projectiles.splice(i, 1);
        }
      }
    }

    // 4. Update Enemies
    for (let i = this.enemies.length - 1; i >= 0; i--) {
      const en = this.enemies[i];
      en.z += en.speed * delta;
      en.mesh.position.z = en.z;

      // Enemy shooting
      en.shootTimer += delta;
      if (en.shootTimer > 2.0 && en.z < 30) {
        en.shootTimer = 0;
        this.shootEnemyProjectile(en.lane, en.z);
      }

      // Check if enemy reached player
      if (en.z >= 58) {
        this.playerStats.health = Math.max(0, this.playerStats.health - 30);
        this.createExplosion(en.mesh.position, 0xff0000, 25);
        soundManager.playExplosion();
        this.callbacks.onUpdateStats({ ...this.playerStats });

        this.scene.remove(en.mesh);
        this.enemies.splice(i, 1);

        if (this.playerStats.health <= 0) {
          this.callbacks.onGameOver(false, this.playerStats.score);
          this.isRunning = false;
          return;
        }
      }
    }

    // 5. Update Particles
    for (let i = this.particles.length - 1; i >= 0; i--) {
      const pt = this.particles[i];
      pt.life += delta;
      if (pt.life >= pt.maxLife) {
        this.scene.remove(pt.mesh);
        this.particles.splice(i, 1);
      } else {
        pt.mesh.position.addScaledVector(pt.velocity, delta);
        (pt.mesh.material as THREE.MeshBasicMaterial).opacity = 1 - pt.life / pt.maxLife;
      }
    }

    // Castle idle animation (subtle glow pulsing)
    if (this.castleGroup) {
      const pulse = Math.sin(performance.now() * 0.003) * 0.1 + 0.2;
      const keepMesh = this.castleGroup.children[0] as THREE.Mesh;
      if (keepMesh && keepMesh.material) {
        (keepMesh.material as THREE.MeshPhysicalMaterial).emissiveIntensity = pulse;
      }
    }

    this.renderer.render(this.scene, this.camera);
  };

  private spawnEnemy() {
    const lane = Math.floor(Math.random() * 3);
    const x = this.lanePositions[lane];
    const z = -90;

    const group = new THREE.Group();
    const typeRand = Math.random();
    let type: 'drone' | 'mech' | 'turret' = 'drone';
    let maxHealth = 50;
    let speed = 15;

    if (typeRand > 0.7) {
      type = 'mech';
      maxHealth = 120;
      speed = 10;
      // Mech geometry
      const bodyGeo = new THREE.BoxGeometry(2, 2, 2);
      const mat = new THREE.MeshStandardMaterial({ color: 0xef4444, metalness: 0.8, roughness: 0.3 });
      const mesh = new THREE.Mesh(bodyGeo, mat);
      mesh.position.y = 1;
      group.add(mesh);
    } else {
      type = 'drone';
      maxHealth = 40;
      speed = 18;
      // Drone geometry
      const droneGeo = new THREE.ConeGeometry(1.2, 2, 6);
      const mat = new THREE.MeshStandardMaterial({ color: 0xf59e0b, metalness: 0.7, roughness: 0.2 });
      const mesh = new THREE.Mesh(droneGeo, mat);
      mesh.rotation.x = Math.PI;
      mesh.position.y = 1;
      group.add(mesh);
    }

    group.position.set(x, 0, z);
    this.scene.add(group);

    this.enemies.push({
      mesh: group,
      lane,
      z,
      speed,
      health: maxHealth,
      maxHealth,
      type,
      shootTimer: Math.random(),
    });
  }

  private shootEnemyProjectile(lane: number, z: number) {
    const projGeo = new THREE.SphereGeometry(0.3, 8, 8);
    const projMat = new THREE.MeshBasicMaterial({ color: 0xef4444 });
    const mesh = new THREE.Mesh(projGeo, projMat);
    mesh.position.set(this.lanePositions[lane], 1, z);
    this.scene.add(mesh);

    this.projectiles.push({
      mesh,
      lane,
      z,
      speed: 40,
      isPlayer: false,
      damage: 20,
    });
  }

  private createExplosion(pos: THREE.Vector3, color: number, count: number) {
    for (let i = 0; i < count; i++) {
      const pGeo = new THREE.BoxGeometry(0.3, 0.3, 0.3);
      const pMat = new THREE.MeshBasicMaterial({ color, transparent: true, opacity: 1 });
      const mesh = new THREE.Mesh(pGeo, pMat);
      mesh.position.copy(pos);
      this.scene.add(mesh);

      const velocity = new THREE.Vector3(
        (Math.random() - 0.5) * 15,
        Math.random() * 15,
        (Math.random() - 0.5) * 15
      );

      this.particles.push({
        mesh,
        velocity,
        life: 0,
        maxLife: 0.4 + Math.random() * 0.4,
      });
    }
  }
}
