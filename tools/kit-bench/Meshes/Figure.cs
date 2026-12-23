// A person for the bench's raft pictures: a stand-in for the game's rigged figure, its limbs laid from the hips, the eyes' way, two hands and two feet by a two-bone reach, in the game's skin, dyed bands and straw hat (RobotBody.Dress). No game code.
using System.Collections.Generic;
using UnityEngine;

public sealed class Figure
{
    public Vector3 hips, handLeft, handRight, footLeft, footRight;
    public float yaw, lean, headYaw, headPitch;
    public int dye;
    public bool own, hat = true, lying;

    const float Thigh = 0.44f, Shin = 0.43f, Trunk = 0.5f, Upper = 0.29f, Fore = 0.27f;

    static readonly Color Skin = new(0.6f, 0.4f, 0.28f), Hair = new(0.09f, 0.07f, 0.06f), Straw = new(0.72f, 0.6f, 0.36f), Linen = new(0.74f, 0.69f, 0.58f);

    static Vector3 Joint(Vector3 from, ref Vector3 to, float a, float b, Vector3 toward)
    {
        var way = to - from;
        float d = Mathf.Clamp(way.magnitude, 0.12f, (a + b) * 0.995f);
        way = way.normalized;
        to = from + way * d;
        float along = (a * a - b * b + d * d) / (2f * d), off = Mathf.Sqrt(Mathf.Max(0f, a * a - along * along));
        var side = toward - way * Vector3.Dot(toward, way);
        return from + way * along + side.normalized * off;
    }

    static void Limb(RaftSkins s, string look, Vector3 a, Vector3 b, Vector3 c, float r0, float r1, float r2)
    {
        var line = new List<Vector3>();
        var round = new List<float>();
        for (int i = 0; i <= 5; i++) { line.Add(Vector3.Lerp(a, b, i / 6f)); round.Add(Mathf.Lerp(r0, r1, i / 6f) * (1f + 0.12f * Mathf.Sin(Mathf.PI * i / 6f))); }
        line.Add(Vector3.Lerp(Vector3.Lerp(a, b, 0.96f), Vector3.Lerp(b, c, 0.04f), 0.5f));
        round.Add(r1);
        for (int i = 1; i <= 6; i++) { line.Add(Vector3.Lerp(b, c, i / 6f)); round.Add(Mathf.Lerp(r1, r2, i / 6f) * (1f + 0.16f * Mathf.Sin(Mathf.PI * Mathf.Min(1f, i / 4f)))); }
        s.Along(look, line, i => round[i], 10);
    }

    public static readonly (string look, Color colour)[] Looks =
    {
        ("figure skin", Skin), ("figure hair", Hair), ("figure hat", Straw), ("figure linen", Linen), ("figure dye 0", KitPalette.Dye(0)), ("figure dye 1", KitPalette.Dye(1)), ("figure dye 2", KitPalette.Dye(2)), ("figure white", new Color(0.85f, 0.83f, 0.8f)),
    };

    static void Ball(RaftSkins s, string look, Vector3 at, Quaternion turn, Vector3 size, int sides = 14)
    {
        var made = new RaftSkins();
        const int rings = 8;
        var profile = new (float, float)[rings + 1];
        for (int i = 0; i <= rings; i++) { float a = Mathf.PI * i / rings; profile[i] = (-Mathf.Cos(a), Mathf.Sin(a)); }
        made.Round(look, Vector3.zero, Quaternion.identity, profile, sides, false);
        var p = made.Of(look);
        for (int i = 0; i < p.vertices.Count; i++)
        {
            p.vertices[i] = Vector3.Scale(p.vertices[i], size);
            p.normals[i] = new Vector3(p.normals[i].x / size.x, p.normals[i].y / size.y, p.normals[i].z / size.z).normalized;
        }
        s.Take(made.Turned(turn, at));
    }

    public Vector3 Eyes
    {
        get
        {
            var (neck, _) = Neck();
            var head = Quaternion.Euler(headPitch, yaw + headYaw, 0f);
            return neck + Vector3.up * 0.15f + head * new Vector3(0f, 0.02f, 0.09f);
        }
    }

    (Vector3 neck, Quaternion trunk) Neck()
    {
        var trunk = Quaternion.Euler(lean, yaw, 0f);
        return (hips + trunk * Vector3.up * (Trunk + 0.015f), trunk);
    }

