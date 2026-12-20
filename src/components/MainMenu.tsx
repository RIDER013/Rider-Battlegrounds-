import React from 'react';
import { Shield, Swords, Zap, Volume2, VolumeX, Play } from 'lucide-react';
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
    <div className="absolute inset-0 z-20 flex items-center justify-center bg-slate-950/90 backdrop-blur-md px-4">
      <div className="max-w-xl w-full bg-slate-900 border border-slate-800 rounded-2xl p-8 shadow-2xl text-slate-100 flex flex-col items-center text-center">
        {/* Title */}
        <div className="inline-flex items-center justify-center w-16 h-16 rounded-2xl bg-amber-500/10 border border-amber-500/20 text-amber-400 mb-6 shadow-inner">
          <Swords className="w-8 h-8" />
        </div>
        <h1 className="text-3xl font-bold tracking-tight text-white mb-2">
          Golden Citadel: 3D Battleground
        </h1>
        <p className="text-slate-400 text-sm mb-8 leading-relaxed max-w-md">
          Command your battle mech across three strategic lanes. Attack the massive dark-gold palace, destroy enemy defenders, and siege the fortress.
        </p>

        {/* Controls summary */}
        <div className="grid grid-cols-2 gap-4 w-full mb-8 text-left text-xs bg-slate-950/60 p-4 rounded-xl border border-slate-800/80">
          <div>
            <span className="font-semibold text-slate-200 block mb-1">Keyboard Controls</span>
            <ul className="space-y-1 text-slate-400">
              <li>• A / D or Left / Right: Switch Lanes</li>
              <li>• Space / W: Fire Weapons</li>
              <li>• Q / E: Special Abilities</li>
            </ul>
          </div>
          <div>
            <span className="font-semibold text-slate-200 block mb-1">Tactical Objective</span>
            <ul className="space-y-1 text-slate-400">
              <li>• Destroy enemy drones & mechs</li>
              <li>• Deplete the Dark-Gold Palace HP</li>
              <li>• Earn credits to buy upgrades</li>
            </ul>
          </div>
        </div>

        {/* Action Buttons */}
        <div className="flex items-center gap-4 w-full">
          <button
            onClick={() => {
              soundManager.playClick();
              onStartGame();
            }}
            className="flex-1 flex items-center justify-center gap-2 bg-amber-500 hover:bg-amber-400 text-slate-950 font-semibold py-3.5 px-6 rounded-xl transition-all shadow-lg shadow-amber-500/20 cursor-pointer"
          >
            <Play className="w-5 h-5 fill-slate-950" />
            <span>Launch Assault</span>
          </button>
          <button
            onClick={toggleSound}
            className="flex items-center justify-center w-12 h-12 bg-slate-800 hover:bg-slate-700 text-slate-300 rounded-xl transition-all border border-slate-700 cursor-pointer"
            title={settings.soundEnabled ? 'Mute Sound' : 'Enable Sound'}
          >
            {settings.soundEnabled ? <Volume2 className="w-5 h-5 text-amber-400" /> : <VolumeX className="w-5 h-5 text-slate-500" />}
          </button>
        </div>
      </div>
    </div>
  );
};
