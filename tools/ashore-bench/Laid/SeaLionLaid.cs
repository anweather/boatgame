// The sea lion on the raft's oars before the bench's eyes (#1782): --animals lion lays the raft on the landing's sand, runs the game's own rule (SeaLionRule) with friends who walk up, wave, run and carry, and draws the animal by the game's own moves, with the raft, the oars and the friends as plain painted shapes in the animals' mesh. An eye is <what><metres>@<degrees>[@<up>]: asleep, scratch, yawn, risen, chasing, shoved, blowing, home (one oar gone), sniffs, eats, wades, watches; metres from the animal, degrees round it from the way to the sea, or from where it faces while it is up and after somebody.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine;

public sealed class SeaLionLaid
{
    const float Dt = 0.05f;

    readonly AshoreLife life;
    readonly Eyes eyes;
    readonly SeaLionBed.Laid laid;
    readonly Vector2 raft;
    readonly List<(Vector3 at, Vector3 normal, Color colour)> wood = new();
    SeaLionRule rule;
    AshorePose pose;
    double clock;
    readonly List<Friend> crew = new();
    readonly bool[] taken = new bool[2];
    Vector3? thing;

    sealed class Friend
    {
        public Vector2 at, was, ahead = Vector2.up;
        public PeopleShapes.Frame frame;
        public float phase, down;
        public int oar = -1;
        public Color cloth;
    }

    public SeaLionLaid(AshoreLife life, Eyes eyes)
    {
        this.life = life;
        this.eyes = eyes;
        var g = life.ground;
        var down = g.Seaward(g.landing);
        SeaLionBed.Laid? found = null;
        for (float along = 0f; along < 40f && found == null; along += 2f)
            foreach (int side in new[] { 1, -1 })
            {
                var p = g.landing + new Vector2(down.y, -down.x) * (along * side);
                for (int t = 0; t < 30 && g.Height(p) > 0.35f; t++) p += down * 0.5f;
                for (int t = 0; t < 30 && g.Height(p) < 0.35f; t++) p -= down * 0.5f;
                if (g.Clear(p) < 2.5f) continue;
                raft = p;
                found ??= SeaLionBed.Lay(g.Height, g.Clear, p, BoatDesign.Raft.length * 0.5f);
                if (found != null) break;
            }
        laid = found ?? throw new ArgumentException("no bed for a sea lion near this landing");
        Raft(g.Seaward(raft));
    }

    Vector3 On(Vector2 p, float up = 0f) => new(p.x, life.ground.Height(p) + up, p.y);

    void Raft(Vector2 sea)
    {
        var skins = RaftMade.Build(new RaftDressed { boom = 60f, fill = 0.35f, tuck = 0.55f }).skins;
        var at = Matrix4x4.TRS(On(raft, 0.22f), Quaternion.LookRotation(new Vector3(-sea.x, 0f, -sea.y), life.ground.Up(raft)), Vector3.one);
        foreach (var (look, piece) in skins)
        {
            var c = KitMesh.ColourOf(look).linear;
            c.a = 0f;
            for (int t = 0; t < piece.triangles.Count; t += 3)
            {
                var middle = (piece.vertices[piece.triangles[t]] + piece.vertices[piece.triangles[t + 1]] + piece.vertices[piece.triangles[t + 2]]) / 3f;
                if (OnAnOar(middle)) continue;
                for (int k = 0; k < 3; k++) wood.Add((at.MultiplyPoint3x4(piece.vertices[piece.triangles[t + k]]), at.MultiplyVector(piece.normals[piece.triangles[t + k]]).normalized, c));
            }
        }
    }

    static bool OnAnOar(Vector3 p)
    {
        for (int side = -1; side <= 1; side += 2)
        {
            Vector3 pivot = RaftParts.OarPivot(RaftKeeps.Hull, side, BoatDesign.Raft.beam * 0.5f), along = RaftParts.OarAlong(side).normalized, off = p - pivot;
            float t = Vector3.Dot(off, along);
            if (t is > -0.65f and < 3.2f && (off - along * t).magnitude < 0.17f && Mathf.Abs(t) > 0.13f) return true;
        }
        return false;
    }