    public RaftSkins Build()
    {
        var s = new RaftSkins();
        var (neck, trunk) = Neck();
        string cloth = $"figure dye {dye % 3}";
        Vector3 fore = trunk * Vector3.forward, up = trunk * Vector3.up, right = trunk * Vector3.right;
        var body = new RaftSkins();
        body.Round("figure linen", Vector3.zero, Quaternion.identity, new[] { (-0.1f, 0.1f), (-0.06f, 0.15f), (0.05f, 0.158f), (0.15f, 0.14f), (0.3f, 0.165f), (0.42f, 0.175f), (0.48f, 0.13f), (0.52f, 0.066f) }, 16);
        body.Round(cloth, Vector3.zero, Quaternion.identity, new[] { (0.0f, 0.166f), (0.04f, 0.168f), (0.09f, 0.158f) }, 16, false);
        body.Round(cloth, Vector3.zero, Quaternion.identity, new[] { (0.33f, 0.176f), (0.37f, 0.181f), (0.4f, 0.183f) }, 16, false);
        foreach (var p in body.skins.Values)
            for (int i = 0; i < p.vertices.Count; i++) p.vertices[i] = Vector3.Scale(p.vertices[i], new Vector3(1.1f, 1f, 0.72f));
        if (!own) s.Take(body.Turned(trunk, hips));
        foreach (int side in new[] { -1, 1 })
        {
            var hip = hips + right * (side * 0.095f) + up * -0.03f;
            var foot = (side < 0 ? footLeft : footRight) + Vector3.up * 0.07f;
            var knee = Joint(hip, ref foot, Thigh, Shin, fore + Vector3.up * 0.7f + right * (side * 0.35f));
            Limb(s, "figure skin", hip, knee, foot, 0.084f, 0.06f, 0.044f);
            s.Along("figure linen", new[] { hip, Vector3.Lerp(hip, knee, 0.35f), Vector3.Lerp(hip, knee, 0.72f) }, i => 0.102f - 0.011f * i, 10);
            var toe = foot + (Vector3.Scale(fore, new Vector3(1f, 0f, 1f)).normalized + right * (side * 0.25f)).normalized * 0.13f + Vector3.down * 0.045f;
            s.Along("figure skin", new[] { foot + Vector3.down * 0.045f - fore * 0.05f, foot + Vector3.down * 0.03f, toe }, i => i == 2 ? 0.026f : 0.036f, 8);
            var shoulder = hips + trunk * new Vector3(side * 0.172f, 0.425f, 0f);
            var hand = side < 0 ? handLeft : handRight;
            var elbow = Joint(shoulder, ref hand, Upper, Fore, Vector3.down * 0.8f + right * (side * 0.55f) - fore * 0.5f);
            Limb(s, "figure skin", shoulder, elbow, hand, 0.05f, 0.041f, 0.03f);
            if (!own) Ball(s, "figure linen", shoulder, trunk, new Vector3(0.066f, 0.066f, 0.064f), 12);
            if (!own) s.Along("figure linen", new[] { shoulder, Vector3.Lerp(shoulder, elbow, 0.42f) }, i => 0.062f - 0.002f * i, 12, false);
            if (!own) s.Along(cloth, new[] { Vector3.Lerp(shoulder, elbow, 0.36f), Vector3.Lerp(shoulder, elbow, 0.48f) }, _ => 0.064f, 10, false);
            var palm = hand + (hand - elbow).normalized * 0.05f;
            Ball(s, "figure skin", palm, Quaternion.LookRotation((hand - elbow).normalized), new Vector3(0.037f, 0.027f, 0.06f), 10);
            for (int f = 0; f < 4; f++)
            {
                var way = (hand - elbow).normalized;
                var across = Vector3.Cross(way, Vector3.up).normalized;
                var root = palm + way * 0.045f + across * (0.018f * (f - 1.5f));
                s.Along("figure skin", new[] { root, root + way * 0.025f + Vector3.down * 0.008f, root + way * 0.028f + Vector3.down * 0.035f }, _ => 0.0095f, 6);
            }
        }
        if (own) return s;
        var head = Quaternion.Euler(headPitch, yaw + headYaw, 0f);
        var middle = neck + Vector3.up * 0.15f;
        s.Along("figure skin", new[] { neck + Vector3.down * 0.05f, middle }, _ => 0.05f, 10, false);
        Ball(s, "figure skin", middle, head, new Vector3(0.078f, 0.115f, 0.095f));
        Ball(s, "figure hair", middle + head * new Vector3(0f, 0.03f, -0.022f), head, new Vector3(0.086f, 0.105f, 0.09f));
        s.Along("figure skin", new[] { middle + head * new Vector3(0f, 0.02f, 0.09f), middle + head * new Vector3(0f, -0.02f, 0.112f) }, _ => 0.012f, 6);
        foreach (int side in new[] { -1, 1 })
        {
            Ball(s, "figure white", middle + head * new Vector3(side * 0.031f, 0.012f, 0.082f), head, new Vector3(0.012f, 0.0065f, 0.008f), 8);
            Ball(s, "figure hair", middle + head * new Vector3(side * 0.031f, 0.012f, 0.089f), head, new Vector3(0.0062f, 0.0065f, 0.004f), 8);
            Ball(s, "figure skin", middle + head * new Vector3(side * 0.08f, -0.005f, 0f), head, new Vector3(0.012f, 0.026f, 0.017f), 8);
        }
        if (hat) s.Round("figure hat", middle + head * new Vector3(0f, 0.075f, -0.005f), head * Quaternion.Euler(-4f, 0f, 0f), new[] { (-0.012f, 0.2f), (0f, 0.202f), (0.045f, 0.14f), (0.095f, 0.06f), (0.115f, 0.008f) }, 18, false);
        if (hat) s.Round("figure hat", middle + head * new Vector3(0f, 0.069f, -0.005f), head * Quaternion.Euler(-4f, 0f, 0f), new[] { (0.108f, 0.006f), (0.09f, 0.055f), (0.04f, 0.136f), (-0.012f, 0.2f) }, 18, false);
        return s;
    }
}
