// The rope of hold the rope as the lines it is drawn by (-hold-the-rope, brief 389), each frame anew from the rule (RopeKeeping) and the bodies (RopeFolk): from her waist or a friend's over the boards or over the beam's edge, round the post as often as somebody walked round it, through every pair of hands that has it, and down to the coil at their feet; where it lies when nobody has it; the second line she never spoke of; the loop held open; the pole, the thread as it is tied; the water in the gutters as far as it has come. And where a hand is on it. Whoever draws gives each line a thickness and the kit's look, as a boat's sheets are drawn. Plain sums.
using System.Collections.Generic;
using UnityEngine;

public sealed class RopeLines
{
    public const float Rope = 0.011f, Second = 0.008f, Pole = 0.016f, Thread = 0.0052f, Water = 0.062f, PostHigh = 0.52f, PostRound = 0.112f, CoilRound = 0.21f, ATurn = 1.35f, PulseSpeed = 3.2f, SpillsRound = 0.013f;
    public const int Strands = 6;

    public sealed class Line
    {
        public string look;
        public float round;
        public readonly List<Vector3> at = new();
    }

    public readonly List<Line> lines = new();
    int used;
    readonly List<(Vector3 at, float gone)> course = RopeGround.Course();
    float clock, tuggedAt = -9f;
    int tugs;
    Vector3 pile;
    bool piled;

    public int Used => used;

    Line New(string look, float round)
    {
        if (used == lines.Count) lines.Add(new Line());
        var line = lines[used++];
        (line.look, line.round) = (look, round);
        line.at.Clear();
        return line;
    }

    static Vector3 Edge => RopeGround.Edge;

    static float Far(Vector3 a, Vector3 b) => (a - b).magnitude;

    public static Vector3 Toward(RopeKeeping k, RopeFolk folk, Vector3? friend)
    {
        var r = k.round;
        if (r.wound != 0f) return PeakHanging.RopePost + Vector3.up * 0.55f;
        return r.drop > 0.15f ? RopeGround.Bend(k) : Waist(k, folk, friend);
    }

    public static Vector3 Waist(RopeKeeping k, RopeFolk folk, Vector3? friend)
    {
        if (folk.loop is { } loop) return loop.at - Vector3.up * 0.25f * loop.leans;
        if (k.round.outer < 0 || friend is not { } at) return folk.her.Waist();
        float leans = k.round.stage == RopeStage.Leans ? k.round.lean : 0f;
        return at + new Vector3(0f, (k.round.low > 0.5f ? 0.45f : 0.96f) - 0.35f * leans, -0.9f * leans);
    }

    public static (Vector3 on, Vector3 along) Grip(Vector3 feet, bool sits, float leans, int hand, bool closed, Vector3 toward, float drawn)
    {
        var c = feet + new Vector3(0f, (sits ? 0.62f : 1.3f) - 0.05f * leans, 0.2f * leans);
        var d = new Vector3(toward.x - c.x, Mathf.Clamp((toward.y - c.y) * 0.4f, -0.4f, 0.3f), toward.z - c.z).normalized;
        var side = new Vector3(d.z, 0f, -d.x).normalized;
        float on = (hand == 0 ? closed ? 0.42f : 0.38f : closed ? 0.29f : 0.27f) + 0.03f * leans + drawn;
        return (c + d * on + side * (closed ? 0f : hand == 0 ? -0.07f : 0.11f) + Vector3.up * (closed ? hand == 0 ? -0.05f : -0.09f : 0.05f), d);
    }

    public static (Vector3 from, Vector3 to, Vector3 grip) OutPole(RopeKeeping k, float clock)
    {
        var r = k.round;
        var feet = RopeGround.Feet(k);
        if (r.stage != RopeStage.Leans || r.lean < 0.02f)
        {
            var held = feet + new Vector3(0.3f, 1.05f, -0.3f);
            return (held - Vector3.up * 0.95f, held + new Vector3(0.05f, 0.9f, 0f), held);
        }
        Vector3 to = RopeGround.GutterEnd(r.hung, clock), eyes = feet + new Vector3(0f, 1.55f - 0.35f * r.lean, -0.9f * r.lean), way = (to - eyes).normalized, grip = eyes + way * 0.55f - Vector3.up * 0.2f;
        return (grip - way * 0.4f, to - Vector3.up * 0.1f, grip);
    }

