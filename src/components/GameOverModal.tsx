import React from 'react';
import { Trophy, RotateCcw, Award, ShieldAlert } from 'lucide-react';
import { soundManager } from '../utils/audio';

interface GameOverModalProps {
  victory: boolean;
  score: number;
  wave: number;
  onRestart: () => void;
}

export const GameOverModal: React.FC<GameOverModalProps> = ({ victory, score, wave, onRestart }) => {
  return (
    <div className="absolute inset-0 z-30 flex items-center justify-center bg-slate-950/90 backdrop-blur-md p-4">
      <div className="max-w-md w-full bg-slate-900 border border-slate-800 rounded-2xl p-8 shadow-2xl text-slate-100 flex flex-col items-center text-center">
        {/* Icon */}
        <div
          className={`w-16 h-16 rounded-2xl flex items-center justify-center mb-6 shadow-inner ${
            victory
              ? 'bg-amber-500/10 border border-amber-500/20 text-amber-400'
              : 'bg-red-500/10 border border-red-500/20 text-red-400'
          }`}
        >
          {victory ? <Trophy className="w-8 h-8" /> : <ShieldAlert className="w-8 h-8" />}
        </div>

        <h1 className="text-2xl font-bold tracking-tight text-white mb-2">
          {victory ? 'Victory! Citadel Conquered' : 'Mission Failed'}
        </h1>
        <p className="text-slate-400 text-xs mb-6 leading-relaxed">
          {victory
            ? 'You successfully breached the dark-gold palace and dismantled the citadel defenses!'
            : 'Your mech hull was destroyed by enemy turret fire. Regroup and try again.'}
        </p>

        {/* Stats summary */}
        <div className="w-full bg-slate-950/60 border border-slate-800/80 rounded-xl p-4 mb-8 flex justify-around text-center">
          <div>
            <span className="text-[10px] text-slate-400 uppercase tracking-wider block mb-1">Final Score</span>
            <span className="text-lg font-bold text-amber-400 font-mono">{score}</span>
          </div>
          <div className="border-r border-slate-800"></div>
          <div>
            <span className="text-[10px] text-slate-400 uppercase tracking-wider block mb-1">Waves Cleared</span>
            <span className="text-lg font-bold text-cyan-400 font-mono">{wave}</span>
          </div>
        </div>

        {/* Restart Button */}
        <button
          onClick={() => {
            soundManager.playClick();
            onRestart();
          }}
          className="w-full flex items-center justify-center gap-2 bg-amber-500 hover:bg-amber-400 text-slate-950 font-semibold py-3.5 px-6 rounded-xl transition-all shadow-lg shadow-amber-500/20 cursor-pointer text-xs"
        >
          <RotateCcw className="w-4 h-4" />
          <span>Play Again</span>
        </button>
      </div>
    </div>
  );
};
