using System.Collections.Generic;
using UnityEngine;

// A bare hall of blocks for the tests of hands and ropes in a cave: a floor, walls round it, and a shelf four metres up with holds on its face; and one who is moved about in it.
public sealed class TriedCave
{
    public const float Dt = 1f / 60f, High = 4f;
    readonly List<float> all = new();
    public readonly List<CaveGrip> grips = new();
    public readonly List<CaveRope> ropes = new();
    public CaveSkin skin;

    public void Block(Vector3 lo, Vector3 hi)
    {
        Vector3 C(int i) => new((i & 1) == 0 ? lo.x : hi.x, (i & 2) == 0 ? lo.y : hi.y, (i & 4) == 0 ? lo.z : hi.z);
        foreach (var q in new[] { new[] { 0, 1, 3, 2 }, new[] { 4, 5, 7, 6 }, new[] { 0, 1, 5, 4 }, new[] { 2, 3, 7, 6 }, new[] { 0, 2, 6, 4 }, new[] { 1, 3, 7, 5 } })
            foreach (int i in new[] { q[0], q[1], q[2], q[0], q[2], q[3] })
            {
                var v = C(i);
                all.Add(v.x);
                all.Add(v.y);
                all.Add(v.z);
            }
    }

    public static TriedCave Shelf(float every = 0.45f, CaveGrip.Kind kind = CaveGrip.Kind.Ledge)
    {
        var h = new TriedCave();
        h.Block(new Vector3(-6f, -1f, -6f), new Vector3(6f, 0f, 6f));
        h.Block(new Vector3(-6f, 0f, 1f), new Vector3(6f, High, 6f));
        h.Block(new Vector3(-7f, 0f, -6f), new Vector3(-6f, 9f, 6f));
        h.Block(new Vector3(6f, 0f, -6f), new Vector3(7f, 9f, 6f));
        h.Block(new Vector3(-7f, 0f, -7f), new Vector3(7f, 9f, -6f));
        h.Block(new Vector3(-7f, High, 6f), new Vector3(7f, 9f, 7f));
        h.Block(new Vector3(-7f, 9f, -7f), new Vector3(7f, 10f, 7f));
        h.skin = new CaveSkin(h.all.ToArray());
        for (float y = every * 3f; y < High - 0.2f; y += every) h.grips.Add(new CaveGrip(kind, new Vector3(-0.6f, y, 0.98f), new Vector3(2.4f, y, 0.98f), Vector3.back));
        h.grips.Add(new CaveGrip(CaveGrip.Kind.Ledge, new Vector3(-0.6f, High, 0.99f), new Vector3(2.4f, High, 0.99f), Vector3.back));
        return h;
    }

    public sealed class One
    {
        public TriedCave hall;
        public CaveBody body;
        public CaveHands hands;
        public Vector3 look = Vector3.forward;
        public float highest, longest;

        public One(TriedCave hall, Vector3 at, int who = 0, CaveBodyNumbers n = null)
        {
            this.hall = hall;
            n ??= new CaveBodyNumbers();
            body = new CaveBody(hall.skin, n);
            body.Set(at);
            hands = new CaveHands(body, n, who) { grips = hall.grips, ropes = hall.ropes };
        }

        public void Step(bool left, bool right, Vector3 wish = default, bool ropes = true)
        {
            if (ropes) foreach (var r in hall.ropes) r.Step(Dt, hall.skin);
            hands.Step(Dt, left, right, look, wish);
            if (!hands.climbs) body.Step(Dt, wish, false, false);
            highest = Mathf.Max(highest, body.at.y);
            longest = Mathf.Max(longest, body.fell);
        }

        public float Until(System.Func<bool> there, bool left, bool right, float most = 30f)
        {
            float took = 0f;
            for (; took < most && !there(); took += Dt) Step(left, right);
            return took;
        }
    }
}