    public static (Vector3 on, Vector3 along)? OutGrip(RopeKeeping k, int hand, float clock)
    {
        var r = k.round;
        if (r.drop > 0.2f)
        {
            Vector3 waist = RopeGround.Feet(k) + Vector3.up * 0.96f, up = (RopeGround.Bend(k) - waist).normalized;
            return (waist + up * (hand == 0 ? 0.5f : 0.32f), up);
        }
        if (k.Ties && r.since < 2.9f || r.low > 0.4f || r.stage > RopeStage.Rests) return null;
        var (from, to, grip) = OutPole(k, clock);
        var way = (to - from).normalized;
        if (r.stage == RopeStage.Leans && r.lean >= 0.02f) return (hand == 0 ? grip + way * 0.2f : grip, way);
        return hand == 1 ? (grip, way) : null;
    }

    public bool Full(Vector3 tub, float water)
    {
        for (int i = 3; i < course.Count; i++)
        {
            var (a, from) = course[i - 1];
            var (b, to) = course[i];
            if (tub.x >= Mathf.Min(a.x, b.x) && tub.x <= Mathf.Max(a.x, b.x)) return water >= Mathf.Lerp(from, to, (tub.x - a.x) / (b.x - a.x));
        }
        return false;
    }

    void Sagged(Line into, Vector3 a, Vector3 b, float along, int steps, float hums = 0f, float blows = 0f)
    {
        float d = Far(a, b), sag = Mathf.Min(1.7f, Mathf.Sqrt(Mathf.Max(0f, (along - d) * d * 3f / 8f)));
        for (int i = 0; i <= steps; i++)
        {
            float u = i / (float)steps, hump = 4f * u * (1f - u), front = 1f - (clock - tuggedAt) * PulseSpeed;
            var p = Vector3.Lerp(a, b, u);
            p.y -= sag * hump;
            p.x += hump * (blows * (0.12f + sag * 0.5f) + hums * Mathf.Sin(clock * 61f) * 0.011f);
            p.y += hump * (hums * Mathf.Sin(clock * 53f) * 0.009f + blows * 0.1f * Mathf.Sin(clock * 9f + u * 9f));
            if (front > -0.2f) p.y += 0.09f * Mathf.Exp(-(u - front) * (u - front) / 0.0081f) * Mathf.Sqrt(hump);
            if (p.z > Edge.z - 0.05f) p.y = Mathf.Max(p.y, Edge.y + (p.z < Edge.z + 0.14f ? 0.17f : 0.02f));
            else if (Mathf.Abs(p.x - Edge.x) < 0.19f && a.y > PeakHanging.RopeBeamTop - 0.05f) p.y = Mathf.Max(p.y, PeakHanging.RopeBeamTop + 0.02f);
            into.at.Add(p);
        }
    }

    Vector3 Coil(Vector3 at, float metres)
    {
        float turns = Mathf.Clamp(metres / ATurn, 0f, 9f);
        if (turns < 0.2f) return at;
        var line = New(CityLooks.Rope, Rope);
        for (int i = 0; i <= turns * 13f; i++)
        {
            float a = i / 13f * Mathf.PI * 2f, round = CoilRound + 0.035f * Mathf.Sin(a * 0.37f + 1f), k = i / 13f;
            line.at.Add(at + new Vector3(Mathf.Cos(a) * round + 0.03f * Mathf.Sin(k * 2.1f), 0.02f + 0.013f * k + 0.008f * Mathf.Sin(a * 2f), Mathf.Sin(a) * round * 0.9f));
        }
        return line.at[^1];
    }

    void Round(Vector3 at, float yaw, float wide, float turns, float tilt = 0f)
    {
        var line = New(CityLooks.Rope, Rope);
        float s = Mathf.Sin(yaw), c = Mathf.Cos(yaw);
        for (int i = 0; i <= turns * 14f; i++)
        {
            float a = i / 14f * Mathf.PI * 2f, x = Mathf.Cos(a) * wide * 1.06f, z = Mathf.Sin(a) * wide * 0.84f * (1f - 0.8f * tilt);
            line.at.Add(at + new Vector3(x * c + z * s, i / 14f * Rope * 2f + Mathf.Sin(a) * wide * tilt, z * c - x * s));
        }
    }

