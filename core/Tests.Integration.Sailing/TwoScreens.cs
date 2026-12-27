// Two copies of one raft with a wire between them, as the game has them (#1772): the host sails the core's raft in real wind and sea and says her place thirty times a second, with the moment and its own clock; the friend's machine keeps the network's time, follows the host's clock (HostClockFollow, the game's own) and eases her from place to place. The network's part (its time, its easing of a copy, its window of 32 packets that wait for an answer) is written anew after how Netcode for GameObjects 2.13.3 and Unity Transport 2.7.4 behave. The wire is late, loses packets and stops; either machine may stand still. Each frame of the friend's gives two rows: what a report written in Update reads (this frame's clock, and the raft where the last frame drew her), and what one written after every LateUpdate reads (both as drawn). The friend's reports are judged as tools/lib/reports.mjs judges them.
using System.Collections.Generic;
using UnityEngine;

public sealed class NetworkClock
{
    const double Buffer = 0.05, Resets = 0.2, Eases = 0.01;

    double time, off, wanted, synced;
    bool begun;

    public double Now => time + off;

    public void Heard(double server)
    {
        synced = server;
        wanted = server - time - Buffer;
        begun = true;
    }

    public void Frame(double took)
    {
        if (!begun) return;
        time += took;
        if (System.Math.Abs(wanted - off) > Resets)
        {
            time += wanted;
            wanted = off = 0.0;
        }
        else off += took * (wanted > off ? Eases : -Eases);
        Heard(synced + took);
    }
}

public sealed class CopyEased
{
    const double TicksBehind = 2.0 / 30.0;
    const float Smooths = 0.1f;

    readonly Queue<(Vector3 at, double sent)> waiting = new();
    Vector3 from, next;
    (Vector3 at, double sent)? target;
    double begins;

    public Vector3 Shown { get; private set; }

    public void Heard(Vector3 at, double sent)
    {
        if (target == null && waiting.Count == 0) Shown = from = next = at;
        waiting.Enqueue((at, sent));
    }

    public void Frame(double server, float step)
    {
        double render = server - TicksBehind;
        if (target == null || target.Value.sent <= render)
        {
            bool taken = false;
            while (waiting.Count > 0 && waiting.Peek().sent <= server)
            {
                if (!taken)
                {
                    begins = target?.sent ?? waiting.Peek().sent;
                    from = next;
                    taken = true;
                }
                target = waiting.Dequeue();
            }
        }
        if (target == null) return;
        double span = target.Value.sent - begins;
        float t = span > 1e-9 ? Mathf.Clamp01((float)((render - begins) / span)) : 1f;
        next = Vector3.Lerp(from, target.Value.at, t);
        Shown = Vector3.Lerp(Shown, next, step / Smooths);
    }
}

public sealed class Wire
{
    const int Window = 32, Packet = 1200;
    const double Again = 0.2;

    sealed class Sent
    {
        public List<System.Action> says;
        public double comes, answered = double.PositiveInfinity;
        public bool here;
    }

    public double late = 0.001;
    public float lost;
    public System.Func<double, bool> silent = _ => false;

    readonly Queue<(int bytes, System.Action say)> waits = new();
    readonly List<Sent> flying = new();
    int count;

    bool Loses() => Mathf.Repeat(Mathf.Sin(++count * 12.9898f) * 43758.547f, 1f) < lost;

    double Arrives(double now)
    {
        double at = now + late;
        while (Loses()) at += Again;
        while (silent(at)) at += Again;
        return at;
    }

    public void Say(int bytes, System.Action say) => waits.Enqueue((bytes, say));

    public void Flush(double now)
    {
        while (flying.Count > 0 && flying[0].answered <= now) flying.RemoveAt(0);
        while (waits.Count > 0 && flying.Count < Window)
        {
            var p = new Sent { says = new(), comes = Arrives(now) };
            for (int full = 0; waits.Count > 0 && (full == 0 || full + waits.Peek().bytes <= Packet);)
            {
                var (bytes, say) = waits.Dequeue();
                full += bytes;
                p.says.Add(say);
            }
            flying.Add(p);
        }
    }

    public void Take(double now)
    {
        foreach (var p in flying)
        {
            if (p.here) continue;
            if (p.comes > now) return;
            p.here = true;
            p.answered = now + late;
            foreach (var say in p.says) say();
        }
    }
}

public sealed class TwoScreens
{
    public const double Tick = 1.0 / 30.0, MostStep = 0.1, Lag = 0.25, StallSeconds = 1.5, StallSettles = 1.0, HeldSettles = 2.0, Starts = 5.0;
    public const int OthersSaid = 600;

