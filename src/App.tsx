import React, { useEffect, useRef, useState } from 'react';
import { GameEngine } from './game/GameEngine';
import { GameState, PlayerStats, GameSettings } from './types';
import { MainMenu } from './components/MainMenu';
import { HUD } from './components/HUD';
import { UpgradeModal } from './components/UpgradeModal';
import { GameOverModal } from './components/GameOverModal';

export default function App() {
  const containerRef = useRef<HTMLDivElement>(null);
  const engineRef = useRef<GameEngine | null>(null);
  const gameStartedAtRef = useRef<number | null>(null);
  const palaceHealthRef = useRef<number>(1500);
  const [gameState, setGameState] = useState<GameState>('menu');
  const [settings, setSettings] = useState<GameSettings>({ soundEnabled: true, graphicsQuality: 'high' });
  const [stats, setStats] = useState<PlayerStats>({ maxHealth: 100, health: 100, maxShield: 100, shield: 100, damage: 25, fireRate: 4, speed: 10, score: 0, credits: 100, wave: 1, lane: 1, specialCharge: 0 });
  const [palaceHealth, setPalaceHealth] = useState<number>(1500);
  const [palaceMaxHealth, setPalaceMaxHealth] = useState<number>(1500);
  const [finalPalaceHp, setFinalPalaceHp] = useState<number>(1500);
  const [elapsedSeconds, setElapsedSeconds] = useState<number>(0);
  const [isVictory, setIsVictory] = useState<boolean>(false);

  useEffect(() => {
    if (!containerRef.current) return;
    const engine = new GameEngine(containerRef.current, stats, {
      onUpdateStats: (newStats) => setStats((prev) => ({ ...prev, ...newStats })),
      onPalaceHealthChange: (hp, maxHp) => {
        palaceHealthRef.current = hp;
        setPalaceHealth(hp);
        setPalaceMaxHealth(maxHp);
      },
      onGameOver: (victory, finalScore) => {
        setIsVictory(victory);
        setStats((prev) => ({ ...prev, score: finalScore }));
        setFinalPalaceHp(palaceHealthRef.current);
        const startedAt = gameStartedAtRef.current;
        setElapsedSeconds(startedAt === null ? 0 : Math.max(0, Math.floor((performance.now() - startedAt) / 1000)));
        setGameState('gameover');
      },
      onSpawnWave: (waveNum) => setStats((prev) => ({ ...prev, wave: waveNum })),
    });
    engineRef.current = engine;
    setPalaceHealth(1500 + (stats.wave - 1) * 400);
    setPalaceMaxHealth(1500 + (stats.wave - 1) * 400);
    palaceHealthRef.current = 1500 + (stats.wave - 1) * 400;
    const handleResize = () => {
      if (containerRef.current && engineRef.current) engineRef.current.resize(containerRef.current.clientWidth, containerRef.current.clientHeight);
    };
    window.addEventListener('resize', handleResize);
    return () => { window.removeEventListener('resize', handleResize); engine.destroy(); };
  }, []);

  const startGame = () => {
    gameStartedAtRef.current = performance.now();
    setElapsedSeconds(0);
    setGameState('playing');
    engineRef.current?.start();
  };
  const pauseGame = () => { setGameState('paused'); engineRef.current?.pause(); };
  const resumeGame = () => { setGameState('playing'); engineRef.current?.resume(); };
  const openShop = () => { setGameState('shop'); engineRef.current?.pause(); };
  const closeShop = () => { setGameState('playing'); engineRef.current?.resume(); };

  const restartGame = () => {
    setStats({ maxHealth: 100, health: 100, maxShield: 100, shield: 100, damage: 25, fireRate: 4, speed: 10, score: 0, credits: 100, wave: 1, lane: 1, specialCharge: 0 });
    palaceHealthRef.current = 1500;
    setPalaceHealth(1500);
    setPalaceMaxHealth(1500);
    setFinalPalaceHp(1500);
    setElapsedSeconds(0);
    gameStartedAtRef.current = null;
    setGameState('menu');
    window.location.reload();
  };
  const returnToLobby = () => window.location.reload();
  const handleSwitchLane = (dir: number) => engineRef.current?.switchLane(dir);
  const handleSetLane = (lane: number) => engineRef.current?.setLane(lane);
  const handleShoot = () => engineRef.current?.shootPlayerProjectile();
  const handleTriggerAbility = (type: 'laser' | 'shield' | 'emp') => engineRef.current?.triggerSpecialAbility(type);

  return (
    <div className="relative w-screen h-screen overflow-hidden bg-slate-950 font-sans">
      <div ref={containerRef} className="absolute inset-0 w-full h-full" />
      {gameState === 'menu' && <MainMenu onStartGame={startGame} settings={settings} onUpdateSettings={setSettings} />}
      {(gameState === 'playing' || gameState === 'paused') && <HUD stats={stats} palaceHealth={palaceHealth} palaceMaxHealth={palaceMaxHealth} onSwitchLane={handleSwitchLane} onSetLane={handleSetLane} onShoot={handleShoot} onTriggerAbility={handleTriggerAbility} onOpenShop={openShop} onPause={pauseGame} />}
      {gameState === 'paused' && (
        <div className="absolute inset-0 z-30 flex items-center justify-center bg-slate-950/80 backdrop-blur-md p-4">
          <div className="max-w-sm w-full bg-slate-900 border border-slate-800 rounded-2xl p-6 shadow-2xl text-slate-100 flex flex-col items-center text-center">
            <h2 className="text-xl font-bold mb-4">Game Paused</h2>
            <div className="flex flex-col gap-3 w-full">
              <button onClick={resumeGame} className="w-full bg-amber-500 hover:bg-amber-400 text-slate-950 font-semibold py-3 rounded-xl transition-all text-xs cursor-pointer">Resume Battle</button>
              <button onClick={openShop} className="w-full bg-slate-800 hover:bg-slate-700 text-slate-200 font-semibold py-3 rounded-xl transition-all text-xs border border-slate-700 cursor-pointer">Armory Shop</button>
              <button onClick={restartGame} className="w-full bg-red-500/20 hover:bg-red-500/30 text-red-400 border border-red-500/30 font-semibold py-3 rounded-xl transition-all text-xs cursor-pointer">Quit to Menu</button>
            </div>
          </div>
        </div>
      )}
      {gameState === 'shop' && <UpgradeModal stats={stats} onUpdateStats={setStats} onClose={closeShop} />}
      {gameState === 'gameover' && <GameOverModal victory={isVictory} score={stats.score} wave={stats.wave} palaceHpLeft={finalPalaceHp} elapsedSeconds={elapsedSeconds} onRestart={restartGame} onLobby={returnToLobby} />}
    </div>
  );
}
