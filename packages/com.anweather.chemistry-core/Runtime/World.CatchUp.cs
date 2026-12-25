// Catching up (docs/WORLD_STREAMING.md, "Part 2, second slice"): a chunk that
// deactivated while still live (the linger caps let it go, or a plan without
// lingering) remembers the tick it stopped, and when it next activates it first
// runs the ticks it missed, up to sim.json streaming.catchUpTicks. It runs
// alone: its neighbours are walls meanwhile, and only the passes over its own
// cells run (fire, water, gas, the weather on its cells, timers), each at the
// tick it missed and with that tick's weather. Every peer activates it at the
// same tick from the same cells, so every peer catches it up the same: the
// chunk switch is the command. C# only: the sandbox has no chunks.
using System;
using System.Collections.Generic;

namespace Chem
{
    public sealed partial class World
    {
        bool catchingUp;
        CatchUpRun pending;

        sealed class CatchUpRun
        {
            public Chunk Chunk;
            public Chunk[] Own;
            public RowSpan[] Span;
            public int Next, Last;
        }

        public int CaughtUp(int cx, int cy) => ChunkOrThrow(cx, cy).CaughtUp;

        public bool CatchUpPending => pending != null;

        public bool CatchUpSome(Func<bool> stop)
        {
            if (stop == null) throw new ArgumentNullException(nameof(stop));
            if (pending == null) return true;
            if (catchingUp) return false;
            var ch = pending.Chunk;
            if (!RunCatchUp(stop)) return false;
            Switched(ch, true);
            return true;
        }

        void FinishCatchUp()
        {
            if (pending != null && !catchingUp) CatchUpSome(Never);
        }

        static readonly Func<bool> Never = () => false;

        void Stop(Chunk ch) => ch.StoppedAt = Tick - ch.LastLive < Rules.Sim.Streaming.SettleTicks ? Tick : NeverLive;

        bool Resume(Chunk ch, Func<bool> stop)
        {
            int stopped = ch.StoppedAt;
            ch.StoppedAt = NeverLive;
            ch.SnapValid = false;
            ch.CaughtUp = stopped == NeverLive ? 0 : Math.Max(0, Math.Min(Tick - stopped, Rules.Sim.Streaming.CatchUpTicks));
            if (ch.CaughtUp == 0)
            {
                ch.LastLive = Tick;
                return true;
            }
            var rows = new List<RowSpan>();
            AddRowSpans(new List<Chunk> { ch }, 0, 0, rows);
            pending = new CatchUpRun { Chunk = ch, Own = new[] { ch }, Span = rows.ToArray(), Next = stopped + 1, Last = stopped + ch.CaughtUp };
            return RunCatchUp(stop);
        }

        bool RunCatchUp(Func<bool> stop)
        {
            var run = pending;
            var ch = run.Chunk;
            var walls = new List<Chunk>();
            foreach (var n in new[] { ch.North, ch.East, ch.South, ch.West })
            {
                if (n == null || !n.Active) continue;
                n.Active = false;
                walls.Add(n);
            }
            int now = Tick;
            var weather = Weather;
            catchingUp = true;
            try
            {
                while (run.Next <= run.Last)
                {
                    Tick = run.Next++;
                    Weather = SkyNow();
                    TickFire(run.Span);
                    TickWater(run.Span);
                    TickGas(run.Span);
                    WeatherOnCells(run.Span, run.Own);
                    TickTimers(run.Span);
                    Array.Clear(ch.Marks, 0, ch.Marks.Length);
                    if (run.Next <= run.Last && stop()) break;
                }
            }
            finally
            {
                catchingUp = false;
                Tick = now;
                Weather = weather;
                foreach (var n in walls) n.Active = true;
            }
            if (run.Next <= run.Last) return false;
            pending = null;
            for (int d = 0; d < 4; d++) if (ch.EdgeLive[d] == run.Last) ch.EdgeLive[d] = Tick;
            ch.LastLive = Tick;
            return true;
        }
    }
}
