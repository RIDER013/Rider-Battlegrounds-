import React from 'react';
import { Trophy, RotateCcw, Home, ShieldAlert, Clock3, Waves, Target } from 'lucide-react';
import { soundManager } from '../utils/audio';

interface GameOverModalProps {
  victory: boolean;
  score: number;
  wave: number;
  palaceHpLeft: number;
  elapsedSeconds: number;
  onRestart: () => void;
  onLobby: () => void;
}

const formatTime = (total: number) => `${Math.floor(total / 60).toString().padStart(2, '0')}:${Math.floor(total % 60).toString().padStart(2, '0')}`;

export const GameOverModal: React.FC<GameOverModalProps> = ({ victory, score, wave, palaceHpLeft, elapsedSeconds, onRestart, onLobby }) => {
  const wavesCleared = Math.max(0, wave - 1);
  return (
    <div className="absolute inset-0 z-30 flex items-center justify-center overflow-hidden bg-slate-950/45 px-4 py-6 backdrop-blur-[3px]">
      <div className="pointer-events-none absolute inset-0 bg-[radial-gradient(ellipse_at_center,transparent_12%,rgba(2,6,14,0.42)_100%)]" />
      {victory && <div aria-hidden="true" className="pointer-events-none absolute inset-0 overflow-hidden">
        {Array.from({ length: 18 }, (_, i) => <span key={i} className="absolute bottom-[-12px] h-1 w-1 rounded-full bg-amber-300 shadow-[0_0_10px_3px_rgba(251,191,36,0.65)] animate-[ember-rise_5s_ease-in_infinite]" style={{ left: `${(i * 37 + 9) % 100}%`, animationDelay: `${(i % 9) * -0.55}s`, animationDuration: `${4 + (i % 4)}s` }} />)}
      </div>}
      <section className="relative w-full max-w-sm overflow-hidden rounded-2xl border border-white/15 bg-slate-950/55 px-5 py-7 text-center text-white shadow-[0_24px_90px_rgba(0,0,0,0.55)] backdrop-blur-xl sm:px-8">
        <div className={`absolute inset-x-10 top-0 h-px ${victory ? 'bg-amber-300/80 shadow-[0_0_18px_3px_rgba(251,191,36,0.35)]' : 'bg-red-400/80 shadow-[0_0_18px_3px_rgba(248,113,113,0.35)]'}`} />
        <div className={`mx-auto mb-4 flex h-14 w-14 items-center justify-center rounded-2xl border ${victory ? 'border-amber-300/35 bg-amber-400/10 text-amber-300' : 'border-red-400/35 bg-red-500/10 text-red-400'}`}>
          {victory ? <Trophy className="h-7 w-7" /> : <ShieldAlert className="h-7 w-7" />}
        </div>
        <p className="mb-2 text-[9px] font-semibold uppercase tracking-[0.42em] text-white/45">{victory ? 'Citadel secured' : 'Combat record'}</p>
        <h1 className={`text-3xl font-black uppercase tracking-[0.12em] sm:text-4xl ${victory ? 'text-amber-200 drop-shadow-[0_0_18px_rgba(251,191,36,0.55)]' : 'animate-pulse text-red-400 drop-shadow-[0_0_18px_rgba(248,113,113,0.55)]'}`}>{victory ? 'Victory!' : 'Mission Failed'}</h1>
        {!victory && <p className="mt-1 text-[10px] font-bold uppercase tracking-[0.36em] text-red-200/65">Eliminated</p>}
        <p className="mx-auto mt-3 max-w-xs text-xs leading-relaxed text-slate-300/75">{victory ? 'The Golden Citadel stands under your command.' : 'The mission has ended. Regroup and return to the citadel.'}</p>
        <div className="mt-7 grid grid-cols-3 divide-x divide-white/10 rounded-xl border border-white/10 bg-white/[0.055] px-2 py-4 shadow-inner">
          <div className="flex min-w-0 flex-col items-center gap-1"><Target className={`h-4 w-4 ${victory ? 'text-amber-300' : 'text-red-300'}`} /><span className="text-[9px] uppercase tracking-wider text-slate-400">Score</span><strong className="text-sm font-bold tabular-nums">{score.toLocaleString()}</strong></div>
          <div className="flex min-w-0 flex-col items-center gap-1"><Waves className={`h-4 w-4 ${victory ? 'text-amber-300' : 'text-red-300'}`} /><span className="text-[9px] uppercase tracking-wider text-slate-400">Waves Cleared</span><strong className="text-sm font-bold tabular-nums">{wavesCleared}</strong></div>
          <div className="flex min-w-0 flex-col items-center gap-1">{victory ? <Clock3 className="h-4 w-4 text-amber-300" /> : <ShieldAlert className="h-4 w-4 text-red-300" />}<span className="text-[9px] uppercase tracking-wider text-slate-400">{victory ? 'Time' : 'Palace HP Left'}</span><strong className="text-sm font-bold tabular-nums">{victory ? formatTime(elapsedSeconds) : palaceHpLeft.toLocaleString()}</strong></div>
        </div>
        <div className="mt-6 flex flex-col gap-3 sm:flex-row">
          <button onClick={() => { soundManager.playClick(); onRestart(); }} className="flex flex-1 items-center justify-center gap-2 rounded-lg border border-amber-200/70 bg-gradient-to-b from-amber-300 to-amber-600 px-4 py-3.5 text-[11px] font-black uppercase tracking-[0.2em] text-slate-950 shadow-[0_0_22px_rgba(245,158,11,0.22)] transition hover:brightness-110 active:scale-[0.98]"><RotateCcw className="h-4 w-4" />{victory ? 'Play Again' : 'Retry'}</button>
          <button onClick={() => { soundManager.playClick(); onLobby(); }} className="flex flex-1 items-center justify-center gap-2 rounded-lg border border-white/15 bg-white/[0.07] px-4 py-3.5 text-[11px] font-bold uppercase tracking-[0.2em] text-slate-100 transition hover:bg-white/[0.13] active:scale-[0.98]"><Home className="h-4 w-4" />Lobby</button>
        </div>
      </section>
      <style>{`@keyframes ember-rise { 0% { transform: translate3d(0,0,0) scale(.6); opacity:0; } 12% {opacity:.85;} 85% {opacity:.65;} 100% {transform:translate3d(18px,-105vh,0) scale(1.25);opacity:0;} }`}</style>
    </div>
  );
};
