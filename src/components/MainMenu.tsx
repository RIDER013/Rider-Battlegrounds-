import React from 'react';
import { Volume2, VolumeX, Play } from 'lucide-react';
import { GameSettings } from '../types';
import { soundManager } from '../utils/audio';

interface MainMenuProps {
  onStartGame: () => void;
  settings: GameSettings;
  onUpdateSettings: (settings: GameSettings) => void;
}

export const MainMenu: React.FC<MainMenuProps> = ({ onStartGame, settings, onUpdateSettings }) => {
  const toggleSound = () => {
    const newSound = !settings.soundEnabled;
    soundManager.setEnabled(newSound);
    onUpdateSettings({ ...settings, soundEnabled: newSound });
    soundManager.playClick();
  };

  return (
    <main className="absolute inset-0 z-20 overflow-hidden pointer-events-none">
      {/* Subtle edge shading keeps the live 3D palace visible behind the lobby. */}
      <div className="absolute inset-0 bg-gradient-to-b from-slate-950/35 via-transparent to-slate-950/45" />

      <div className="absolute inset-x-0 top-[17%] flex flex-col items-center px-4 text-center">
        <p className="mb-3 text-[10px] sm:text-xs font-semibold uppercase tracking-[0.48em] text-amber-200/75">
          The fortress awaits
        </p>
        <h1 className="font-serif text-4xl sm:text-6xl md:text-7xl font-black uppercase tracking-[0.12em] text-amber-100 drop-shadow-[0_4px_18px_rgba(0,0,0,0.95)]">
          Golden Citadel
        </h1>
        <div className="mt-4 h-px w-28 bg-gradient-to-r from-transparent via-amber-300 to-transparent shadow-[0_0_12px_rgba(251,191,36,0.8)]" />
      </div>

      <div className="absolute inset-x-0 bottom-[13%] flex justify-center px-6">
        <button
          onClick={() => {
            soundManager.playClick();
            onStartGame();
          }}
          className="pointer-events-auto group flex min-w-44 items-center justify-center gap-3 rounded-md border border-amber-200/80 bg-gradient-to-b from-amber-300 via-amber-500 to-amber-700 px-10 py-4 text-sm font-black uppercase tracking-[0.28em] text-slate-950 shadow-[0_0_28px_rgba(245,158,11,0.38)] transition duration-300 hover:scale-105 hover:brightness-110 active:scale-95 sm:min-w-52 sm:py-5 sm:text-base"
        >
          <Play className="h-4 w-4 fill-current transition-transform group-hover:translate-x-1" />
          Play
        </button>
      </div>

      <button
        onClick={toggleSound}
        className="pointer-events-auto absolute bottom-5 right-5 flex h-11 w-11 items-center justify-center rounded-full border border-amber-200/40 bg-slate-950/45 text-amber-100 shadow-lg backdrop-blur-sm transition hover:border-amber-200 hover:bg-slate-900/70"
        title={settings.soundEnabled ? 'Mute Sound' : 'Enable Sound'}
        aria-label={settings.soundEnabled ? 'Mute sound' : 'Enable sound'}
      >
        {settings.soundEnabled ? <Volume2 className="h-5 w-5" /> : <VolumeX className="h-5 w-5" />}
      </button>
    </main>
  );
};