    public void Lay(float dt, RopeKeeping k, RopeFolk folk, Vector3? friend, bool ownWaist, System.Func<int, int, (Vector3 on, Vector3 along)?> hands)
    {
        used = 0;
        clock += dt;
        var r = k.round;
        if (r.tugs != tugs) (tugs, tuggedAt) = (r.tugs, r.tugs > tugs ? clock : tuggedAt);
        var tip = Waist(k, folk, friend);
        float yaw = folk.her.yaw;
        if (folk.loop is { } loop) Round(loop.at, loop.yaw, 0.24f, 2f, loop.leans);
        else if ((r.stage != RopeStage.Ties || r.since > 4f) && r.outer < 0 && r.stage < RopeStage.Coils && r.stage != RopeStage.Done) Round(tip, yaw, 0.16f, 2f);
        else if (r.outer >= 0 && !ownWaist && r.stage < RopeStage.Thread) Round(tip, 0f, 0.17f, 2f);
        if (r.stage is >= RopeStage.Goes and <= RopeStage.Returns or RopeStage.Caught or RopeStage.Alone) Other(k, tip);
        if (folk.pole is { } pole) Between(CityLooks.WornPlank, Pole, pole.from, pole.to);
        else if (r.outer >= 0 && r.stage is >= RopeStage.Goes and <= RopeStage.Rests && r.drop <= 0.2f && r.low < 0.4f && !(k.Ties && r.since < 2.9f))
        {
            var (from, to, _) = OutPole(k, clock);
            Between(CityLooks.WornPlank, Pole, from, to);
        }
        if (folk.strand is { } strand)
        {
            var line = New(PeakParts.Blue, Thread * 0.7f);
            Sagged(line, strand.from, strand.to, Far(strand.from, strand.to) + 0.03f, 8);
        }
        Main(k, folk, tip, hands);
        Runs(k);
    }

    void Between(string look, float round, Vector3 a, Vector3 b)
    {
        var line = New(look, round);
        line.at.Add(a);
        line.at.Add(b);
    }

    void Other(RopeKeeping k, Vector3 tip)
    {
        var r = k.round;
        var line = New(CityLooks.OldRope, Second);
        Vector3 heel = new(Edge.x - 0.2f, PeakHanging.RopeBeamTop - 0.14f, Edge.z + 0.1f), bend = new(Edge.x - 0.2f, PeakHanging.RopeBeamTop - 0.05f, Edge.z - r.outBy);
        bool taut = r.stage is RopeStage.Caught or RopeStage.Alone;
        if (r.drop > 0.2f)
        {
            Sagged(line, heel, bend, Far(heel, bend) + (taut ? 0f : 0.1f), 10);
            Sagged(line, bend, tip, Far(bend, tip) + (taut ? 0f : Mathf.Max(0f, RopeRound.Second - r.drop) * 0.35f), 10);
        }
        else Sagged(line, heel, tip - Vector3.up * 0.02f, Far(heel, tip) + 0.35f + 0.075f * Mathf.Max(0f, RopeRound.BeamEnd - r.outBy), 16, 0f, r.gust.Here * 0.4f);
    }

