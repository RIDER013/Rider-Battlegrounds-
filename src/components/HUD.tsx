import React, { useState } from 'react';
import { Shield, Zap, ShoppingBag, Pause, Target, Flame, Compass, RefreshCw } from 'lucide-react';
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

  const laneNames = ['Left Lane', 'Front Lane', 'Right Lane'];

  return (
    <div className="absolute inset-0 pointer-events-none z-10 flex flex-col justify-between p-4 md:p-6 select-none">
      {/* Top Header: Castle Boss Bar & Player Stats */}
      <div className="flex flex-col gap-3 w-full max-w-4xl mx-auto pointer-events-auto">
        {/* Stylized Dark Gold Palace Boss HP Bar */}
        <div className="bg-slate-900/90 backdrop-blur-md border border-amber-500/30 rounded-xl p-3.5 shadow-2xl flex flex-col gap-1.5">
          <div className="flex justify-between items-center text-xs font-semibold">
            <span className="text-amber-400 tracking-wider uppercase flex items-center gap-2 font-mono">
              <span className="w-2.5 h-2.5 rounded-full bg-amber-500 animate-pulse"></span>
              DARK GOLD PALACE BOSS
            </span>
            <span className="text-amber-300 font-mono">
              {Math.ceil(palaceHealth)} / {palaceMaxHealth} HP ({Math.round(palacePercent)}%)
            </span>
          </div>
          <div className="w-full bg-slate-950 rounded-full h-3.5 overflow-hidden border border-amber-500/30 p-0.5 shadow-inner">
            <div
              className="bg-gradient-to-r from-amber-700 via-amber-500 to-amber-300 h-full rounded-full transition-all duration-300 shadow-lg shadow-amber-500/50"
              style={{ width: `${palacePercent}%` }}
            ></div>
          </div>
        </div>

        {/* Player Status & Controls Bar */}
        <div className="flex flex-wrap items-center justify-between gap-4 bg-slate-900/85 backdrop-blur-md border border-slate-800 rounded-xl px-4 py-2.5 shadow-xl text-slate-100 text-xs">
          {/* Health & Shield */}
          <div className="flex items-center gap-6">
            <div className="flex flex-col gap-1">
              <span className="text-slate-400">Hull Integrity</span>
              <div className="w-32 bg-slate-950 rounded-full h-2.5 overflow-hidden border border-slate-800">
                <div
                  className="bg-emerald-500 h-full rounded-full transition-all"
                  style={{ width: `${healthPercent}%` }}
                ></div>
              </div>
            </div>

            <div className="flex flex-col gap-1">
              <span className="text-slate-400">Energy Shield</span>
              <div className="w-32 bg-slate-950 rounded-full h-2.5 overflow-hidden border border-slate-800">
                <div
                  className="bg-blue-500 h-full rounded-full transition-all"
                  style={{ width: `${shieldPercent}%` }}
                ></div>
              </div>
            </div>
          </div>

          {/* Wave, Score, Credits */}
          <div className="flex items-center gap-6 font-mono">
            <div>
              <span className="text-slate-400 text-[10px] block uppercase">Wave</span>
              <span className="text-sm font-bold text-white">{stats.wave}</span>
            </div>
            <div>
              <span className="text-slate-400 text-[10px] block uppercase">Score</span>
              <span className="text-sm font-bold text-amber-400">{stats.score}</span>
            </div>
            <div>
              <span className="text-slate-400 text-[10px] block uppercase">Credits</span>
              <span className="text-sm font-bold text-emerald-400">${stats.credits}</span>
            </div>
          </div>

          {/* Actions: Armory & Pause */}
          <div className="flex items-center gap-2">
            <button
              onClick={onOpenShop}
              className="flex items-center gap-1 bg-amber-500/20 hover:bg-amber-500/30 text-amber-400 border border-amber-500/30 px-3 py-1.5 rounded-lg transition-colors cursor-pointer"
              title="Armory & Upgrades"
            >
              <ShoppingBag className="w-4 h-4" />
              <span>Armory</span>
            </button>
            <button
              onClick={onPause}
              className="flex items-center justify-center w-8 h-8 bg-slate-800 hover:bg-slate-700 text-slate-300 rounded-lg border border-slate-700 transition-colors cursor-pointer"
              title="Pause Game"
            >
              <Pause className="w-4 h-4" />
            </button>
          </div>
        </div>
      </div>

      {/* Middle-Left Mini-Map & Bottom Controls */}
      <div className="flex items-end justify-between w-full pointer-events-auto">
        {/* Tactical Mini-Map */}
        <div className="bg-slate-900/90 backdrop-blur-md border border-slate-800 rounded-xl p-3 shadow-2xl flex flex-col items-center w-36">
          <div className="flex items-center gap-1 text-[10px] font-semibold text-slate-400 mb-2 uppercase tracking-wider">
            <Compass className="w-3.5 h-3.5 text-amber-400" />
            <span>Tactical Radar</span>
          </div>
          <div className="relative w-28 h-24 bg-slate-950 rounded-lg border border-slate-800 flex justify-between px-3 py-2 overflow-hidden">
            {/* 3 Lanes on Radar */}
            <div className={`w-1 h-full rounded ${stats.lane === 0 ? 'bg-cyan-400 shadow-md shadow-cyan-400/50' : 'bg-slate-800'}`}></div>
            <div className={`w-1 h-full rounded ${stats.lane === 1 ? 'bg-amber-400 shadow-md shadow-amber-400/50' : 'bg-slate-800'}`}></div>
            <div className={`w-1 h-full rounded ${stats.lane === 2 ? 'bg-red-400 shadow-md shadow-red-400/50' : 'bg-slate-800'}`}></div>

            {/* Player position dot */}
            <div
              className="absolute w-3 h-3 bg-cyan-400 rounded-full shadow-lg shadow-cyan-400 transition-all duration-200"
              style={{
                bottom: '12px',
                left: stats.lane === 0 ? '22px' : stats.lane === 1 ? '54px' : '86px',
                transform: 'translateX(-50%)',
              }}
            ></div>
            {/* Palace position icon */}
            <div className="absolute top-2 left-1/2 -translate-x-1/2 w-4 h-2 bg-amber-500 rounded-sm"></div>
          </div>
          <span className="text-[10px] text-slate-400 mt-1.5 font-mono">
            {laneNames[stats.lane]}
          </span>
        </div>

        {/* Bottom Mobile-Friendly Controls Dock */}
        <div className="flex-1 max-w-xl mx-4 flex flex-col items-center">
          <button
            onClick={() => setControlsCollapsed(!controlsCollapsed)}
            className="text-xs text-slate-400 hover:text-slate-200 bg-slate-900/80 backdrop-blur-md border border-slate-800 border-b-0 px-4 py-1 rounded-t-xl transition-colors cursor-pointer"
          >
            {controlsCollapsed ? '▴ Show Battle Controls' : '▾ Hide Battle Controls'}
          </button>

          {!controlsCollapsed && (
            <div className="w-full bg-slate-900/90 backdrop-blur-md border border-slate-800 rounded-2xl p-4 shadow-2xl flex flex-col sm:flex-row items-center justify-between gap-4">
              {/* Lane buttons */}
              <div className="flex items-center gap-1.5">
                {[0, 1, 2].map((laneIndex) => (
                  <button
                    key={laneIndex}
                    onClick={() => onSetLane(laneIndex)}
                    className={`px-3 py-2 text-xs font-semibold rounded-xl border transition-all cursor-pointer ${
                      stats.lane === laneIndex
                        ? 'bg-amber-500 text-slate-950 border-amber-400 shadow-md shadow-amber-500/20'
                        : 'bg-slate-800 text-slate-300 border-slate-700 hover:bg-slate-700'
                    }`}
                  >
                    {laneNames[laneIndex]}
                  </button>
                ))}
              </div>

              {/* Special abilities */}
              <div className="flex items-center gap-2">
                <button
                  onClick={() => onTriggerAbility('shield')}
                  className="flex items-center gap-1 bg-blue-500/20 hover:bg-blue-500/30 text-blue-400 border border-blue-500/30 px-2.5 py-2 rounded-xl text-xs font-semibold transition-colors cursor-pointer"
                  title="Shield Surge"
                >
                  <Shield className="w-3.5 h-3.5" />
                  <span className="hidden md:inline">Shield</span>
                </button>
                <button
                  onClick={() => onTriggerAbility('laser')}
                  className="flex items-center gap-1 bg-amber-500/20 hover:bg-amber-500/30 text-amber-400 border border-amber-500/30 px-2.5 py-2 rounded-xl text-xs font-semibold transition-colors cursor-pointer"
                  title="Lane Zap"
                >
                  <Zap className="w-3.5 h-3.5" />
                  <span className="hidden md:inline">Zap</span>
                </button>
                <button
                  onClick={() => onTriggerAbility('emp')}
                  className="flex items-center gap-1 bg-red-500/20 hover:bg-red-500/30 text-red-400 border border-red-500/30 px-2.5 py-2 rounded-xl text-xs font-semibold transition-colors cursor-pointer"
                  title="EMP Bomb"
                >
                  <Flame className="w-3.5 h-3.5" />
                  <span className="hidden md:inline">EMP</span>
                </button>
              </div>

              {/* Attack Button */}
              <button
                onClick={onShoot}
                className="bg-gradient-to-r from-cyan-600 to-cyan-500 hover:from-cyan-500 hover:to-cyan-400 text-slate-950 font-bold px-5 py-2.5 rounded-xl shadow-lg shadow-cyan-500/20 transition-all text-xs flex items-center gap-1.5 cursor-pointer whitespace-nowrap"
              >
                <Target className="w-4 h-4" />
                <span>ATTACK</span>
              </button>
            </div>
          )}
        </div>
      </div>
    </div>
  );
};
