import React from 'react';
import { Shield, Zap, ShoppingBag, Pause, Target, Compass, ChevronLeft, ChevronRight, Star } from 'lucide-react';
import { PlayerStats } from '../types';

interface HUDProps {
  stats: PlayerStats; palaceHealth: number; palaceMaxHealth: number;
  onSwitchLane: (direction: number) => void; onSetLane: (lane: number) => void;
  onShoot: () => void; onTriggerAbility: (type: 'laser' | 'shield' | 'emp') => void;
  onOpenShop: () => void; onPause: () => void;
}

export const HUD: React.FC<HUDProps> = ({ stats, palaceHealth, palaceMaxHealth, onSetLane, onShoot, onTriggerAbility, onOpenShop, onPause }) => {
  const safePalaceMax = Math.max(1, palaceMaxHealth);
  const safePalaceHealth = Math.min(Math.max(0, palaceHealth), safePalaceMax);
  const palacePercent = Math.max(0, Math.min(100, safePalaceHealth / safePalaceMax * 100));
  const hpPercent = Math.max(0, Math.min(100, stats.health / stats.maxHealth * 100));
  const shieldPercent = Math.max(0, Math.min(100, stats.shield / stats.maxShield * 100));
  const lanes = [{name:'LEFT',color:'text-sky-300',active:'border-sky-300 bg-sky-400/20'},{name:'FRONT',color:'text-amber-300',active:'border-amber-300 bg-amber-400/20'},{name:'RIGHT',color:'text-rose-300',active:'border-rose-300 bg-rose-400/20'}];
  return <div className="absolute inset-0 z-10 pointer-events-none select-none px-2 py-2 sm:p-4 flex flex-col justify-between">
    <div className="grid grid-cols-[auto_minmax(0,1fr)_auto] items-start gap-1.5 sm:gap-3 max-w-6xl w-full mx-auto">
      <div className="pointer-events-auto rounded-lg border border-white/10 bg-slate-950/75 backdrop-blur-md px-1.5 sm:px-2.5 py-2 text-[8px] sm:text-[10px] text-slate-200 shadow-xl">
        <div className="font-black tracking-widest text-amber-300">WAVE {stats.wave} / 10</div>
        <div className="mt-1 text-slate-300">ENEMIES REMAINING <b className="text-white">{Math.max(0, 14 + (stats.wave - 1) * 5)}</b></div>
      </div>
      <div className="min-w-0 rounded-lg border border-amber-400/35 bg-[#100d09]/80 backdrop-blur-md px-2 sm:px-3 py-2 shadow-[0_8px_35px_rgba(0,0,0,.45)]">
        <div className="flex flex-wrap justify-between gap-x-2 gap-y-0.5 text-[8px] sm:text-[11px] font-black tracking-[.08em] sm:tracking-[.16em] text-amber-200"><span>✦ DARK GOLD PALACE ✦</span><span>{Math.round(palacePercent)}% · {Math.ceil(safePalaceHealth).toLocaleString()} / {safePalaceMax.toLocaleString()}</span></div>
        <div className="mt-2 h-2 overflow-hidden rounded-full border border-amber-200/20 bg-black/70"><div className="h-full bg-gradient-to-r from-amber-800 via-amber-400 to-yellow-200 shadow-[0_0_12px_#eab308]" style={{width:`${palacePercent}%`}} /></div>
      </div>
      <div className="pointer-events-auto flex justify-end gap-1">
        <button onClick={onOpenShop} aria-label="Armory" className="rounded-lg border border-amber-300/25 bg-slate-950/65 p-2 text-amber-300 backdrop-blur"><ShoppingBag size={16}/></button>
        <button onClick={onPause} aria-label="Pause" className="rounded-lg border border-white/10 bg-slate-950/65 p-2 text-slate-200 backdrop-blur"><Pause size={16}/></button>
      </div>
    </div>
    <div className="flex items-end justify-between gap-2 w-full max-w-6xl mx-auto">
      <div className="pointer-events-auto hidden min-[390px]:block w-[94px] sm:w-36 rounded-xl border border-sky-300/25 bg-slate-950/65 p-2 backdrop-blur-md shadow-xl">
        <div className="mb-1 flex items-center gap-1 text-[9px] font-bold tracking-widest text-sky-200"><Compass size={12}/> TACTICAL MAP</div>
        <div className="relative h-16 rounded-md border border-sky-200/10 bg-sky-950/45 flex justify-around px-3 py-1">
          <span className="h-full w-1 rounded bg-sky-400/80"/><span className="h-full w-1 rounded bg-amber-400/80"/><span className="h-full w-1 rounded bg-rose-400/80"/>
          <span className="absolute bottom-1 text-white text-xs drop-shadow" style={{left:stats.lane===0?'15%':stats.lane===1?'48%':'81%'}}>▲</span>
        </div>
        <div className="mt-1 flex justify-between text-[7px] font-bold"><span className="text-sky-300">BLUE</span><span className="text-amber-300">GOLD</span><span className="text-rose-300">RED</span></div>
        <div className="mt-2 flex items-center gap-1"><Shield size={12} className="text-emerald-300"/><div className="h-1.5 flex-1 rounded bg-black/70"><div className="h-full rounded bg-emerald-400" style={{width:`${hpPercent}%`}}/></div></div>
        <div className="mt-1 h-1 rounded bg-black/70"><div className="h-full rounded bg-sky-400" style={{width:`${shieldPercent}%`}}/></div>
      </div>
      <div className="pointer-events-auto flex min-w-0 flex-col items-center gap-3 sm:gap-2">
        <div className="flex items-center gap-1.5 rounded-xl border border-amber-200/15 bg-slate-950/75 p-1.5 backdrop-blur-md">
          <button onClick={()=>onSetLane(0)} className={`rounded-lg border px-2.5 py-2 text-[9px] font-black ${stats.lane===0?lanes[0].active+' '+lanes[0].color:'border-transparent text-slate-300'}`}><ChevronLeft size={13} className="inline"/> LEFT</button>
          <button onClick={()=>onSetLane(1)} className={`rounded-lg border px-3 py-2 text-[9px] font-black ${stats.lane===1?lanes[1].active+' '+lanes[1].color:'border-transparent text-slate-300'}`}>[ FRONT ]</button>
          <button onClick={()=>onSetLane(2)} className={`rounded-lg border px-2.5 py-2 text-[9px] font-black ${stats.lane===2?lanes[2].active+' '+lanes[2].color:'border-transparent text-slate-300'}`}>RIGHT <ChevronRight size={13} className="inline"/></button>
        </div>
        <div className="mb-1 w-full max-w-[190px]"><div className="mb-1 flex justify-between text-[7px] font-black tracking-widest text-amber-200"><span>ENERGY CORE</span><span>{Math.min(100, stats.specialCharge)}%</span></div><div className="h-1.5 overflow-hidden rounded-full bg-slate-950/80"><div className="h-full rounded-full bg-gradient-to-r from-amber-500 to-yellow-100 shadow-[0_0_8px_#fbbf24]" style={{width: `${Math.min(100, stats.specialCharge)}%`}} /></div></div><div className="flex gap-3 sm:gap-2">
          <button onClick={onShoot} className="flex h-10 w-10 sm:h-11 sm:w-11 flex-col items-center justify-center rounded-full border border-amber-300/50 bg-amber-500/20 text-amber-200 shadow-[0_0_18px_rgba(245,158,11,.2)]"><Target size={16}/><span className="text-[6px] font-black">ATTACK</span></button>
          <button disabled={stats.specialCharge < 100} onClick={()=>onTriggerAbility('laser')} className="flex h-11 w-11 flex-col items-center justify-center rounded-full border border-orange-300/50 bg-orange-500/20 text-orange-200"><Star size={16}/><span className="text-[6px] font-black">SPECIAL</span></button>
          <button disabled={stats.specialCharge < 25} onClick={()=>onTriggerAbility('shield')} className="flex h-11 w-11 flex-col items-center justify-center rounded-full border border-sky-300/50 bg-sky-500/20 text-sky-200"><Zap size={16}/><span className="text-[6px] font-black">SHIELD</span></button>
        </div>
      </div>
    </div>
  </div>;
};