    void Main(RopeKeeping k, RopeFolk folk, Vector3 tip, System.Func<int, int, (Vector3 on, Vector3 along)?> hands)
    {
        var r = k.round;
        var beside = Edge + new Vector3(0.5f, 0f, 0.8f);
        if (r.stage == RopeStage.Ties)
        {
            if (r.since >= 2f) Sagged(New(CityLooks.Rope, Rope), tip, beside + new Vector3(0f, 0.14f, 0.2f), 1.9f, 14);
            Coil(beside, r.since < 2f ? 12f : 10f);
            return;
        }
        if (r.stage == RopeStage.Offers)
        {
            Held(folk, tip, beside);
            return;
        }
        if (r.stage >= RopeStage.Coils || r.stage is RopeStage.Thread or RopeStage.Done)
        {
            Coiled(r, folk, beside);
            return;
        }
        var line = New(CityLooks.Rope, Rope);
        float hums = Mathf.Clamp01((r.load - 40f) / 260f), blows = r.gust.Here;
        var bend = RopeGround.Bend(k);
        var h = r.First;
        if (h == null || r.lies)
        {
            var lies = Edge + new Vector3(0.3f, 0.03f, 0.5f);
            if (r.drop > 0.15f)
            {
                Sagged(line, tip, bend, Far(tip, bend) + 0.3f, 8);
                Sagged(line, bend, lies, Far(bend, lies) + 0.2f, 12);
            }
            else Sagged(line, tip, lies, Far(tip, lies) + 0.5f, 20, 0f, blows);
            if (r.stage is not RopeStage.Caught and not RopeStage.Alone) Coil(beside, 7f);
            return;
        }
        Through(k, line, tip, bend, h, hums, blows, hands);
    }

    static (Vector3 on, Vector3 along) Of(RopeHolder h, int hand, Vector3 toward, System.Func<int, int, (Vector3 on, Vector3 along)?> hands) =>
        hands(h.id, hand) ?? Grip(RopeGround.Town(h.aside, 0f, h.back), h.sits, h.leans ? 1f : 0f, hand, hand == 0 ? h.left : h.right, toward, 0f);

    void Through(RopeKeeping k, Line line, Vector3 tip, Vector3 bend, RopeHolder h, float hums, float blows, System.Func<int, int, (Vector3 on, Vector3 along)?> hands)
    {
        var r = k.round;
        var post = PeakHanging.RopePost + Vector3.up * PostHigh;
        var toward = r.wound != 0f ? post : r.drop > 0.15f ? bend : tip;
        Vector3 front = Of(h, 0, toward, hands).on, rear = Of(h, 1, toward, hands).on, to = r.wound == 0f ? front : post + new Vector3(r.wound > 0f ? -PostRound : PostRound, 0f, -0.02f);
        float slack = Mathf.Max(0f, r.Slack);
        if (r.drop > 0.15f)
        {
            Sagged(line, tip, bend, Far(tip, bend) + 0.02f, 8, hums);
            Sagged(line, bend, to, Far(bend, to) + slack, 16, hums, blows * 0.3f);
        }
        else Sagged(line, tip, to, Far(tip, to) + slack, 26, hums, blows * (0.3f + slack));
        if (r.wound != 0f)
        {
            float a0 = Mathf.Atan2(to.z - post.z, to.x - post.x) + (r.wound > 0f ? 0.3f : -0.3f);
            int n = Mathf.Max(6, Mathf.RoundToInt(Mathf.Abs(r.wound) * 5f));
            for (int i = 0; i <= n; i++)
            {
                float a = a0 + r.wound * i / n;
                line.at.Add(post + new Vector3(Mathf.Cos(a) * PostRound, 0.02f * Mathf.Abs(r.wound) * i / n, Mathf.Sin(a) * PostRound));
            }
            Sagged(line, line.at[^1], front, Far(line.at[^1], front) + 0.01f, 6, hums);
        }
        line.at.Add(front);
        line.at.Add(rear);
        var at = rear;
        foreach (var o in r.holders)
        {
            if (o == h || o.Closed == 0) continue;
            var next = Of(o, 0, at, hands).on;
            Sagged(line, at, next, Far(at, next) + 0.05f, 8, hums * 0.5f);
            line.at.Add(at = Of(o, 1, at, hands).on);
        }
        var by = new Vector3(at.x - 0.32f, Edge.y, Mathf.Max(Edge.z + 0.5f, at.z + 0.3f));
        if (!piled || Far(pile, by) > 1.6f) (pile, piled) = (by, true);
        float left = Mathf.Max(0f, HeldRope.Whole - r.paid);
        if (left > 0.3f) Sagged(line, at, pile + new Vector3(0.2f, 0.04f + 0.013f * left / ATurn, 0f), Far(at, pile) + 0.35f, 10);
        Coil(pile, left);
    }