    void Begin()
    {
        rule = new SeaLionRule { height = life.ground.Height };
        crew.Clear();
        taken[0] = taken[1] = false;
        thing = null;
        pose = default;
        clock = 5000.0;
        rule.Watches(1L, 4L, laid, clock);
    }

    void Lies()
    {
        rule.Says(SeaLionDoes.Comes, clock, laid.bed, 900f);
        Runs(6f, null);
    }

    void Runs(float seconds, Func<bool> until, SeaLionThing[] landed = null)
    {
        for (float t = 0f; t < seconds; t += Dt)
        {
            clock += Dt;
            var hears = new List<SeaLionHears>();
            for (int i = 0; i < crew.Count; i++)
            {
                var f = crew[i];
                float pace = (f.at - f.was).magnitude / Dt;
                f.was = f.at;
                f.down = Mathf.Max(0f, f.down - Dt);
                hears.Add(new SeaLionHears { who = i, at = f.at, able = f.down <= 0f, loud = SeaLionRule.Loud(pace, false, f.frame == PeopleShapes.Frame.Play, f.oar >= 0) });
            }
            rule.Step(clock, hears, landed);
            landed = null;
            if (rule.shoved >= 0) crew[rule.shoved].down = 2f;
            var at = rule.said.At(clock);
            pose = SeaLionMoves.Eased(pose, SeaLionMoves.Pose(rule.said, clock, life.ground.Height(at), life.ground.Up(at), rule.said.who >= 0 && rule.said.who < crew.Count ? crew[rule.said.who].at : null), Dt);
            if (until != null && until()) return;
        }
        if (until != null) throw new InvalidOperationException($"it never came to it: {rule.said.does}");
    }

    Friend Comes(Vector2 at, Color cloth)
    {
        var f = new Friend { at = at, was = at, cloth = cloth, frame = PeopleShapes.Frame.Stand };
        crew.Add(f);
        return f;
    }

    Vector2 Open(Vector2 bed)
    {
        Vector2 best = Vector2.up;
        float most = -1f;
        for (int k = 0; k < 32; k++)
        {
            var w = new Vector2(Mathf.Sin(k * Mathf.PI / 16f), Mathf.Cos(k * Mathf.PI / 16f));
            float d = 1f;
            for (; d < 16f; d += 0.5f)
            {
                var p = bed + w * d;
                if (life.ground.Height(p) is < 0.4f or > 2.1f || life.ground.Clear(p) < 0.7f || (p - raft).magnitude < 4f) break;
            }
            if (d <= most) continue;
            most = d;
            best = w;
        }
        return best;
    }

    Vector2 Beach(Vector2 p)
    {
        for (int t = 0; t < 30 && life.ground.Height(p) > 1.3f; t++) p += laid.down * 0.4f;
        for (int t = 0; t < 30 && life.ground.Height(p) < 0.6f; t++) p -= laid.down * 0.4f;
        return p;
    }

    static void Walks(Friend f, Vector2 to, float pace)
    {
        if (f.down > 0f) return;
        var way = to - f.at;
        if (way.magnitude < 0.05f) return;
        f.ahead = way.normalized;
        f.at += Vector2.ClampMagnitude(way, pace * Dt);
        f.phase += pace * Dt / 1.5f;
        f.frame = f.oar >= 0 ? PeopleShapes.Frame.Carry : PeopleShapes.Frame.Walk;
    }

