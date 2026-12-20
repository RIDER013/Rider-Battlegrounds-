import React from 'react';
import { ShoppingBag, Zap, Shield, Heart, ArrowUp, X } from 'lucide-react';
import { PlayerStats } from '../types';
import { soundManager } from '../utils/audio';

interface UpgradeModalProps {
  stats: PlayerStats;
  onUpdateStats: (newStats: PlayerStats) => void;
  onClose: () => void;
}

export const UpgradeModal: React.FC<UpgradeModalProps> = ({ stats, onUpdateStats, onClose }) => {
  const upgrades = [
    {
      id: 'damage',
      name: 'Plasma Blaster Power',
      description: 'Increases projectile damage dealt to enemies and castle.',
      cost: 50,
      current: stats.damage,
      icon: <Zap className="w-5 h-5 text-amber-400" />,
      upgrade: () => {
        if (stats.credits >= 50) {
          soundManager.playPowerup();
          onUpdateStats({
            ...stats,
            credits: stats.credits - 50,
            damage: stats.damage + 15,
          });
        } else {
          soundManager.playHit();
        }
      },
    },
    {
      id: 'firerate',
      name: 'Rapid Fire Rate',
      description: 'Increases weapons firing speed per second.',
      cost: 75,
      current: stats.fireRate,
      icon: <ArrowUp className="w-5 h-5 text-cyan-400" />,
      upgrade: () => {
        if (stats.credits >= 75) {
          soundManager.playPowerup();
          onUpdateStats({
            ...stats,
            credits: stats.credits - 75,
            fireRate: stats.fireRate + 1.5,
          });
        } else {
          soundManager.playHit();
        }
      },
    },
    {
      id: 'health',
      name: 'Reinforced Hull',
      description: 'Increases maximum player health & repairs current HP.',
      cost: 60,
      current: stats.maxHealth,
      icon: <Heart className="w-5 h-5 text-emerald-400" />,
      upgrade: () => {
        if (stats.credits >= 60) {
          soundManager.playPowerup();
          const newMax = stats.maxHealth + 50;
          onUpdateStats({
            ...stats,
            credits: stats.credits - 60,
            maxHealth: newMax,
            health: newMax,
          });
        } else {
          soundManager.playHit();
        }
      },
    },
    {
      id: 'shield',
      name: 'Energy Shield Generator',
      description: 'Increases maximum energy shield capacity.',
      cost: 60,
      current: stats.maxShield,
      icon: <Shield className="w-5 h-5 text-blue-400" />,
      upgrade: () => {
        if (stats.credits >= 60) {
          soundManager.playPowerup();
          const newShield = stats.maxShield + 50;
          onUpdateStats({
            ...stats,
            credits: stats.credits - 60,
            maxShield: newShield,
            shield: newShield,
          });
        } else {
          soundManager.playHit();
        }
      },
    },
  ];

  return (
    <div className="absolute inset-0 z-30 flex items-center justify-center bg-slate-950/85 backdrop-blur-md p-4">
      <div className="max-w-lg w-full bg-slate-900 border border-slate-800 rounded-2xl p-6 shadow-2xl text-slate-100 flex flex-col">
        {/* Header */}
        <div className="flex items-center justify-between pb-4 border-b border-slate-800 mb-6">
          <div className="flex items-center gap-2">
            <ShoppingBag className="w-5 h-5 text-amber-400" />
            <h2 className="text-lg font-bold text-white">Armory & Upgrades</h2>
          </div>
          <div className="flex items-center gap-4">
            <span className="text-emerald-400 font-mono font-bold text-sm">
              Credits: ${stats.credits}
            </span>
            <button
              onClick={() => {
                soundManager.playClick();
                onClose();
              }}
              className="p-1.5 hover:bg-slate-800 rounded-lg text-slate-400 hover:text-white transition-colors cursor-pointer"
            >
              <X className="w-5 h-5" />
            </button>
          </div>
        </div>

        {/* Upgrades List */}
        <div className="flex flex-col gap-3 mb-6">
          {upgrades.map((item) => (
            <div
              key={item.id}
              className="flex items-center justify-between p-3.5 bg-slate-950/60 border border-slate-800/80 rounded-xl hover:border-slate-700 transition-all"
            >
              <div className="flex items-center gap-3">
                <div className="p-2.5 rounded-xl bg-slate-900 border border-slate-800">
                  {item.icon}
                </div>
                <div>
                  <h4 className="text-sm font-semibold text-slate-200">{item.name}</h4>
                  <p className="text-xs text-slate-400 max-w-xs">{item.description}</p>
                  <span className="text-[10px] text-slate-500 font-mono mt-0.5 block">
                    Current Level / Stat: {item.current}
                  </span>
                </div>
              </div>
              <button
                onClick={() => item.upgrade()}
                disabled={stats.credits < item.cost}
                className={`px-4 py-2 text-xs font-semibold rounded-xl transition-all cursor-pointer whitespace-nowrap ${
                  stats.credits >= item.cost
                    ? 'bg-amber-500 hover:bg-amber-400 text-slate-950 shadow-md shadow-amber-500/20'
                    : 'bg-slate-800 text-slate-500 cursor-not-allowed border border-slate-700'
                }`}
              >
                Buy (${item.cost})
              </button>
            </div>
          ))}
        </div>

        {/* Resume Button */}
        <button
          onClick={() => {
            soundManager.playClick();
            onClose();
          }}
          className="w-full bg-slate-800 hover:bg-slate-700 text-slate-200 font-semibold py-3 rounded-xl transition-all text-xs border border-slate-700 cursor-pointer"
        >
          Return to Battle
        </button>
      </div>
    </div>
  );
};
