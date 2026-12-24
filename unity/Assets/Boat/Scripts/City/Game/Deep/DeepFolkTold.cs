using System.Collections.Generic;
using UnityEngine;

// What the shader is told of one person of the city under the sea (Shaders/DeepFolk.hlsl, brief 361) and what they hold or are wrapped in, laid among the small things: the same for the game (DeepFolkShown) and its bench (tools/deep-bench).
public struct DeepFolkTold
{
    public const float NearTo = 3f, MiddleTo = 9f, OwnTo = 20f;

    public Vector4 now, was, says, feels, turns, flow, beats;

    public static Vector3 Rows(DeepFolkKept.Clip c, float t)
    {
        float f = c.loops ? Mathf.Repeat(t / c.seconds, 1f) * c.frames : Mathf.Clamp01(t / c.seconds) * (c.frames - 1);
        int k = Mathf.Min((int)f, c.frames - 1), next = c.loops ? (k + 1) % c.frames : Mathf.Min(k + 1, c.frames - 1);
        return new Vector3(c.row + k, c.row + next, f - k);
    }

    public static DeepFolkTold Of(DeepFolkKept.Build b, DeepPerson p)
    {
        Vector3 now = Rows(b.clips[p.act], p.time), was = p.was < 0 ? now : Rows(b.clips[p.was], p.wasTime);
        float s = p.share, much = p.share >= 1f || p.was < 0 ? 1f : s * s * (3f - 2f * s);
        return new DeepFolkTold
        {
            now = new Vector4(now.x, now.y, now.z, much), was = new Vector4(was.x, was.y, was.z, p.number), says = new Vector4(p.Crest, p.Hands, p.Opens, p.Brows),
            feels = new Vector4(p.much[1], p.much[2], p.much[3], p.much[4]), turns = new Vector4(p.headTurn, p.headUp, p.Lid, p.clock), flow = p.flow, beats = p.beats,
        };
    }

    public static int Level(DeepFolkKept.Build b, float away, bool low) => Level(b, StandIns.Seen(away, low));

    static int Level(DeepFolkKept.Build b, float far) => b.ours ? far < OwnTo ? 0 : 1 : far < NearTo ? 0 : far < MiddleTo ? 1 : 2;

    public static bool Holds(DeepFolkKept.Build b, DeepPerson p) => !p.bare && b.clips[p.act].held;
}

public struct DeepExtra
{
    public string shape;
    public DeepOne one;
    public Matrix4x4 stood;
}

public sealed class DeepHeld
{
    public const float HeldTo = 34f, BowsTo = 40f, FishTo = 46f;

    static readonly Vector3 Pale = new(0.88f, 0.8f, 0.62f), Rose = new(0.86f, 0.48f, 0.5f), Reed = new(0.72f, 0.64f, 0.44f), Amber = new(0.84f, 0.62f, 0.28f);
    static readonly Vector3[] Leaves = { new(0.56f, 0.64f, 0.26f), new(0.78f, 0.66f, 0.26f), new(0.62f, 0.5f, 0.28f) };

    readonly DeepFolkKept folk;
    readonly DeepKept place;

    public readonly List<DeepExtra> all = new();

    public DeepHeld(DeepFolkKept folk, DeepKept place) => (this.folk, this.place) = (folk, place);

    public void Put(string shape, Vector3 at, float size, Vector3 up, float turn, Vector3 colour)
    {
        var one = new DeepOne { at = new Vector4(at.x, at.y, at.z, size), lean = new Vector4(up.x, up.y, up.z, turn), colour = new Vector4(colour.x, colour.y, colour.z, 1f), light = place.AirAt(at) };
        all.Add(new DeepExtra { shape = shape, one = one, stood = DeepPicked.Stood(one, false) });
    }

    public Vector3 On(DeepPerson p, int bone, Vector3 joint)
    {
        var b = folk.builds[p.build];
        return p.now.at + DeepFolk.Turned(p.now) * folk.Joint(b, (int)DeepFolkTold.Of(b, p).now.x, bone, joint);
    }

