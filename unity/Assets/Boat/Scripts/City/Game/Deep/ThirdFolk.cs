using System.Collections.Generic;
using UnityEngine;

// The people of the third note as one sees them (brief 390), out of what is kept (ThirdKeeping) and sung (ThirdSung): the child who swims ahead and spins when it laughs, the one who hauls in time with his call, the one before the shut door, whose hand leaves it; the light that runs over their skin as fast as the two notes beat and stands when they agree; the net on its rope and the door, laid among the small things; and those of the town who light at the hour of the lamps. The town's own who would stand in the same place are away.
public sealed class ThirdFolk
{
    public const string Hauling = "hauling", AtTheDoor = "a hand on the shut door", Leaning = "leaning to whoever stayed", Glad = "glad, all of it", Listening = "listening", Darting = "darting";
    public const float AwayWithin = 2.2f, Eyes = 0.92f, Sits = 0.53f, Town = 16f, Spins = 5.2f, NetFaces = 0.55f, DoorFaces = Mathf.PI + 0.3f, ThingsTo = 40f, HangsFrom = 1.15f, Rise = 0.8f, Knot = 1.2f;
    const int Catch = 14;
    const int LeftHand = 17, RightHand = 20;

    static readonly Vector3 Cord = new(0.92f, 0.84f, 0.6f), Leaf = new(0.2f, 0.27f, 0.32f);
    static readonly string[] caught = { "sponge0", "shell", "star" };
    static readonly float[] sizes = { 0.2f, 0.17f, 0.16f };
    static readonly Vector3[] colours = { new(0.9f, 0.52f, 0.3f), new(0.92f, 0.8f, 0.62f), new(0.8f, 0.36f, 0.4f) };

    readonly DeepFolkKept folk;
    public readonly DeepPerson[] three;
    public readonly ThirdKeeping kept;
    public readonly ThirdSung sung = new();
    bool laid;

    public ThirdFolk(DeepFolkKept folk, ThirdKeeping kept)
    {
        (this.folk, this.kept, three) = (folk, kept, folk.cast.third);
        foreach (var p in three)
        {
            p.Begins();
            p.bare = true;
        }
        foreach (var s in folk.cast.souls)
            foreach (var at in new[] { ThirdKeeping.NetAt, ThirdKeeping.AloneAt, ThirdKeeping.Stations[0] }) s.away |= Vector3.Distance(s.day.at + Vector3.up, at) < AwayWithin;
    }

    DeepFolkKept.Build Of(DeepPerson p) => folk.builds[p.build];

    void Does(DeepPerson p, string act, float over) => p.Does(Of(p).Of(act), over);

    public void Goes(float dt, Vector3 eye, List<DeepPerson> about)
    {
        sung.Step(kept, dt, eye);
        if (!laid) for (int i = 0; i < ThirdKeeping.Three; i++) Lies(i, three[i], true, 1f);
        laid = true;
        Child(dt);
        Net(dt);
        Alone(dt);
        for (int i = 0; i < ThirdKeeping.Three; i++)
        {
            var p = three[i];
            var l = kept.Best(i);
            p.mouth = 0.5f * Mathf.Max(sung.notes[i][0], sung.notes[i][1], sung.notes[i][2]);
            p.beats = new Vector4(l?.phase ?? 0f, l != null && kept.State(i) is ThirdState.Asks or ThirdState.Kept ? l?.shimmer ?? 0f : 0f, sung.lit[i], 0f);
            if (kept.State(i) != ThirdState.Asleep) about.Add(p);
        }
        Lights(about);
    }

    void Lights(List<DeepPerson> about)
    {
        foreach (var p in about)
        {
            if (System.Array.IndexOf(three, p) >= 0) continue;
            float much = sung.takes <= 0.02f ? 0f : sung.takes * ThirdSung.Soft((Town - p.far) / 8f);
            p.beats = much > 0.02f ? new Vector4(Mathf.Repeat((float)(kept.clock % 1000.0) * 0.35f + p.off, 1f), 0.5f * much, much, 0f) : Vector4.zero;
        }
    }

    static float Toward(Vector3 from, Vector3 to) => Mathf.Atan2(to.x - from.x, to.z - from.z);

    void Lies(int i, DeepPerson p, bool turns, float share)
    {
        var at = kept.At(i);
        var singer = kept.SingsTo(i);
        float faces = i == ThirdKeeping.Net && kept.State(i) != ThirdState.Full ? NetFaces : i == ThirdKeeping.Alone && Bows ? DoorFaces : singer is { } s ? Toward(at, s) : i == ThirdKeeping.Child && kept.State(i) == ThirdState.Hushed ? Toward(at, ThirdKeeping.AloneAt) : p.now.yaw;
        if (turns) p.now.yaw += (Mathf.Repeat(faces - p.now.yaw + Mathf.PI, 2f * Mathf.PI) - Mathf.PI) * share;
        p.now.tilt = 0f;
        p.now.at = at - Vector3.up * (Of(p).height * (i == ThirdKeeping.Alone ? Sits : Eyes));
        p.flow = Vector3.zero;
    }

    static float Share(float dt, float rate) => 1f - Mathf.Exp(-dt * rate);