    void Plays(string what)
    {
        Begin();
        Vector2 down = laid.down, side = new(down.y, -down.x), bed = laid.bed;
        side = Open(bed);
        if (what == "watches")
        {
            Runs(3f, null);
            Runs(12f, () => pose.own > 0.8f);
            return;
        }
        Lies();
        Color red = Plain(0.42f, 0.09f, 0.06f), blue = Plain(0.06f, 0.16f, 0.3f);
        switch (what)
        {
            case "asleep":
                Runs(40f, () => pose.rest > 0.97f);
                return;
            case "scratch":
                Runs(300f, () => pose.paw > 0.95f);
                return;
            case "yawn":
                Runs(300f, () => pose.own > 0.9f);
                return;
            case "sniffs":
            case "eats":
                var lands = bed + side * 3.4f - down * 1.6f;
                thing = On(lands, 0.06f);
                Runs(20f, () => rule.said.does == (what == "eats" ? SeaLionDoes.Eats : SeaLionDoes.Sniffs) && rule.said.pace <= 0f && clock - rule.said.since > 1.6, new[] { new SeaLionThing { id = 3, at = lands, fish = what == "eats" } });
                return;
        }
        var a = Comes(bed + side * 8f, red);
        var b = Comes(bed - side * 2f - down * 7.5f, blue);
        a.frame = PeopleShapes.Frame.Play;
        a.ahead = (bed - a.at).normalized;
        b.ahead = (bed - b.at).normalized;
        Runs(20f, () =>
        {
            if (rule.said.does != SeaLionDoes.Wakes && (a.at - bed).magnitude > 4.5f) Walks(a, bed, 1.2f);
            a.frame = PeopleShapes.Frame.Play;
            return rule.said.does == SeaLionDoes.Wakes && clock - rule.said.since > 0.9 && pose.own > 0.8f;
        });
        if (what == "risen") return;
        float runs = what == "shoved" ? 1.6f : 5.2f;
        float last = 0f;
        Runs(20f, () =>
        {
            if (rule.said.does == SeaLionDoes.Chases)
            {
                Walks(a, a.at + side * 4f, runs);
                last = (rule.said.At(clock) - bed).magnitude;
            }
            return what switch
            {
                "chasing" => last > 3.4f && pose.own > 0.6f,
                "shoved" => rule.said.does == SeaLionDoes.Shoves && clock - rule.said.since > 0.25,
                _ => rule.said.does == SeaLionDoes.Blows && clock - rule.said.since > 1.2,
            };
        });
        if (what is "chasing" or "shoved" or "blowing") return;
        b.oar = 0;
        taken[0] = true;
        b.at = b.was = SeaLionBed.Oar(bed, down, -1).at;
        rule.Lifted(1, false);
        Runs(20f, () =>
        {
            Walks(b, raft - down * 1.5f, 3f);
            return rule.said.does == SeaLionDoes.Returns && (rule.said.At(clock) - bed).magnitude < 5f;
        });
        if (what == "home") return;
        crew.Clear();
        rule.said.until = clock;
        Runs(60f, () => rule.said.does == SeaLionDoes.Leaves && life.ground.Height(rule.said.At(clock)) < -0.35f);
    }

    public (Vector3, Vector3) Eye(string name)
    {
        int digits = name.IndexOfAny("0123456789".ToCharArray());
        var parts = name.Substring(digits).Split('@').Select(w => float.Parse(w, CultureInfo.InvariantCulture)).ToArray();
        Plays(name.Substring(0, digits));
        float turn = (rule.said.does is SeaLionDoes.Chases or SeaLionDoes.Shoves or SeaLionDoes.Blows or SeaLionDoes.Wakes ? pose.facing : Mathf.Atan2(laid.down.x, laid.down.y)) + (parts.Length > 1 ? parts[1] : 180f) * Mathf.Deg2Rad;
        var at = new Vector2(pose.at.x, pose.at.z);
        var from = at + new Vector2(Mathf.Sin(turn), Mathf.Cos(turn)) * parts[0];
        var eye = On(from, parts.Length > 2 ? parts[2] : Eyes.Up);
        eye.y = Mathf.Max(eye.y, 1.2f);
        return (eye, pose.at + Vector3.up * 0.75f);
    }

    public string Said => $"{rule.said.does}, {crew.Count} friends";