    public void Of(List<DeepPerson> about)
    {
        all.Clear();
        foreach (var b in folk.cast.bows)
        {
            var p = folk.cast.souls[b.whose];
            if (p.asleep && p.far < BowsTo) Put("bow", b.one.at, b.one.at.w, b.one.lean, b.one.lean.w, b.one.colour);
        }
        foreach (var p in about) if (p.far < HeldTo) Of(p);
    }

    void Of(DeepPerson p)
    {
        var b = folk.builds[p.build];
        string act = b.clips[p.act].act;
        if (p.asleep && act == DeepFolk.Asleep) Wrapped(p, b);
        else if (p.pose == DeepPose.QuarrelsGrower) Put("brain0", On(p, 17, b.left + new Vector3(0f, 0.05f, 0.04f)), 0.3f, new Vector3(0.4f, 1f, 0.2f), 1f, new Vector3(0.8f, 0.72f, 0.56f));
        else if (act is not (DeepFolk.Load or DeepFolk.Bell or "shaking out a cloth")) return;
        else Handed(p, act, On(p, 17, b.left), On(p, 20, b.right));
    }

    void Handed(DeepPerson p, string act, Vector3 a, Vector3 b)
    {
        var mid = (a + b) * 0.5f;
        float turn = Mathf.Atan2(a.z - b.z, b.x - a.x);
        if (act == "shaking out a cloth") Put("cloth", mid + Vector3.up * 0.03f, Mathf.Max(0.62f, Vector3.Distance(a, b) * 2.6f), Vector3.up, -p.now.yaw, p.number % 2 == 1 ? Pale : Rose);
        else if (p.thing == "" || !p.brings && p.hasErrand)
        {
            if (act == DeepFolk.Bell) Put("jar", mid + Vector3.down * 0.08f, 0.13f, Vector3.up, turn, Pale);
        }
        else if (p.thing == "basket")
        {
            Put("basket", mid, 0.24f, Vector3.up, turn, Reed);
            for (int i = 0; i < 4; i++) Put("shell", mid + new Vector3(0.09f * Mathf.Cos(i * 1.6f), 0.17f, 0.09f * Mathf.Sin(i * 1.6f)), 0.07f, Vector3.up, i * 2f, i % 2 == 1 ? Pale : Rose);
        }
        else Put(p.thing, mid + Vector3.up * 0.1f, p.thing switch { "jar" => 0.15f, "float" => 0.17f, "bladder" => 0.2f, "sponge0" => 0.4f, _ => 1f }, Vector3.up, turn, p.thing == "lamp" ? new Vector3(1f, 0.5f, 0.2f) : p.thing == "jar" ? Amber : Rose);
    }

    void Wrapped(DeepPerson p, DeepFolkKept.Build b)
    {
        Vector3 at = On(p, 1, new Vector3(b.hips.x, -0.02f, b.hips.z)), axis = On(p, 1, new Vector3(b.hips.x, 1f, b.hips.z)) - at, front = On(p, 1, b.hips + Vector3.forward) - On(p, 1, b.hips);
        var side = new Vector3(axis.z, 0f, -axis.x) / Mathf.Max(Mathf.Sqrt(axis.x * axis.x + axis.z * axis.z), 1e-4f);
        Put("wrap", at, b.height * 0.73f, axis, Mathf.Atan2(-Vector3.Dot(front, side), Vector3.Dot(front, Vector3.Cross(side, axis))), Leaves[p.number % 3]);
    }

    public void Fish(int seed, string shape, Vector3 at, float size, float pitch, float yaw, Vector3 colour, float beat, Vector3 eye)
    {
        if (Vector3.Distance(at, eye) > FishTo) return;
        var one = new DeepOne { at = new Vector4(at.x, at.y, at.z, size), lean = new Vector4(0f, 1f, 0f, beat * 40f + seed), colour = new Vector4(colour.x, colour.y, colour.z, 1f), light = place.AirAt(at) };
        all.Add(new DeepExtra { shape = shape, one = one, stood = Matrix4x4.TRS(at, Quaternion.AngleAxis(yaw * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(pitch * Mathf.Rad2Deg, Vector3.right), Vector3.one * size) });
    }
}
