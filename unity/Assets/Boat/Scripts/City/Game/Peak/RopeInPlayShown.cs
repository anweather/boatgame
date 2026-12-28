using UnityEngine;

// What hold the rope shows and sounds like in the played world (RopeInPlay): its people, the lines of its ropes a line renderer each, the nets and the kite far off, what she says, and the sounds asked for by name.
public sealed partial class RopeInPlay
{
    void Show(float dt)
    {
        var cam = Camera.main;
        if (cam == null) return;
        var folk = made.folk;
        var eye = cam.transform.position;
        float far = (eye - Corner - RopeGround.Edge).magnitude;
        folk.wrist = Wrist();
        folk.Step(dt, keeping, crew);
        if (folk.says != null) Says(folk.says);
        speaks.Written(GameClock.Time, people.letters);
        people.Begin(Corner, eye, dt);
        bool here = keeping.Works(Hour) && far < SeesNets;
        for (int i = 0; i < folk.now.Length && here; i++) people.Person(i, folk.now[i], true, i != RopeFolk.Hers || keeping.round.outBy < 0f || keeping.round.stage >= RopeStage.Thread, i == RopeFolk.Hers ? folk.her.live : folk.kids[i - RopeFolk.Child].live, RopeFolk.Hatted(i));
        people.Draw(gameObject.layer);
        gutter.localRotation = RopeGround.GutterTurn(keeping.round.hung, clock);
        Lines(dt, here && far < NearTo);
        FarSigns(far);
    }

    Vector3? Wrist()
    {
        var r = keeping.round;
        if (r.stage != RopeStage.Thread) return null;
        int whose = r.First?.id ?? r.outer;
        if (whose != Shared.Me)
        {
            foreach (var c in Crews.Shared)
                if (Crews.Alive(c) && !c.IsOwner && c.Who == whose) return c.Palm(0, out _) - Corner;
            return null;
        }
        return LandCrew.Mine is { } s ? s.Palm(0, out _) - Corner : null;
    }

    void Lines(float dt, bool near)
    {
        if (near) lines.Lay(dt, keeping, made.folk, Friend(), keeping.Out(Shared.Me), (who, hand) => who == Shared.Me ? Held(who, hand) : null);
        int n = near ? lines.Used : 0;
        while (drawn.Count < n) drawn.Add(Line("A line of the rope"));
        for (int i = 0; i < drawn.Count; i++)
        {
            var line = drawn[i];
            bool shown = i < n;
            if (line.enabled != shown) line.enabled = shown;
            if (!shown) continue;
            var laid = lines.lines[i];
            line.sharedMaterial = KitDrawn.Material(laid.look);
            line.widthMultiplier = laid.round * 2f;
            line.positionCount = laid.at.Count;
            for (int k = 0; k < laid.at.Count; k++) line.SetPosition(k, laid.at[k]);
        }
    }

    void FarSigns(float far)
    {
        bool seen = far < SeesNets;
        if (nets.enabled != seen) nets.enabled = seen;
        if (kite.gameObject.activeSelf != seen) kite.gameObject.SetActive(seen);
        if (kiteLine.enabled != seen) kiteLine.enabled = seen;
        if (!seen) return;
        var gust = keeping.round.gust;
        RopeShapes.Nets(net, gust, clock);
        netMesh.SetVertices(net);
        kite.localPosition = RopeShapes.KiteAt(gust, clock);
        kiteLine.SetPosition(0, RopeShapes.TheKite.from);
        kiteLine.SetPosition(1, kite.localPosition);
    }

    void Says(string words)
    {
        var at = Corner + RopeGround.Edge;
        var who = new Person { town = new TalkTown { seed = RopeFolk.Seed, centre = World.Of(new Vector2(at.x, at.z)), name = "", voice = "peak", kind = SettlementKind.City }, index = 0, name = "the one who ties herself on", trade = "", age = AgeBand.Grown };
        speaks.Says(new TalkLine { kind = TalkKind.Reason, who = who, words = words, moment = TalkSettings.Default.Moment(GameClock.World) }, made.folk.people[RopeFolk.Hers].row, GameClock.Time, _ => Corner + made.folk.now[RopeFolk.Hers].at + Vector3.up * Mouth);
    }

    void Heard()
    {
        foreach (var c in felt.cues)
        {
            var (name, near, far) = RopeFelt.Sound(c.what);
            var at = c.what switch
            {
                RopeHeard.Creaks => RopeGround.Bend(keeping),
                RopeHeard.Hooked => PeakHanging.RopeHook,
                RopeHeard.Wind => RopeGround.Edge + new Vector3(-30f, 4f, -20f),
                RopeHeard.Snaps when !keeping.Tied(Shared.Me) => RopeGround.Bend(keeping),
                _ => Mine() is { } me ? RopeGround.Town(me.aside, me.high + 1.1f, me.back) : RopeGround.Edge,
            };
            Sounds.Once(name, Corner + at, c.loud, c.pitch, near, far);
        }
        int full = 0;
        foreach (var tub in PeakHanging.RopeTubs)
            if (lines.Full(tub, keeping.round.water)) full++;
        if (full > tubs && keeping.round.water < RopeKeeping.RunsOn) Sounds.Once(RopeFelt.Sound(RopeHeard.Drop).name, Corner + PeakHanging.RopeTubs[full - 1] + Vector3.up * 0.6f, 0.8f, 1f, 2f, 30f);
        tubs = full;
    }
}