    bool Bows => kept.State(ThirdKeeping.Alone) is ThirdState.Asks or ThirdState.Asleep || kept.State(ThirdKeeping.Alone) == ThirdState.Filled && kept.Since(ThirdKeeping.Alone) < 1f;

    void Child(float dt)
    {
        const int I = ThirdKeeping.Child;
        var p = three[I];
        var state = kept.State(I);
        float t = kept.Since(I);
        bool sungTo = kept.SungTo(I);
        p.feels = state == ThirdState.Laughs ? DeepFeeling.Joke : state == ThirdState.Hushed ? kept.State(ThirdKeeping.Alone) == ThirdState.Asks ? DeepFeeling.Afraid : DeepFeeling.Calm : sungTo ? DeepFeeling.Calm : DeepFeeling.Glad;
        var at = kept.ChildAt(t, out var way);
        if (way != Vector3.zero && state != ThirdState.Laughs)
        {
            Does(p, Darting, 0.35f);
            DeepFolk.Along(p, Of(p), at, way, false);
            p.gazes = null;
            p.keeps = true;
            return;
        }
        Does(p, state == ThirdState.Laughs ? Glad : state == ThirdState.Hushed || sungTo ? Listening : DeepFolk.Still, 0.4f);
        bool spins = state == ThirdState.Laughs && t > 1.5f && t < 2.7f;
        if (spins) p.now.yaw += dt * Spins;
        Lies(I, p, !spins, Share(dt, 3f));
        p.gazes = state == ThirdState.Hushed ? ThirdKeeping.AloneAt : kept.SingsTo(I);
        p.keeps = p.gazes == null;
    }

    void Net(float dt)
    {
        const int I = ThirdKeeping.Net;
        var p = three[I];
        bool full = kept.State(I) == ThirdState.Full;
        p.feels = full ? DeepFeeling.Glad : DeepFeeling.Calm;
        Does(p, full ? Glad : Hauling, 0.5f);
        if (!full) p.time = kept.Pull.t;
        Lies(I, p, true, Share(dt, 3f));
        p.gazes = full || kept.light > 0.5f && kept.judged == kept.Pull.turn ? kept.SingsTo(I) : ThirdKeeping.NetAt + new Vector3(0f, -2f, 0.4f);
        p.keeps = p.gazes == null;
    }

    void Alone(float dt)
    {
        const int I = ThirdKeeping.Alone;
        var p = three[I];
        var state = kept.State(I);
        bool turned = state == ThirdState.Filled && kept.Since(I) > 1f;
        p.feels = state == ThirdState.Filled ? DeepFeeling.Glad : DeepFeeling.Calm;
        Does(p, turned ? DeepFolk.Greeting : state == ThirdState.Kept ? Leaning : AtTheDoor, 1.6f);
        Lies(I, p, true, Share(dt, 1.1f));
        p.gazes = turned || state == ThirdState.Kept ? kept.SingsTo(I) : ThirdKeeping.Door;
        p.keeps = p.gazes == null;
    }

    public void Things(DeepHeld held, Vector3 eye)
    {
        if (Vector3.Distance(eye, ThirdKeeping.Door) < ThingsTo) held.Put("door", ThirdKeeping.Door + new Vector3(0.05f, 0f, 0.1f), 0.86f, new Vector3(0.3f, 0f, 0.95f), 0f, Leaf);
        if (kept.State(ThirdKeeping.Net) == ThirdState.Asleep || Vector3.Distance(eye, ThirdKeeping.NetAt) > ThingsTo) return;
        var p = three[ThirdKeeping.Net];
        var b = Of(p);
        Vector3 left = held.On(p, LeftHand, b.left), right = held.On(p, RightHand, b.right), hands = (left + right) * 0.5f;
        float low = ThirdKeeping.NetAt.y - HangsFrom - (ThirdNote.NetDeep - Mathf.Min(ThirdNote.NetDeep, sung.up)) * Rise, sway = 0.06f * Mathf.Sin((float)(kept.clock % 1000.0) * 0.9f);
        var at = new Vector3(hands.x + sway, low, hands.z + 0.03f);
        held.Put("net", at, 1.15f, Vector3.up, 0f, Cord);
        for (int i = 0; i < Catch; i++)
        {
            float wide = 0.27f * (1f - i / 30f);
            held.Put(caught[i % 3], at + new Vector3(wide * Mathf.Sin(i * 2.4f), -0.45f + 0.05f * i, wide * Mathf.Cos(i * 2.4f)), sizes[i % 3], new Vector3(Mathf.Sin(i), 1f, Mathf.Cos(i * 3f)), i, colours[i % 3]);
        }
        var knot = at + Vector3.up * Knot;
        foreach (var hand in new[] { left, right }) Rope(held, knot, hand);
    }

    static void Rope(DeepHeld held, Vector3 from, Vector3 to)
    {
        const float Piece = 0.25f;
        var way = to - from;
        float whole = way.magnitude;
        if (whole < 0.01f) return;
        for (float s = 0f; s < whole; s += Piece * 0.96f) held.Put("line", from + way * (Mathf.Min(s, Mathf.Max(0f, whole - Piece)) / whole), Piece, way / whole, 0f, Cord);
    }
}
