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
  private torchLights: THREE.PointLight[] = [];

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
    this.scene.fog = new THREE.FogExp2(0x24160d, 0.0085);

    this.camera = new THREE.PerspectiveCamera(
      52,
      this.container.clientWidth / this.container.clientHeight,
      0.1,
      1000
    );
    // Elevated tactical perspective looking down at all 3 lanes and the dark-gold palace simultaneously
    this.camera.position.set(0, 48, 70);
    this.camera.lookAt(0, 10, -48);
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
    const canvas = document.createElement('canvas');
    canvas.width = 512; canvas.height = 512;
    const ctx = canvas.getContext('2d')!;
    ctx.fillStyle = '#17151a'; ctx.fillRect(0, 0, 512, 512);
    for (let i = 0; i < 1800; i++) {
      const x = Math.random() * 512, y = Math.random() * 512;
      const r = Math.random() * 5 + 1;
      ctx.fillStyle = Math.random() > 0.5 ? 'rgba(105,91,79,.18)' : 'rgba(0,0,0,.28)';
      ctx.beginPath(); ctx.ellipse(x, y, r * 1.8, r, Math.random(), 0, Math.PI * 2); ctx.fill();
    }
    for (let i = 0; i < 75; i++) {
      const x = Math.random() * 512, y = Math.random() * 512;
      ctx.strokeStyle = 'rgba(3,3,5,.5)'; ctx.lineWidth = 1 + Math.random() * 2;
      ctx.beginPath(); ctx.moveTo(x, y); ctx.lineTo(x + (Math.random() - .5) * 65, y + Math.random() * 50); ctx.stroke();
    }
    const texture = new THREE.CanvasTexture(canvas);
    texture.wrapS = texture.wrapT = THREE.RepeatWrapping; texture.repeat.set(5, 9);
    const ground = new THREE.Mesh(new THREE.PlaneGeometry(160, 300), new THREE.MeshStandardMaterial({ map: texture, color: 0x282329, roughness: 1, metalness: .02 }));
    ground.rotation.x = -Math.PI / 2; ground.position.set(0, 0, -35); ground.receiveShadow = true; this.scene.add(ground);

    const laneColors = [0x168cff, 0xe7a92d, 0xe52f4b];
    const laneXs = [-9, 0, 9];
    laneXs.forEach((x, i) => {
      const tint = new THREE.Mesh(new THREE.PlaneGeometry(7.5, 292), new THREE.MeshBasicMaterial({ color: laneColors[i], transparent: true, opacity: .055, depthWrite: false }));
      tint.rotation.x = -Math.PI / 2; tint.position.set(x, .025, -35); this.scene.add(tint);
      [-3.6, 3.6].forEach(offset => {
        const line = new THREE.Mesh(new THREE.PlaneGeometry(.13, 292), new THREE.MeshBasicMaterial({ color: laneColors[i], transparent: true, opacity: .88 }));
        line.rotation.x = -Math.PI / 2; line.position.set(x + offset, .09, -35); this.scene.add(line);
      });
      if (i !== 1) {
        for (let z = -125; z < 42; z += 28) {
          const barrier = new THREE.Group();
          const base = new THREE.Mesh(new THREE.CylinderGeometry(.7, 1.1, .5, 6), new THREE.MeshStandardMaterial({ color: 0x151922, metalness: .8, roughness: .3 }));
          base.position.y = .25; barrier.add(base);
          const beam = new THREE.Mesh(new THREE.CylinderGeometry(.12, .12, 3.2, 8), new THREE.MeshBasicMaterial({ color: laneColors[i], transparent: true, opacity: .65 }));
          beam.position.y = 1.9; barrier.add(beam);
          const halo = new THREE.PointLight(laneColors[i], 1.2, 7); halo.position.y = 2; barrier.add(halo);
          barrier.position.set(x + (i === 0 ? -4.5 : 4.5), 0, z); this.scene.add(barrier);
        }
      }
    });
    for (let i = 0; i < 28; i++) this.createDebrisAndBarricades(i % 2 ? -25 : 25, -145 + i * 7.5);
  }

  private createDebrisAndBarricades(x: number, z: number) {
    const group = new THREE.Group();
    const craterMat = new THREE.MeshStandardMaterial({ color: 0x080707, roughness: 1 });
    const craterBowl = new THREE.Mesh(new THREE.CylinderGeometry(2.8, 1.15, .42, 12, 1, false), craterMat);
    craterBowl.position.y = -.12;
    craterBowl.scale.set(1, 1, .78);
    group.add(craterBowl);
    const craterRim = new THREE.Mesh(new THREE.TorusGeometry(2.25, .28, 6, 12), new THREE.MeshStandardMaterial({ color: 0x383027, roughness: 1 }));
    craterRim.rotation.x = -Math.PI / 2;
    craterRim.scale.set(1.15, .8, 1);
    craterRim.position.y = .12;
    group.add(craterRim);

    // Low sandbag berms and rough timber cover along the outer lane edges.
    for (let i = 0; i < 3; i++) {
      const bag = new THREE.Mesh(new THREE.SphereGeometry(.62, 8, 6), new THREE.MeshStandardMaterial({ color: 0x51402b, roughness: 1 }));
      bag.scale.set(1.55, .72, .82);
      bag.position.set(-2.1 + i * 1.35, .48, 2.1);
      group.add(bag);
    }
    const woodMat = new THREE.MeshStandardMaterial({ color: 0x302014, roughness: .96 });
    const beam = new THREE.Mesh(new THREE.BoxGeometry(4.8, .32, .42), woodMat);
    beam.position.set(0, 1.05, -2.25);
    beam.rotation.y = (Math.random() - .5) * .28;
    group.add(beam);
    for (const bx of [-1.75, 1.75]) {
      const post = new THREE.Mesh(new THREE.BoxGeometry(.28, 1.45, .34), woodMat);
      post.position.set(bx, .72, -2.25);
      group.add(post);
    }
    group.position.set(x + (Math.random() - .5) * 2, .04, z);
    this.scene.add(group);
  }

  private createCastle() {
    this.castleGroup = new THREE.Group();
    const stone = new THREE.MeshStandardMaterial({ color: 0x21180f, metalness: .62, roughness: .58 });
    const bronze = new THREE.MeshStandardMaterial({ color: 0x765022, metalness: .86, roughness: .3, emissive: 0x281605, emissiveIntensity: .42 });
    const glass = new THREE.MeshStandardMaterial({ color: 0xffb64b, emissive: 0xff7a18, emissiveIntensity: 2.5, roughness: .2 });
    const wall = new THREE.Mesh(new THREE.BoxGeometry(78, 25, 12), stone);
    wall.position.set(0, 12.5, -126); wall.castShadow = true; this.castleGroup.add(wall);
    const upper = new THREE.Mesh(new THREE.BoxGeometry(48, 18, 12), stone);
    upper.position.set(0, 33, -126); upper.castShadow = true; this.castleGroup.add(upper);

    // Wall battlements: repeated merlons along the parapet.
    for (let x = -38; x <= 38; x += 4) {
      const merlon = new THREE.Mesh(new THREE.BoxGeometry(2.2, 3.8, 3.2), bronze);
      merlon.position.set(x, 27.2, -126); this.castleGroup.add(merlon);
    }
    for (let x = -22; x <= 22; x += 4) {
      const merlon = new THREE.Mesh(new THREE.BoxGeometry(2.1, 3.2, 3), bronze);
      merlon.position.set(x, 42.5, -126); this.castleGroup.add(merlon);
    }

    const arch = new THREE.Mesh(new THREE.TorusGeometry(9, 1.35, 12, 32, Math.PI), bronze);
    arch.position.set(0, 12, -118); arch.rotation.z = Math.PI; this.castleGroup.add(arch);
    const gateGlow = new THREE.Mesh(new THREE.PlaneGeometry(15, 19), new THREE.MeshBasicMaterial({ color: 0xffa52c, transparent: true, opacity: .58 }));
    gateGlow.position.set(0, 9.5, -119.4); this.castleGroup.add(gateGlow);

    const towerXs = [-34, -22, 0, 22, 34];
    towerXs.forEach((x, i) => {
      const height = i === 2 ? 58 : (i % 2 ? 43 : 49);
      const lower = new THREE.Mesh(new THREE.CylinderGeometry(6.1, 7.2, height * .72, 16), stone);
      lower.position.set(x, height * .36, -126); lower.castShadow = true; this.castleGroup.add(lower);
      const upperTier = new THREE.Mesh(new THREE.CylinderGeometry(5.35, 6.1, height * .28, 16), bronze);
      upperTier.position.set(x, height * .86, -126); this.castleGroup.add(upperTier);
      const crownBand = new THREE.Mesh(new THREE.CylinderGeometry(6.1, 6.1, 1.4, 16), bronze);
      crownBand.position.set(x, height - .2, -126); this.castleGroup.add(crownBand);

      // ConeGeometry points upward by default; its base sits flush on the tower crown.
      const spire = new THREE.Mesh(new THREE.ConeGeometry(6.7, 18, 16), bronze);
      spire.position.set(x, height + 8.9, -126);
      spire.castShadow = true; this.castleGroup.add(spire);

      // Four glowing arched-window motifs on the visible face of every tower.
      for (let w = 0; w < 4; w++) {
        const angle = -Math.PI / 2 + w * (Math.PI / 2);
        const wx = x + Math.sin(angle) * 5.7;
        const wz = -126 + Math.cos(angle) * 5.7;
        const pane = new THREE.Mesh(new THREE.PlaneGeometry(1.55, 4.2), glass);
        pane.position.set(wx, height * .48, wz);
        pane.rotation.y = angle;
        this.castleGroup.add(pane);
        const archCap = new THREE.Mesh(new THREE.TorusGeometry(.78, .13, 6, 12, Math.PI), bronze);
        archCap.position.set(wx, height * .48 + 2.05, wz);
        archCap.rotation.y = angle;
        archCap.rotation.z = Math.PI;
        this.castleGroup.add(archCap);
      }
    });

    // Warm gate torches; their light intensity is animated in animate().
    for (const x of [-8, 8]) {
      const torchLight = new THREE.PointLight(0xff8a2a, 5, 32);
      torchLight.position.set(x, 14, -116);
      this.castleGroup.add(torchLight);
      this.torchLights.push(torchLight);
      const flame = new THREE.Mesh(new THREE.SphereGeometry(.72, 10, 8), new THREE.MeshBasicMaterial({ color: 0xff9b38 }));
      flame.position.copy(torchLight.position);
      this.castleGroup.add(flame);
    }

    // Decorative vertical light shafts from the turrets (atmospheric VFX, not gameplay projectiles).
    for (const x of [-34, -22, 0, 22, 34]) {
      const beam = new THREE.Mesh(new THREE.CylinderGeometry(.22, .8, 34, 10, 1, true), new THREE.MeshBasicMaterial({ color: x === 0 ? 0xffbd45 : 0xff4938, transparent: true, opacity: .28, blending: THREE.AdditiveBlending, depthWrite: false, side: THREE.DoubleSide }));
      beam.position.set(x, 38, -108);
      this.castleGroup.add(beam);
      const beamLight = new THREE.PointLight(x === 0 ? 0xffb52e : 0xff392d, 2.2, 42);
      beamLight.position.set(x, 19, -108);
      this.castleGroup.add(beamLight);
    }

    const skyCanvas = document.createElement('canvas');
    skyCanvas.width = 256; skyCanvas.height = 512;
    const skyCtx = skyCanvas.getContext('2d')!;
    const gradient = skyCtx.createLinearGradient(0, 0, 0, 512);
    gradient.addColorStop(0, '#090b17');
    gradient.addColorStop(.48, '#21170f');
    gradient.addColorStop(1, '#5a2d12');
    skyCtx.fillStyle = gradient; skyCtx.fillRect(0, 0, 256, 512);
    for (let i = 0; i < 90; i++) {
      skyCtx.fillStyle = 'rgba(190,115,45,.08)';
      skyCtx.beginPath(); skyCtx.ellipse(Math.random() * 256, Math.random() * 512, 12 + Math.random() * 35, 3 + Math.random() * 12, 0, 0, Math.PI * 2); skyCtx.fill();
    }
    const skyTexture = new THREE.CanvasTexture(skyCanvas);
    const storm = new THREE.Mesh(new THREE.SphereGeometry(270, 32, 24), new THREE.MeshBasicMaterial({ map: skyTexture, side: THREE.BackSide }));
    storm.position.set(0, 45, -110); this.castleGroup.add(storm);
    this.scene.add(this.castleGroup);
  }

  private createPlayer() {
    this.playerGroup = new THREE.Group();
    const armor = new THREE.MeshStandardMaterial({ color: 0x171d29, metalness: .9, roughness: .28 });
    const gold = new THREE.MeshStandardMaterial({ color: 0x9b6d25, metalness: .92, roughness: .22 });
    const core = new THREE.MeshStandardMaterial({ color: 0xffb52e, emissive: 0xff8a16, emissiveIntensity: 2.6, metalness: .35 });
    const body = new THREE.Mesh(new THREE.BoxGeometry(3.2, 2.1, 3.8), armor); body.position.y = 2; body.castShadow = true; this.playerGroup.add(body);
    const chest = new THREE.Mesh(new THREE.BoxGeometry(2.2, 1.25, .45), gold); chest.position.set(0, 2.1, -1.95); this.playerGroup.add(chest);
    const reactor = new THREE.Mesh(new THREE.OctahedronGeometry(.68, 1), core); reactor.position.set(0, 2.15, -2.25); this.playerGroup.add(reactor);
    [-1.85, 1.85].forEach(x => {
      const shoulder = new THREE.Mesh(new THREE.SphereGeometry(.9, 12, 10), gold); shoulder.position.set(x, 2.65, -.7); this.playerGroup.add(shoulder);
      const arm = new THREE.Mesh(new THREE.CylinderGeometry(.55, .7, 2.1, 8), armor); arm.rotation.z = Math.PI / 2; arm.position.set(x * 1.15, 1.75, -.55); this.playerGroup.add(arm);
      const leg = new THREE.Mesh(new THREE.BoxGeometry(.9, 1.8, 1.2), armor); leg.position.set(x * .55, .9, .15); this.playerGroup.add(leg);
      const exhaust = new THREE.PointLight(0xffa52b, 1.8, 8); exhaust.position.set(x, 1.2, 1.5); this.playerGroup.add(exhaust);
    });
    this.playerGroup.position.set(0, 0, 50); this.scene.add(this.playerGroup);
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

    this.torchLights.forEach((light, index) => { light.intensity = 4.2 + Math.sin(performance.now() * .009 + index * 2.1) * 1.1 + Math.random() * .45; });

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
    const armor = new THREE.MeshStandardMaterial({ color: 0x30242a, metalness: .88, roughness: .28 });
    const redArmor = new THREE.MeshStandardMaterial({ color: 0x761d24, metalness: .82, roughness: .3, emissive: 0x300407, emissiveIntensity: .65 });
    const eyeMat = new THREE.MeshBasicMaterial({ color: 0xff1c32 });
    const core = new THREE.MeshStandardMaterial({ color: 0x9d2028, emissive: 0xff1028, emissiveIntensity: 1.8, metalness: .5 });

    if (typeRand > 0.6) {
      maxHealth = 160; speed = 12;
      const torso = new THREE.Mesh(new THREE.BoxGeometry(2.5, 2.7, 1.8), armor);
      torso.position.y = 2.05; group.add(torso);
      const chest = new THREE.Mesh(new THREE.BoxGeometry(2.1, 1.15, .35), redArmor);
      chest.position.set(0, 2.15, -1); group.add(chest);
      const head = new THREE.Mesh(new THREE.BoxGeometry(1.35, 1.05, 1.1), armor);
      head.position.set(0, 3.75, -.1); group.add(head);
      for (const side of [-1, 1]) {
        const shoulder = new THREE.Mesh(new THREE.BoxGeometry(1.05, .8, 1.25), redArmor);
        shoulder.position.set(side * 1.65, 2.95, -.05); group.add(shoulder);
        const arm = new THREE.Mesh(new THREE.CylinderGeometry(.38, .48, 1.8, 8), armor);
        arm.rotation.z = side * -.18; arm.position.set(side * 1.85, 1.85, -.1); group.add(arm);
        const leg = new THREE.Mesh(new THREE.BoxGeometry(.72, 1.35, .8), armor);
        leg.position.set(side * .65, .7, .1); group.add(leg);
        const eye = new THREE.Mesh(new THREE.SphereGeometry(.19, 8, 8), eyeMat);
        eye.position.set(side * .34, 3.82, -.72); group.add(eye);
      }
      const coreLight = new THREE.PointLight(0xff152d, 2, 7); coreLight.position.set(0, 2.2, -1.35); group.add(coreLight);
    } else {
      maxHealth = 50; speed = 22;
      const body = new THREE.Mesh(new THREE.OctahedronGeometry(1.45, 1), redArmor);
      body.position.y = 1.55; body.scale.set(1.2, .8, 1); group.add(body);
      const eye = new THREE.Mesh(new THREE.SphereGeometry(.28, 10, 8), eyeMat);
      eye.position.set(0, 1.65, -1.25); group.add(eye);
      for (const side of [-1, 1]) {
        const wing = new THREE.Mesh(new THREE.BoxGeometry(1.8, .22, .65), armor);
        wing.position.set(side * 1.55, 1.55, .1); group.add(wing);
        const pod = new THREE.Mesh(new THREE.CylinderGeometry(.32, .48, .8, 8), redArmor);
        pod.rotation.z = Math.PI / 2; pod.position.set(side * 2.25, 1.45, .1); group.add(pod);
      }
      const eyeLight = new THREE.PointLight(0xff1028, 1.8, 6); eyeLight.position.set(0, 1.7, -1.5); group.add(eyeLight);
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
