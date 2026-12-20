export type GameState = 'menu' | 'playing' | 'paused' | 'shop' | 'gameover' | 'victory';

export interface PlayerStats {
  maxHealth: number;
  health: number;
  maxShield: number;
  shield: number;
  damage: number;
  fireRate: number; // shots per second
  speed: number;
  score: number;
  credits: number;
  wave: number;
  lane: number; // 0: Left, 1: Center, 2: Right
  specialCharge: number;
}

export interface UpgradeItem {
  id: string;
  name: string;
  description: string;
  cost: number;
  level: number;
  maxLevel: number;
  icon: string;
}

export interface GameSettings {
  soundEnabled: boolean;
  graphicsQuality: 'high' | 'medium' | 'low';
}