    public readonly struct Row
    {
        public readonly double real, clock, took;
        public readonly Vector3 inUpdate, asDrawn;
        public Row(double real, double clock, double took, Vector3 inUpdate, Vector3 asDrawn) => (this.real, this.clock, this.took, this.inUpdate, this.asDrawn) = (real, clock, took, inUpdate, asDrawn);
    }

    readonly System.Func<double, Vector3> raft;
    public readonly List<Row> rows = new();
    public readonly Wire wire = new();
    public double hostFrame = 1.0 / 60.0, friendFrame = 1.0 / 60.0;
    public (double at, double seconds)[] hostStops = { }, friendStops = { };

    public TwoScreens(System.Func<double, Vector3> raft) => this.raft = raft;

    static double Took(double from, double frame, (double at, double seconds)[] stops)
    {
        foreach (var (at, seconds) in stops)
            if (from <= at && at < from + frame) return frame + seconds;
        return frame;
    }

    public TwoScreens Run(double seconds)
    {
        var network = new NetworkClock();
        var copy = new CopyEased();
        var follow = new HostClockFollow();
        double hostReal = 0.0, game = 0.0, friendReal = 0.0, saidNow = 0.0, saidServer = double.NegativeInfinity, heard = 0.0, anchorNow = 0.0, anchorServer = 0.0, updated = 0.0;
        int ticked = 0;
        double hostTook = hostFrame, friendTook = friendFrame;
        while (friendReal < seconds)
        {
            if (hostReal <= friendReal)
            {
                game += System.Math.Min(hostTook, MostStep);
                int tick = (int)System.Math.Floor(hostReal / Tick + 1e-9);
                if (tick != ticked)
                {
                    double stamp = (tick - ticked > 1 ? ticked + 1 : tick) * Tick;
                    for (int t = ticked + 1; t <= tick; t++)
                    {
                        double at = t * Tick;
                        if (t % 30 == 0) wire.Say(4, () => network.Heard(at));
                    }
                    ticked = tick;
                    var place = raft(game);
                    double hostHeard = updated, now = saidNow, server = saidServer;
                    wire.Say(OthersSaid, () =>
                    {
                        copy.Heard(place, stamp);
                        heard = hostHeard;
                        anchorNow = now;
                        anchorServer = server;
                    });
                }
                updated = hostReal;
                if (System.Math.Abs(game - (saidNow + (hostReal - saidServer))) > 0.02) (saidNow, saidServer) = (game, hostReal);
                wire.Flush(hostReal);
                hostTook = Took(hostReal, hostFrame, hostStops);
                hostReal += hostTook;
                continue;
            }
            wire.Take(friendReal);
            network.Frame(friendTook);
            double clock = follow.At(anchorNow, anchorServer, 1f, heard, network.Now);
            var was = copy.Shown;
            copy.Frame(network.Now, (float)System.Math.Min(friendTook, MostStep));
            if (friendReal > Starts) rows.Add(new Row(friendReal, clock, friendTook, was, copy.Shown));
            friendTook = Took(friendReal, friendFrame, friendStops);
            friendReal += friendTook;
        }
        return this;
    }

    public float Apart(double clock, Vector3 shown)
    {
        float least = float.PositiveInfinity;
        for (int k = -10; k <= 10; k++)
        {
            var d = raft(clock + Lag * k / 10.0) - shown;
            least = Mathf.Min(least, new Vector2(d.x, d.z).magnitude);
        }
        return least;
    }

    public (float apart, Row at) WorstReported(bool drawn, double every = 1.0)
    {
        var worst = (apart: 0f, at: default(Row));
        for (double phase = 0.0; phase < every; phase += 0.05)
        {
            double due = Starts + phase, last = double.NaN, lastClock = double.NegativeInfinity, stalled = double.NegativeInfinity, resumed = double.NegativeInfinity;
            bool holding = false;
            foreach (var r in rows)
            {
                if (r.real < due) continue;
                due = r.real + every;
                bool held = lastClock >= r.clock;
                if (r.real - last > StallSeconds) stalled = r.clock;
                last = r.real;
                lastClock = r.clock;
                if (!held && holding) resumed = r.clock;
                holding = held;
                if (held || r.clock < resumed + HeldSettles || r.clock < stalled + StallSettles) continue;
                float apart = Apart(r.clock, drawn ? r.asDrawn : r.inUpdate);
                if (apart > worst.apart) worst = (apart, r);
            }
        }
        return worst;
    }

    public (float most, double seconds) DrawnApart(float over)
    {
        float most = 0f;
        double seconds = 0.0;
        foreach (var r in rows)
        {
            float apart = Apart(r.clock, r.asDrawn);
            most = Mathf.Max(most, apart);
            if (apart > over) seconds += System.Math.Min(r.took, MostStep);
        }
        return (most, seconds);
    }
}
