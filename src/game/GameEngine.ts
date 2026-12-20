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
  private lanePositions: number[] = [-9, 0, 9]; // Left, Front (Center), Right
  private currentLaneIndex: number = 1; // Start in Center
  private targetPlayerX: number = 0;
  private playerX: number = 0;

  // Stats & Combat
  private playerStats: PlayerStats;
  private palaceMaxHealth: number = 1500;
  private palaceHealth: number = 1500;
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
  private totalEnemiesInWave: number = 14;
  private isSoftwareGl: boolean = false;
  private turrets: Array<{ mesh: THREE.Group; shootTimer: number; lane: number }> = [];

  constructor(container: HTMLDivElement, initialStats: PlayerStats, callbacks: GameCallbacks) {
    this.container = container;
    this.playerStats = { ...initialStats };
    this.callbacks = callbacks;
    this.palaceMaxHealth = 1500 + (this.playerStats.wave - 1) * 400;
    this.palaceHealth = this.palaceMaxHealth;

    this.initThree();
    this.initScene();
    this.initEventListeners();
  }

  private initThree() {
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
    this.renderer.toneMappingExposure = 1.35;
    this.renderer.shadowMap.enabled = !this.isSoftwareGl;
    this.renderer.shadowMap.type = THREE.PCFSoftShadowMap;

    this.container.appendChild(this.renderer.domElement);

    this.scene = new THREE.Scene();
    this.scene.background = new THREE.Color(0x020205);
    this.scene.fog = new THREE.FogExp2(0x020205, 0.0045);

    this.camera = new THREE.PerspectiveCamera(
      52,
      this.container.clientWidth / this.container.clientHeight,
      0.1,
      1000
    );
    // Elevated tactical perspective looking down at all 3 lanes and the dark-gold palace simultaneously
    this.camera.position.set(0, 36, 48);
    this.camera.lookAt(0, 4, -32);
  }

  private initScene() {
    const pmremGenerator = new THREE.PMREMGenerator(this.renderer);
    this.scene.environment = pmremGenerator.fromScene(new RoomEnvironment(), 0.04).texture;
    pmremGenerator.dispose();

    // Stormy dark lighting
    const ambientLight = new THREE.HemisphereLight(0x2d2d42, 0x0c0c14, 1.3);
    this.scene.add(ambientLight);

    const dirLight = new THREE.DirectionalLight(0xfff0e6, 2.8);
    dirLight.position.set(25, 65, 25);
    dirLight.castShadow = !this.isSoftwareGl;
    dirLight.shadow.mapSize.width = 2048;
    dirLight.shadow.mapSize.height = 2048;
    dirLight.shadow.camera.near = 0.5;
    dirLight.shadow.camera.far = 240;
    const d = 65;
    dirLight.shadow.camera.left = -d;
    dirLight.shadow.camera.right = d;
    dirLight.shadow.camera.top = d;
    dirLight.shadow.camera.bottom = -d;
    this.scene.add(dirLight);

    // Volumetric spotlight behind palace
    const spotLight = new THREE.SpotLight(0xd4af37, 12, 220, Math.PI / 3, 0.4, 1);
    spotLight.position.set(0, 45, -130);
    spotLight.target.position.set(0, 0, -45);
    this.scene.add(spotLight);
    this.scene.add(spotLight.target);

    // 1. Rocky Battleground & Glowing Lanes
    this.createBattleground();

    // 2. Imposing Gothic Dark-Gold Palace & Automated Turrets
    this.createCastle();

    // 3. Player Mech
    this.createPlayer();
  }

  private createBattleground() {
    const groundGeo = new THREE.PlaneGeometry(160, 300);
    const groundMat = new THREE.MeshStandardMaterial({
      color: 0x06060c,
      roughness: 0.9,
      metalness: 0.1,
    });
    const ground = new THREE.Mesh(groundGeo, groundMat);
    ground.rotation.x = -Math.PI / 2;
    ground.position.set(0, 0, -35);
    ground.receiveShadow = true;
    this.scene.add(ground);

    // Glowing golden lane divider lines (Left, Front/Center, Right)
    this.lanePositions.forEach((x) => {
      const lineGeo = new THREE.PlaneGeometry(0.9, 300);
      const lineMat = new THREE.MeshBasicMaterial({
        color: 0xd4af37,
        transparent: true,
        opacity: 0.4,
      });
      const line = new THREE.Mesh(lineGeo, lineMat);
      line.rotation.x = -Math.PI / 2;
      line.position.set(x, 0.08, -35);
      this.scene.add(line);
    });

    // Craters & barricades
    for (let i = 0; i < 18; i++) {
      const zPos = -140 + i * 16;
      this.createDebrisAndBarricades(-26, zPos);
      this.createDebrisAndBarricades(26, zPos);
    }
  }

  private createDebrisAndBarricades(x: number, z: number) {
    const group = new THREE.Group();
    const craterGeo = new THREE.RingGeometry(0.6, 2.8, 8);
    const craterMat = new THREE.MeshStandardMaterial({ color: 0x010103, roughness: 1 });
    const crater = new THREE.Mesh(craterGeo, craterMat);
    crater.rotation.x = -Math.PI / 2;
    group.add(crater);

    const barGeo = new THREE.BoxGeometry(3.5, 1.8, 1.2);
    const barMat = new THREE.MeshStandardMaterial({ color: 0x1c140c, roughness: 0.9 });
    const bar = new THREE.Mesh(barGeo, barMat);
    bar.position.set((Math.random() - 0.5) * 4, 0.9, (Math.random() - 0.5) * 4);
    bar.rotation.y = Math.random() * Math.PI;
    group.add(bar);

    group.position.set(x + (Math.random() - 0.5) * 6, 0.05, z);
    this.scene.add(group);
  }

  private createCastle() {
    this.castleGroup = new THREE.Group();

    const goldMaterial = new THREE.MeshPhysicalMaterial({
      color: 0x181305,
      emissive: 0xd4af37,
      emissiveIntensity: 0.35,
      metalness: 0.95,
      roughness: 0.15,
      clearcoat: 1.0,
    });

    // Non-boxy, multi-tiered Gothic Keep
    const baseKeepGeo = new THREE.BoxGeometry(44, 24, 28);
    const baseKeep = new THREE.Mesh(baseKeepGeo, goldMaterial);
    baseKeep.position.set(0, 12, -125);
    baseKeep.castShadow = true;
    baseKeep.receiveShadow = true;
    this.castleGroup.add(baseKeep);

    const upperKeepGeo = new THREE.BoxGeometry(30, 20, 20);
    const upperKeep = new THREE.Mesh(upperKeepGeo, goldMaterial);
    upperKeep.position.set(0, 32, -122);
    upperKeep.castShadow = true;
    this.castleGroup.add(upperKeep);

    // Gothic Spires & Automated Defense Turrets (Left, Front, Right)
    [-20, 0, 20].forEach((x, idx) => {
      const towerHeight = idx === 1 ? 58 : 46;
      const towerGeo = new THREE.CylinderGeometry(4.5, 6, towerHeight, 12);
      const tower = new THREE.Mesh(towerGeo, goldMaterial);
      tower.position.set(x, towerHeight / 2, -120);
      tower.castShadow = true;
      tower.receiveShadow = true;
      this.castleGroup.add(tower);

      // Spire Roof
      const roofGeo = new THREE.ConeGeometry(6.5, 18, 10);
      const roofMat = new THREE.MeshStandardMaterial({
        color: 0xd4af37,
        metalness: 0.9,
        roughness: 0.2,
      });
      const roof = new THREE.Mesh(roofGeo, roofMat);
      roof.position.set(x, towerHeight + 9, -120);
      roof.castShadow = true;
      this.castleGroup.add(roof);

      // Automated Turret on Tower
      const turretGroup = new THREE.Group();
      const tBaseGeo = new THREE.CylinderGeometry(2, 2.5, 3, 8);
      const tMat = new THREE.MeshStandardMaterial({ color: 0x0f0f15, metalness: 0.9, roughness: 0.2 });
      const tBase = new THREE.Mesh(tBaseGeo, tMat);
      tBase.position.set(0, towerHeight + 2, -120);
      turretGroup.add(tBase);

      const barrelGeo = new THREE.CylinderGeometry(0.35, 0.35, 4.5, 8);
      const barrelMat = new THREE.MeshStandardMaterial({ color: 0xff2200, emissive: 0xff1100, emissiveIntensity: 0.8 });
      const barrel = new THREE.Mesh(barrelGeo, barrelMat);
      barrel.rotation.x = Math.PI / 2;
      barrel.position.set(0, towerHeight + 2, -118);
      turretGroup.add(barrel);

      this.castleGroup.add(turretGroup);
      this.turrets.push({ mesh: turretGroup, shootTimer: Math.random() * 2, lane: idx });
    });

    // Glowing Arched Gate & Wall Torches
    const gateGeo = new THREE.BoxGeometry(14, 18, 3.5);
    const gateMat = new THREE.MeshStandardMaterial({
      color: 0xff2200,
      emissive: 0xff1100,
      emissiveIntensity: 0.9,
      roughness: 0.1,
    });
    const gate = new THREE.Mesh(gateGeo, gateMat);
    gate.position.set(0, 9, -111);
    this.castleGroup.add(gate);

    // Flickering torches along palace walls
    [-12, 12].forEach((x) => {
      const torchGeo = new THREE.SphereGeometry(0.6, 8, 8);
      const torchMat = new THREE.MeshBasicMaterial({ color: 0xff8800 });
      const torch = new THREE.Mesh(torchGeo, torchMat);
      torch.position.set(x, 15, -110);
      this.castleGroup.add(torch);
    });

    this.scene.add(this.castleGroup);
  }

  private createPlayer() {
    this.playerGroup = new THREE.Group();

    const hullGeo = new THREE.BoxGeometry(3, 1.4, 4.2);
    const hullMat = new THREE.MeshStandardMaterial({
      color: 0x0b1329,
      metalness: 0.9,
      roughness: 0.2,
    });
    const hull = new THREE.Mesh(hullGeo, hullMat);
    hull.position.y = 0.9;
    hull.castShadow = true;
    this.playerGroup.add(hull);

    const canopyGeo = new THREE.SphereGeometry(1.2, 16, 16, 0, Math.PI * 2, 0, Math.PI / 2);
    const canopyMat = new THREE.MeshPhysicalMaterial({
      color: 0x06b6d4,
      transmission: 0.95,
      opacity: 1,
      transparent: true,
      roughness: 0.1,
      ior: 1.6,
    });
    const canopy = new THREE.Mesh(canopyGeo, canopyMat);
    canopy.position.set(0, 1.3, -0.2);
    this.playerGroup.add(canopy);

    [-1.1, 1.1].forEach((x) => {
      const cannonGeo = new THREE.CylinderGeometry(0.24, 0.24, 3.8, 8);
      const cannonMat = new THREE.MeshStandardMaterial({
        color: 0x06b6d4,
        emissive: 0x06b6d4,
        emissiveIntensity: 0.8,
        metalness: 0.9,
        roughness: 0.1,
      });
      const cannon = new THREE.Mesh(cannonGeo, cannonMat);
      cannon.rotation.x = Math.PI / 2;
      cannon.position.set(x, 1.1, 0.7);
      this.playerGroup.add(cannon);
    });

    this.playerGroup.position.set(0, 0, 50);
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

    const projGeo = new THREE.CylinderGeometry(0.2, 0.2, 2, 8);
    const projMat = new THREE.MeshBasicMaterial({ color: 0x06b6d4 });
    const mesh = new THREE.Mesh(projGeo, projMat);
    mesh.rotation.x = Math.PI / 2;
    mesh.position.set(this.playerX, 1.2, this.playerGroup.position.z - 2);
    this.scene.add(mesh);

    this.projectiles.push({
      mesh,
      lane: this.currentLaneIndex,
      z: this.playerGroup.position.z - 2,
      speed: 95,
      isPlayer: true,
      damage: this.playerStats.damage,
    });

    soundManager.playLaser();
  }

  public triggerSpecialAbility(abilityType: 'laser' | 'shield' | 'emp') {
    if (abilityType === 'shield') {
      this.playerStats.shield = this.playerStats.maxShield;
      soundManager.playPowerup();
      this.createExplosion(this.playerGroup.position, 0x3b82f6, 25);
    } else if (abilityType === 'laser') {
      this.enemies.forEach((en) => {
        if (en.lane === this.currentLaneIndex) {
          en.health = 0;
          this.createExplosion(en.mesh.position, 0xd4af37, 35);
          this.playerStats.score += 300;
        }
      });
      soundManager.playExplosion();
    } else if (abilityType === 'emp') {
      this.palaceHealth = Math.max(0, this.palaceHealth - 350);
      this.enemies.forEach((en) => {
        en.health -= 70;
      });
      soundManager.playExplosion();
      this.createExplosion(new THREE.Vector3(0, 20, -115), 0xff3300, 60);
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

    this.playerX = THREE.MathUtils.damp(this.playerX, this.targetPlayerX, 18, delta);
    this.playerGroup.position.x = this.playerX;
    this.playerGroup.position.y = Math.sin(performance.now() * 0.004) * 0.25;

    this.waveTimer += delta;
    if (this.waveTimer > 1.6 && this.enemiesSpawnedInWave < this.totalEnemiesInWave) {
      this.waveTimer = 0;
      this.spawnEnemy();
      this.enemiesSpawnedInWave++;
    }

    if (this.enemiesSpawnedInWave >= this.totalEnemiesInWave && this.enemies.length === 0) {
      this.playerStats.wave++;
      this.enemiesSpawnedInWave = 0;
      this.totalEnemiesInWave += 5;
      this.palaceMaxHealth += 400;
      this.palaceHealth = this.palaceMaxHealth;
      this.callbacks.onSpawnWave(this.playerStats.wave);
      soundManager.playPowerup();
    }

    this.turrets.forEach((t) => {
      t.shootTimer += delta;
      if (t.shootTimer > 2.2) {
        t.shootTimer = 0;
        this.shootEnemyProjectile(t.lane, -110);
      }
    });

    for (let i = this.projectiles.length - 1; i >= 0; i--) {
      const p = this.projectiles[i];
      if (p.isPlayer) {
        p.z -= p.speed * delta;
        p.mesh.position.z = p.z;

        if (p.z <= -112 && Math.abs(p.lane - this.currentLaneIndex) < 0.7) {
          this.palaceHealth = Math.max(0, this.palaceHealth - p.damage);
          this.createExplosion(new THREE.Vector3(this.lanePositions[p.lane], 14, -112), 0xd4af37, 15);
          soundManager.playHit();
          this.scene.remove(p.mesh);
          this.projectiles.splice(i, 1);

          this.callbacks.onPalaceHealthChange(this.palaceHealth, this.palaceMaxHealth);

          if (this.palaceHealth <= 0) {
            this.callbacks.onGameOver(true, this.playerStats.score + 7000);
            this.isRunning = false;
            return;
          }
          continue;
        }

        let hitEnemy = false;
        for (let j = this.enemies.length - 1; j >= 0; j--) {
          const en = this.enemies[j];
          if (en.lane === p.lane && Math.abs(en.z - p.z) < 2.5) {
            en.health -= p.damage;
            hitEnemy = true;
            this.createExplosion(en.mesh.position, 0x06b6d4, 12);
            soundManager.playHit();

            if (en.health <= 0) {
              this.createExplosion(en.mesh.position, 0xff4400, 30);
              this.scene.remove(en.mesh);
              this.enemies.splice(j, 1);
              this.playerStats.score += 70;
              this.playerStats.credits += 30;
            }
            break;
          }
        }

        if (hitEnemy || p.z < -130) {
          this.scene.remove(p.mesh);
          this.projectiles.splice(i, 1);
        }
      } else {
        p.z += p.speed * delta;
        p.mesh.position.z = p.z;

        if (p.z >= 48 && p.lane === this.currentLaneIndex && Math.abs(p.z - 50) < 2.5) {
          if (this.playerStats.shield > 0) {
            this.playerStats.shield = Math.max(0, this.playerStats.shield - 25);
          } else {
            this.playerStats.health = Math.max(0, this.playerStats.health - 25);
          }
          this.createExplosion(this.playerGroup.position, 0xff0000, 20);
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

        if (p.z > 60) {
          this.scene.remove(p.mesh);
          this.projectiles.splice(i, 1);
        }
      }
    }

    for (let i = this.enemies.length - 1; i >= 0; i--) {
      const en = this.enemies[i];
      en.z += en.speed * delta;
      en.mesh.position.z = en.z;

      en.shootTimer += delta;
      if (en.shootTimer > 1.8 && en.z < 25) {
        en.shootTimer = 0;
        this.shootEnemyProjectile(en.lane, en.z);
      }

      if (en.z >= 48) {
        this.playerStats.health = Math.max(0, this.playerStats.health - 35);
        this.createExplosion(en.mesh.position, 0xff0000, 35);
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

    this.renderer.render(this.scene, this.camera);
  };

  private spawnEnemy() {
    const lane = Math.floor(Math.random() * 3);
    const x = this.lanePositions[lane];
    const z = -110;

    const group = new THREE.Group();
    const typeRand = Math.random();
    let maxHealth = 70;
    let speed = 17;

    if (typeRand > 0.6) {
      maxHealth = 160;
      speed = 12;
      const bodyGeo = new THREE.BoxGeometry(2.4, 2.4, 2.4);
      const mat = new THREE.MeshStandardMaterial({ color: 0xef4444, metalness: 0.85, roughness: 0.25 });
      const mesh = new THREE.Mesh(bodyGeo, mat);
      mesh.position.y = 1.2;
      group.add(mesh);
    } else {
      maxHealth = 50;
      speed = 22;
      const droneGeo = new THREE.ConeGeometry(1.4, 2.4, 6);
      const mat = new THREE.MeshStandardMaterial({ color: 0xf59e0b, metalness: 0.8, roughness: 0.2 });
      const mesh = new THREE.Mesh(droneGeo, mat);
      mesh.rotation.x = Math.PI;
      mesh.position.y = 1.2;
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
      type: typeRand > 0.6 ? 'mech' : 'drone',
      shootTimer: Math.random(),
    });
  }

  private shootEnemyProjectile(lane: number, z: number) {
    const projGeo = new THREE.SphereGeometry(0.38, 8, 8);
    const projMat = new THREE.MeshBasicMaterial({ color: 0xff3300 });
    const mesh = new THREE.Mesh(projGeo, projMat);
    mesh.position.set(this.lanePositions[lane], 1.5, z);
    this.scene.add(mesh);

    this.projectiles.push({
      mesh,
      lane,
      z,
      speed: 48,
      isPlayer: false,
      damage: 25,
    });
  }

  private createExplosion(pos: THREE.Vector3, color: number, count: number) {
    for (let i = 0; i < count; i++) {
      const pGeo = new THREE.BoxGeometry(0.4, 0.4, 0.4);
      const pMat = new THREE.MeshBasicMaterial({ color, transparent: true, opacity: 1 });
      const mesh = new THREE.Mesh(pGeo, pMat);
      mesh.position.copy(pos);
      this.scene.add(mesh);

      const velocity = new THREE.Vector3(
        (Math.random() - 0.5) * 20,
        Math.random() * 20,
        (Math.random() - 0.5) * 20
      );

      this.particles.push({
        mesh,
        velocity,
        life: 0,
        maxLife: 0.5 + Math.random() * 0.4,
      });
    }
  }
}