    static Color Plain(float r, float g, float b) => new(r, g, b, 0f);

    public void Put(AshoreBody body, Vector3 eye)
    {
        AshoreShapes.Put(body, pose, eye);
        foreach (var (at, normal, colour) in wood) Corner(body, at, normal, colour);
        Color pale = Plain(0.36f, 0.25f, 0.14f);
        for (int i = 0; i < 2; i++)
        {
            if (taken[i] || rule.said.does == SeaLionDoes.Watches) continue;
            var (at, yaw) = SeaLionBed.Oar(laid.bed, laid.down, i == 0 ? -1 : 1);
            var up = life.ground.Up(at);
            Oar(body, On(at, i == 0 ? 0.03f : 0.075f), Vector3.ProjectOnPlane(new Vector3(Mathf.Sin(yaw), 0f, Mathf.Cos(yaw)), up).normalized, pale);
        }
        if (thing is { } nut) body.Bead(nut, 0.09f, Plain(0.2f, 0.13f, 0.07f));
        foreach (var f in crew) Person(body, f, pale);
    }

    static void Oar(AshoreBody body, Vector3 middle, Vector3 along, Color c)
    {
        float half = HeldPole.Oar.length * 0.5f;
        body.frame = AshoreBody.Frame.Still;
        body.rings[0] = new AshoreBody.Ring(middle - along * half, 0.024f, 0.024f, c, c);
        body.rings[1] = new AshoreBody.Ring(middle + along * (half - 0.7f), 0.024f, 0.024f, c, c);
        body.Tube(2, 6);
        body.rings[0] = new AshoreBody.Ring(middle + along * (half - 0.72f), 0.05f, 0.02f, c, c);
        body.rings[1] = new AshoreBody.Ring(middle + along * (half - 0.55f), 0.08f, 0.014f, c, c);
        body.rings[2] = new AshoreBody.Ring(middle + along * half, 0.08f, 0.012f, c, c);
        body.Tube(3, 6);
    }

    void Person(AshoreBody body, Friend f, Color pale)
    {
        var mesh = PeopleShapes.Figure(f.down > 0f ? PeopleShapes.Frame.Stand : f.frame, f.phase % 1f, false, "friend");
        var ahead = new Vector3(f.ahead.x, 0f, f.ahead.y);
        var turn = f.down > 0f ? Quaternion.LookRotation(Vector3.up, ahead) : Quaternion.LookRotation(ahead);
        var at = Matrix4x4.TRS(On(f.at, f.down > 0f ? 0.16f : 0.02f), turn, Vector3.one * 1.7f);
        Color[] colours = { Plain(0.35f, 0.19f, 0.11f), f.cloth, Plain(0.03f, 0.022f, 0.018f), Plain(0.5f, 0.45f, 0.36f) };
        foreach (var part in mesh.triangles)
            foreach (int k in part.Value) Corner(body, at.MultiplyPoint3x4(mesh.vertices[k]), at.MultiplyVector(mesh.normals[k]).normalized, colours[Mathf.Clamp(part.Key, 0, 3)]);
        if (f.oar >= 0) Oar(body, On(f.at, 1.05f) + new Vector3(ahead.z, 0f, -ahead.x) * 0.3f + ahead * 0.3f, (ahead + Vector3.up * 0.15f).normalized, pale);
    }

    static void Corner(AshoreBody body, Vector3 p, Vector3 n, Color c)
    {
        if (body.corners == body.verts.Length)
        {
            Array.Resize(ref body.verts, body.corners * 2);
            Array.Resize(ref body.normals, body.corners * 2);
            Array.Resize(ref body.colours, body.corners * 2);
        }
        if (body.indices == body.tris.Length) Array.Resize(ref body.tris, body.indices * 2);
        body.verts[body.corners] = p;
        body.normals[body.corners] = n;
        body.colours[body.corners] = c;
        body.tris[body.indices++] = body.corners++;
    }
}
