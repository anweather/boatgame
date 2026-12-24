using System.Collections.Generic;
using UnityEngine;

// The people of a village are solid to the player on foot (-people-make-way, -village-weather), an arm's length off (D50): whoever draws them says where those near this eye stand and where their faces are (Stand), and the player's own step is bent round them (Step). With room it ends no nearer than keeps the eye Arm from a face; where the step then gets nowhere, though there is a way beyond, the room is given up a little at a time, first to Round from middle to middle and at the very last altogether, so that nobody stops the player. It slides along them, never pushes the player about, and is left to the bit as it was when nobody is there. One walker is a SolidWalk; SolidFolk is this machine's own player's.
public sealed class SolidWalk
{
    public const float Round = 0.46f, HighApart = 1.4f, Near = 5f, Arm = 0.75f, Nose = 0.12f, Spare = 0.04f, Closest = 0.56f, SlidesLeast = 0.8f;
    public const float GivesUp = 0.16f, TakesBack = 1.2f, Patience = 0.1f, SlowShare = 0.3f, BacksOut = 2f;

    sealed class Whose
    {
        public List<Vector3> at;
        public List<FaceNear> faces;
        public Room[] room = new Room[0];
    }

    struct Room
    {
        public float given, stuck;
        public int side;
        public bool turned, met;
    }

    readonly Dictionary<object, Whose> stand = new();
    Vector3 before, wished;
    bool stepped;

    public bool Any => stand.Count > 0;

    public void Stand(object whose, List<Vector3> at, List<FaceNear> faces = null)
    {
        if (at == null || at.Count == 0)
        {
            stand.Remove(whose);
            return;
        }
        if (!stand.TryGetValue(whose, out var w)) stand[whose] = w = new Whose();
        w.at = at;
        w.faces = faces;
        if (w.room.Length < at.Count) System.Array.Resize(ref w.room, at.Count);
    }

    public void Forget()
    {
        stand.Clear();
        stepped = false;
    }

    public static float FaceKept(float up, float given)
    {
        float flat = Mathf.Sqrt(Mathf.Max(0f, Arm * Arm - up * up)), close = Closest * Mathf.Min(1f, flat / Arm);
        return given <= 1f ? Mathf.Lerp(flat + Nose + Spare, close, given) : close * Mathf.Max(0f, 2f - given);
    }

    static float BodyKept(float given) => Round * Mathf.Clamp01(2f - given);

    public float Given(object whose)
    {
        float most = 0f;
        if (stand.TryGetValue(whose, out var w))
            for (int i = 0; i < w.at.Count; i++) most = Mathf.Max(most, w.room[i].given);
        return most;
    }

    public Vector3 Step(Vector3 at, Vector3 step, float dt = 1f / 60f, float eyeUp = 1.6f, System.Func<Vector3, bool> wayBeyond = null)
    {
        if (stand.Count == 0) return step;
        float wish = new Vector2(step.x, step.z).magnitude;
        bool slow = stepped && wish > 1e-5f && new Vector2(at.x - before.x, at.z - before.z).magnitude < SlowShare * new Vector2(wished.x, wished.z).magnitude;
        bool? beyond = null;
        foreach (var w in stand.Values)
            for (int i = 0; i < w.at.Count; i++)
            {
                ref var r = ref w.room[i];
                if (r.met && slow)
                {
                    r.stuck += dt;
                    if (r.stuck > Patience && !r.turned) (r.turned, r.side, r.stuck) = (true, -r.side, 0f);
                    else if (r.turned && (beyond ??= wayBeyond == null || wayBeyond(step / wish)) == true) r.given = Mathf.Min(2f, r.given + dt / (r.given < 1f ? GivesUp : GivesUp * 0.6f));
                }
                else if (!r.met) (r.given, r.stuck, r.turned) = (Mathf.Max(0f, r.given - dt / TakesBack), 0f, r.turned && r.given > 0f);
                r.met = false;
            }
        (before, wished, stepped) = (at, step, true);
        for (int turn = 0; turn < 2; turn++)
            foreach (var w in stand.Values)
                for (int i = 0; i < w.at.Count; i++)
                {
                    ref var r = ref w.room[i];
                    if (Mathf.Abs(w.at[i].y - at.y) > HighApart) continue;
                    if (w.faces != null)
                    {
                        var f = w.faces[i];
                        step = About(at, step, f.at, FaceKept(f.at.y - at.y - eyeUp, r.given), BacksOut * dt, ref r);
                    }
                    step = About(at, step, w.at[i], BodyKept(r.given), BacksOut * dt, ref r);
                }
        return step;
    }

    static Vector3 About(Vector3 at, Vector3 step, Vector3 body, float round, float backs, ref Room r)
    {
        var from = new Vector2(at.x - body.x, at.z - body.z);
        var by = new Vector2(step.x, step.z);
        float was = from.magnitude, along = by.sqrMagnitude;
        if (round <= 0f || along < 1e-10f || Vector2.Dot(from, by) >= 0f) return step;
        float u = Mathf.Clamp01(-Vector2.Dot(from, by) / along), least = (from + by * u).magnitude, keep = Mathf.Min(round, was + backs);
        if (least >= keep - 1e-5f) return step;
        r.met = true;
        var away = was > 1e-4f ? from / was : -by.normalized;
        var side = new Vector2(away.y, -away.x);
        float pace = by.magnitude, slides = Vector2.Dot(by, side);
        if (r.side == 0 || !r.turned && Mathf.Abs(slides) > 0.3f * pace) r.side = slides < 0f ? -1 : 1;
        if (slides * r.side < SlidesLeast * pace) slides = SlidesLeast * pace * r.side;
        var to = from + side * slides;
        if (to.magnitude < keep) to = to.normalized * keep;
        var bent = to - from;
        float most = Mathf.Max(pace, was < round ? backs : 0f);
        if (bent.magnitude > most) bent = bent.normalized * most;
        return new Vector3(bent.x, step.y, bent.y);
    }
}

public static class SolidFolk
{
    public const float Round = SolidWalk.Round, Near = SolidWalk.Near, Arm = SolidWalk.Arm;

    static readonly SolidWalk own = new();

    public static float FaceKept(float up, float given) => SolidWalk.FaceKept(up, given);

    public static bool Any => own.Any;

    public static void Stand(object whose, List<Vector3> at, List<FaceNear> faces = null) => own.Stand(whose, at, faces);

    public static void Forget() => own.Forget();

    public static Vector3 Step(Vector3 at, Vector3 step, float dt = 1f / 60f, float eyeUp = 1.6f, System.Func<Vector3, bool> wayBeyond = null) => own.Step(at, step, dt, eyeUp, wayBeyond);
}
