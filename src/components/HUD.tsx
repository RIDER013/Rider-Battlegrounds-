import React, { useState } from 'react';
import { Shield, Zap, ShoppingBag, Pause, Target, Flame, Compass } from 'lucide-react';
import { PlayerStats } from '../types';

interface HUDProps {
  stats: PlayerStats;
  palaceHealth: number;
  palaceMaxHealth: number;
  onSwitchLane: (direction: number) => void;
  onSetLane: (lane: number) => void;
  onShoot: () => void;
  onTriggerAbility: (type: 'laser' | 'shield' | 'emp') => void;
  onOpenShop: () => void;
  onPause: () => void;
}

export const HUD: React.FC<HUDProps> = ({
  stats,
  palaceHealth,
  palaceMaxHealth,
  onSwitchLane,
  onSetLane,
  onShoot,
  onTriggerAbility,
  onOpenShop,
  onPause,
}) => {
  const [controlsCollapsed, setControlsCollapsed] = useState(false);
  const palacePercent = Math.max(0, Math.min(100, (palaceHealth / palaceMaxHealth) * 100));
  const healthPercent = Math.max(0, Math.min(100, (stats.health / stats.maxHealth) * 100));
  const shieldPercent = Math.max(0, Math.min(100, (stats.shield / stats.maxShield) * 100));

  const laneNames = ['LEFT', 'FRONT', 'RIGHT'];

  return (
    <div className="absolute inset-0 pointer-events-none z-10 flex flex-col justify-between p-3 md:p-5 select-none">
      {/* Top Header: Wave/Enemy Counter (Left) & Dark Gold Palace HP Bar (Center) & Armory/Pause (Right) */}
      <div className="grid grid-cols-3 items-center w-full max-w-5xl mx-auto pointer-events-auto">
        {/* Top-Left: Wave & Stats */}
        <div className="flex items-center gap-3 bg-slate-900/90 backdrop-blur-md border border-slate-800 rounded-xl px-3 py-2 shadow-xl text-xs font-mono text-slate-200">
          <div>
            <span className="text-[9px] text-slate-400 block uppercase">Wave</span>
            <span className="font-bold text-amber-400 text-sm">{stats.wave}</span>
          </div>
          <div className="border-r border-slate-800 h-6"></div>
          <div>
            <span className="text-[9px] text-slate-400 block uppercase">Score</span>
            <span className="font-bold text-cyan-400 text-sm">{stats.score}</span>
          </div>
        </div>

        {/* Top-Center: DARK GOLD PALACE Boss HP Bar */}
        <div className="flex flex-col items-center px-2">
          <div className="w-full bg-slate-900/95 backdrop-blur-md border border-amber-500/40 rounded-xl p-2.5 shadow-2xl flex flex-col gap-1">
            <div className="flex justify-between items-center text-[11px] font-semibold">
              <span className="text-amber-400 tracking-wider uppercase font-mono flex items-center gap-1.5">
                <span className="w-2 h-2 rounded-full bg-amber-500 animate-pulse"></span>
                DARK GOLD PALACE
              </span>
              <span className="text-amber-300 font-mono text-[10px]">
                {Math.ceil(palaceHealth)} / {palaceMaxHealth} ({Math.round(palacePercent)}%)
              </span>
            </div>
            <div className="w-full bg-slate-950 rounded-full h-2.5 overflow-hidden border border-amber-500/30 p-0.5 shadow-inner">
              <div
                className="bg-gradient-to-r from-amber-700 via-amber-500 to-amber-300 h-full rounded-full transition-all duration-300 shadow-lg shadow-amber-500/50"
                style={{ width: `${palacePercent}%` }}
              ></div>
            </div>
          </div>
        </div>

        {/* Top-Right: Armory & Pause */}
        <div className="flex items-center justify-end gap-2">
          <button
            onClick={onOpenShop}
            className="flex items-center gap-1 bg-amber-500/20 hover:bg-amber-500/30 text-amber-400 border border-amber-500/30 px-3 py-2 rounded-xl text-xs font-semibold transition-colors cursor-pointer shadow-lg"
          >
            <ShoppingBag className="w-4 h-4" />
            <span className="hidden sm:inline">Armory</span>
          </button>
          <button
            onClick={onPause}
            className="flex items-center justify-center w-9 h-9 bg-slate-900/90 hover:bg-slate-800 text-slate-300 rounded-xl border border-slate-700 transition-colors cursor-pointer shadow-lg"
            title="Pause"
          >
            <Pause className="w-4 h-4" />
          </button>
        </div>
      </div>

      {/* Bottom Layout: Tactical Mini-Map (Left) & Compact Mobile Controls (Center/Right) */}
      <div className="flex items-end justify-between w-full pointer-events-auto gap-4">
        {/* Bottom-Left: Mini-Map */}
        <div className="bg-slate-900/90 backdrop-blur-md border border-slate-800 rounded-xl p-2.5 shadow-2xl flex flex-col items-center w-32">
          <div className="flex items-center gap-1 text-[9px] font-semibold text-slate-400 mb-1.5 uppercase tracking-wider">
            <Compass className="w-3 h-3 text-amber-400" />
            <span>Radar</span>
          </div>
          <div className="relative w-24 h-20 bg-slate-950 rounded-lg border border-slate-800 flex justify-between px-2.5 py-1.5 overflow-hidden">
            <div className={`w-1 h-full rounded ${stats.lane === 0 ? 'bg-cyan-400 shadow' : 'bg-slate-800'}`}></div>
            <div className={`w-1 h-full rounded ${stats.lane === 1 ? 'bg-amber-400 shadow' : 'bg-slate-800'}`}></div>
            <div className={`w-1 h-full rounded ${stats.lane === 2 ? 'bg-red-400 shadow' : 'bg-slate-800'}`}></div>

            <div
              className="absolute w-2.5 h-2.5 bg-cyan-400 rounded-full shadow transition-all duration-200"
              style={{
                bottom: '8px',
                left: stats.lane === 0 ? '18px' : stats.lane === 1 ? '48px' : '78px',
                transform: 'translateX(-50%)',
              }}
            ></div>
            <div className="absolute top-1.5 left-1/2 -translate-x-1/2 w-3.5 h-1.5 bg-amber-500 rounded-xs"></div>
          </div>
          <span className="text-[9px] text-amber-400 mt-1 font-mono font-bold">
            {laneNames[stats.lane]}
          </span>
        </div>

        {/* Bottom Center/Right: Compact Mobile Controls (< LEFT | FRONT | RIGHT >, ATTACK, SPECIAL, DODGE) */}
        <div className="flex-1 max-w-xl flex flex-col items-end">
          <div className="w-full bg-slate-900/90 backdrop-blur-md border border-slate-800 rounded-2xl p-3 shadow-2xl flex flex-wrap items-center justify-between gap-3">
            {/* Lane Switching Buttons: < LEFT | FRONT | RIGHT > */}
            <div className="flex items-center gap-1">
              <span className="text-[10px] text-slate-400 mr-1 hidden sm:inline">LANE:</span>
              {[0, 1, 2].map((laneIndex) => (
                <button
                  key={laneIndex}
                  onClick={() => onSetLane(laneIndex)}
                  className={`px-3 py-2 text-xs font-bold rounded-xl border transition-all cursor-pointer font-mono ${
                    stats.lane === laneIndex
                      ? 'bg-amber-500 text-slate-950 border-amber-400 shadow-md shadow-amber-500/30'
                      : 'bg-slate-800 text-slate-300 border-slate-700 hover:bg-slate-700'
                  }`}
                >
                  {laneNames[laneIndex]}
                </button>
              ))}
            </div>

            {/* Action Buttons: SPECIAL, DODGE, ATTACK */}
            <div className="flex items-center gap-2">
              <button
                onClick={() => onTriggerAbility('laser')}
                className="flex items-center gap-1 bg-amber-500/20 hover:bg-amber-500/30 text-amber-400 border border-amber-500/30 px-2.5 py-2 rounded-xl text-xs font-semibold transition-colors cursor-pointer"
                title="Special Ability"
              >
                <Zap className="w-3.5 h-3.5" />
                <span>SPECIAL</span>
              </button>
              <button
                onClick={() => onTriggerAbility('shield')}
                className="flex items-center gap-1 bg-blue-500/20 hover:bg-blue-500/30 text-blue-400 border border-blue-500/30 px-2.5 py-2 rounded-xl text-xs font-semibold transition-colors cursor-pointer"
                title="Dodge / Shield Surge"
              >
                <Shield className="w-3.5 h-3.5" />
                <span>DODGE</span>
              </button>
              <button
                onClick={onShoot}
                className="bg-gradient-to-r from-cyan-600 to-cyan-500 hover:from-cyan-500 hover:to-cyan-400 text-slate-950 font-bold px-4 py-2 rounded-xl shadow-lg shadow-cyan-500/20 transition-all text-xs flex items-center gap-1 cursor-pointer whitespace-nowrap"
              >
                <Target className="w-3.5 h-3.5" />
                <span>ATTACK</span>
              </button>
            </div>
          </div>
        </div>
      </div>
    </div>
  );
};