    void Held(RopeFolk folk, Vector3 tip, Vector3 beside)
    {
        Sagged(New(CityLooks.Rope, Rope), tip, beside + new Vector3(0f, 0.13f, 0.2f), 1.7f, 12);
        Vector3 last = Coil(beside, 9f), hand = folk.her.Palm(1), ahead = new(Mathf.Sin(folk.her.yaw), 0f, Mathf.Cos(folk.her.yaw));
        var line = New(CityLooks.Rope, Rope);
        Sagged(line, last, hand, Far(last, hand) + 0.35f, 12);
        for (int i = 1; i <= 5; i++) line.at.Add(hand + ahead * (0.05f * i) - Vector3.up * (0.012f * i * i));
        Between(CityLooks.Rope, 0.025f, line.at[^1], line.at[^1] - Vector3.up * 0.05f);
    }

    void Coiled(RopeRound r, RopeFolk folk, Vector3 beside)
    {
        if (r.stage is not RopeStage.Coils and not RopeStage.Stares and not RopeStage.Tomorrow)
        {
            Coil(beside, 12f);
            return;
        }
        float much = r.stage == RopeStage.Coils ? Mathf.Clamp01(r.since / 6.5f) : 1f;
        var hand = folk.her.Palm(0);
        var line = New(CityLooks.Rope, Rope);
        for (int i = 0; i <= Mathf.RoundToInt(1f + 6f * much) * 16; i++)
        {
            float a = i / 16f * Mathf.PI * 2f, k = i / 16f;
            line.at.Add(hand + new Vector3(Mathf.Sin(a) * (0.12f + 0.006f * k) + 0.008f * k, -0.24f + Mathf.Cos(a) * 0.25f, 0.012f * k + 0.03f * Mathf.Sin(a + k)));
        }
        if (much < 1f) Coil(beside, 9f * (1f - much));
    }

    void Runs(RopeKeeping k)
    {
        var r = k.round;
        Vector3 spout = PeakHanging.RopeSpout, end = r.hung >= 1f ? PeakHanging.RopeHook - Vector3.up * 0.02f : spout - Vector3.up * 34f;
        float blows = r.gust.Here;
        for (int strand = 0; strand < Strands; strand++)
        {
            var falls = New(CityLooks.SaltWhite, 0.018f - 0.002f * strand);
            float turn = strand * 2.1f;
            for (int i = 0; i <= 18; i++)
            {
                float u = i / 18f, d = (spout.y - end.y) * u * (r.hung >= 1f ? 1f : u), wide = 0.02f + 0.012f * Mathf.Min(d, 12f);
                falls.at.Add(new Vector3(spout.x + 0.0011f * blows * d * d + wide * Mathf.Sin(clock * 5.1f - d * 0.9f + turn), spout.y - d, spout.z + wide * Mathf.Cos(clock * 7.7f - d * 1.3f + turn)));
            }
        }
        if (r.water <= 0f) return;
        var line = New(CityLooks.SpringWater, Water);
        for (int i = 0; i < course.Count; i++)
        {
            var low = Vector3.down * 0.035f;
            if (course[i].gone <= r.water)
            {
                line.at.Add(course[i].at + low);
                continue;
            }
            if (i > 0) line.at.Add(Vector3.Lerp(course[i - 1].at, course[i].at, (r.water - course[i - 1].gone) / (course[i].gone - course[i - 1].gone)) + low);
            break;
        }
        foreach (var tub in PeakHanging.RopeTubs) Spills(tub, r.water);
    }

    void Spills(Vector3 tub, float water)
    {
        for (int i = 1; i < course.Count; i++)
        {
            var (a, from) = course[i - 1];
            var (b, to) = course[i];
            if (tub.x < Mathf.Min(a.x, b.x) || tub.x > Mathf.Max(a.x, b.x) || i < 3) continue;
            float u = (tub.x - a.x) / (b.x - a.x);
            if (water < Mathf.Lerp(from, to, u)) return;
            var p = Vector3.Lerp(a, b, u) - Vector3.up * 0.06f;
            float sways = 0.01f * Mathf.Sin(clock * 11f + tub.x);
            Between(CityLooks.SaltWhite, SpillsRound, new Vector3(p.x, p.y, p.z), new Vector3(tub.x + sways, tub.y + 0.6f, tub.z + 0.02f));
            return;
        }
    }
}
