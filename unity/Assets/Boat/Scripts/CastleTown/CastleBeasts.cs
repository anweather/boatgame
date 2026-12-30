using System.Collections.Generic;
using UnityEngine;

// The beasts of the castle town (#1824): horses, sheep, cattle, pigs, dogs, hens and geese, each a few soft bodies along a spine, standing or with the head down. A sheep, a dog and a hen are also told by themselves (CastleBeast), with which faces are theirs, for the game has such beasts of its own that live.
public enum CastleBeastKind : byte { Sheep, Dog, Hen }

public struct CastleBeast
{
    public CastleBeastKind kind;
    public Vector3 at;
    public float turn;
    public int seed, first, last;
    public bool lies;
    public Vector3[] spots;
}

public sealed class CastleBeasts
{
    static readonly Color32[] Horses = { new(112, 72, 46, 255), new(70, 48, 36, 255), new(150, 104, 62, 255), new(166, 158, 148, 255), new(54, 46, 44, 255) };
    static readonly Color32[] Dogs = { new(140, 108, 74, 255), new(86, 72, 60, 255), new(190, 176, 152, 255), new(62, 54, 50, 255) };
    static readonly Color32[] Hens = { new(150, 84, 48, 255), new(212, 200, 178, 255), new(84, 66, 54, 255), new(176, 116, 60, 255) };

    readonly CastlePlan plan;
    readonly CastleMason m;

    public CastleBeasts(CastlePlan plan, CastleMason mason)
    {
        this.plan = plan;
        m = mason;
    }

    void Told(CastleBeastKind kind, float turn, int seed, int first, bool lies = false) => plan.beasts.Add(new CastleBeast { kind = kind, at = m.At(0f, 0f, 0f), turn = turn, seed = seed, lies = lies, first = first, last = m.faces.Count });

    static Color32 Darker(Color32 c, float by) => new((byte)(c.r * by), (byte)(c.g * by), (byte)(c.b * by), 255);

    void Stand(Vector2 p, float turn, float? high) => m.Stand(p, high ?? plan.ground.High(p), new Vector2(Mathf.Sin(turn * Mathf.Deg2Rad), Mathf.Cos(turn * Mathf.Deg2Rad)));

    void Body(CastleStuff stuff, Color32 tint, CastleSeen seen, int sides, params (float x, float y, float z, float wide, float high)[] at)
    {
        m.Use(stuff, tint, seen);
        var spine = new List<Vector3>();
        var thick = new List<Vector2>();
        foreach (var (x, y, z, wide, high) in at)
        {
            spine.Add(new Vector3(x, y, z));
            thick.Add(new Vector2(wide, high));
        }
        m.Loft(spine, thick, sides);
    }

    public void Horse(Vector2? p, float turn, int seed, bool feeds = false, bool saddled = false, float? high = null)
    {
        if (p is { } at) Stand(at, turn, high);
        bool was = m.solid;
        var coat = Horses[seed % Horses.Length];
        var dark = Darker(coat, 0.42f);
        Body(CastleStuff.Hide, coat, CastleSeen.Wide, 8, (0f, 1.16f, -0.86f, 0.14f, 0.2f), (0f, 1.2f, -0.72f, 0.3f, 0.34f), (0f, 1.14f, -0.3f, 0.32f, 0.35f), (0f, 1.1f, 0.2f, 0.31f, 0.37f), (0f, 1.16f, 0.58f, 0.25f, 0.36f), (0f, 1.24f, 0.78f, 0.15f, 0.24f));
        m.solid = false;
        Vector3 poll = feeds ? new Vector3(0f, 0.95f, 1.42f) : new Vector3(0.03f, 1.86f, 1.2f), nose = feeds ? new Vector3(0f, 0.42f, 1.62f) : new Vector3(0.05f, 1.56f, 1.66f), mid = Vector3.Lerp(new Vector3(0f, 1.3f, 0.66f), poll, 0.5f) + Vector3.up * 0.04f;
        Body(CastleStuff.Hide, coat, CastleSeen.Close, 7, (0f, 1.24f, 0.55f, 0.18f, 0.28f), (mid.x, mid.y, mid.z, 0.12f, 0.2f), (poll.x, poll.y, poll.z, 0.09f, 0.13f));
        Vector3 cheek = Vector3.Lerp(poll, nose, 0.35f), bridge = Vector3.Lerp(poll, nose, 0.72f);
        Body(CastleStuff.Hide, coat, CastleSeen.Close, 6, (poll.x, poll.y, poll.z - 0.04f, 0.075f, 0.1f), (cheek.x, cheek.y, cheek.z, 0.095f, 0.15f), (bridge.x, bridge.y, bridge.z, 0.062f, 0.09f), (nose.x, nose.y, nose.z, 0.066f, 0.075f));
        for (int s = -1; s <= 1; s += 2)
        {
            Body(CastleStuff.Hide, coat, CastleSeen.Close, 5, (s * 0.06f, poll.y + 0.06f, poll.z - 0.02f, 0.035f, 0.03f), (s * 0.075f, poll.y + 0.2f, poll.z + 0.01f, 0.012f, 0.01f));
            float step = 0.08f * Seeded.Unit(seed, s + 2);
            Leg(coat, dark, s * 0.17f, 1.02f, 0.52f, step);
            Leg(coat, dark, s * 0.18f, 1.08f, -0.66f, -step - 0.03f, true);
        }
        for (int k = 0; k < 6; k++)
        {
            Vector3 a = Vector3.Lerp(new Vector3(0f, 1.52f, 0.52f), poll + Vector3.up * 0.09f, k / 5f);
            Body(CastleStuff.Hide, dark, CastleSeen.Close, 4, (a.x, a.y + 0.05f, a.z - 0.02f, 0.03f, 0.07f), (a.x + 0.09f, a.y - 0.2f, a.z - 0.08f, 0.02f, 0.05f));
        }
        Body(CastleStuff.Hide, dark, CastleSeen.Close, 6, (0f, 1.36f, -0.86f, 0.05f, 0.05f), (0.02f, 1.1f, -1.02f, 0.08f, 0.07f), (0.03f, 0.5f, -0.98f, 0.05f, 0.05f));
        if (saddled)
        {
            m.Use(CastleStuff.Cloth, new Color32(132, 44, 40, 255), CastleSeen.Close);
            for (int s = -1; s <= 1; s += 2) m.Quad(new Vector3(0f, 1.5f, -0.34f), new Vector3(s * 0.35f, 1.2f, -0.36f), new Vector3(s * 0.35f, 1.2f, 0.26f), new Vector3(0f, 1.5f, 0.24f));
            Body(CastleStuff.Hide, new Color32(74, 46, 30, 255), CastleSeen.Close, 6, (0f, 1.54f, -0.26f, 0.2f, 0.09f), (0f, 1.5f, -0.02f, 0.17f, 0.05f), (0f, 1.55f, 0.18f, 0.13f, 0.09f));
        }
        m.solid = was;
    }

    void Leg(Color32 coat, Color32 dark, float x, float top, float z, float step, bool hind = false)
    {
        float knee = hind ? -0.09f : 0.02f;
        Body(CastleStuff.Hide, coat, CastleSeen.Close, 6, (x, top, z, 0.12f, 0.17f), (x, 0.72f, z + step * 0.4f, 0.085f, 0.1f), (x, 0.5f, z + step * 0.6f + knee, 0.055f, 0.06f));
        Body(CastleStuff.Hide, dark, CastleSeen.Close, 5, (x, 0.5f, z + step * 0.6f + knee, 0.052f, 0.055f), (x, 0.16f, z + step, 0.04f, 0.045f), (x, 0.09f, z + step + 0.02f, 0.06f, 0.065f), (x, 0f, z + step + 0.03f, 0.075f, 0.085f));
    }

    void Legs(Color32 tint, float wide, float top, float fore, float hind, float thick)
    {
        foreach (float z in new[] { fore, hind })
            for (int s = -1; s <= 1; s += 2) Body(CastleStuff.Hide, tint, CastleSeen.Close, 5, (s * wide, top, z, thick * 1.6f, thick * 1.8f), (s * wide, top * 0.45f, z - 0.02f, thick, thick), (s * wide, 0f, z, thick * 1.1f, thick * 1.2f));
    }

    public void Sheep(Vector2 p, float turn, bool feeds, int seed)
    {
        Stand(p, turn, null);
        int first = m.faces.Count;
        bool was = m.solid;
        m.solid = false;
        var wool = seed % 7 == 3 ? new Color32(96, 82, 70, 255) : new Color32(222, 212, 188, 255);
        var face = seed % 3 == 0 ? new Color32(66, 58, 52, 255) : new Color32(196, 182, 156, 255);
        Body(CastleStuff.Fleece, wool, CastleSeen.Wide, 7, (0f, 0.6f, -0.52f, 0.14f, 0.16f), (0f, 0.64f, -0.38f, 0.25f, 0.27f), (0f, 0.62f, 0f, 0.28f, 0.3f), (0f, 0.65f, 0.32f, 0.23f, 0.27f), (0f, 0.7f, 0.46f, 0.13f, 0.16f));
        float y = feeds ? 0.24f : 0.92f, z = feeds ? 0.78f : 0.66f;
        Body(CastleStuff.Fleece, wool, CastleSeen.Close, 6, (0f, 0.72f, 0.36f, 0.14f, 0.17f), (0f, Mathf.Lerp(0.72f, y, 0.7f), Mathf.Lerp(0.4f, z, 0.7f), 0.09f, 0.11f));
        Body(CastleStuff.Hide, face, CastleSeen.Close, 6, (0f, y + 0.06f, z - 0.08f, 0.075f, 0.09f), (0f, y, z + 0.05f, 0.065f, 0.075f), (0f, y - 0.07f, z + 0.17f, 0.04f, 0.045f));
        for (int s = -1; s <= 1; s += 2) Body(CastleStuff.Hide, face, CastleSeen.Near, 4, (s * 0.06f, y + 0.08f, z - 0.05f, 0.03f, 0.02f), (s * 0.17f, y + 0.05f, z - 0.07f, 0.012f, 0.008f));
        Legs(face, 0.13f, 0.42f, 0.27f, -0.32f, 0.03f);
        m.solid = was;
        Told(CastleBeastKind.Sheep, turn, seed, first);
    }

    public void Cow(Vector2 p, float turn, int seed)
    {
        Stand(p, turn, null);
        var coat = seed % 2 == 0 ? new Color32(136, 84, 52, 255) : new Color32(196, 178, 150, 255);
        Body(CastleStuff.Hide, coat, CastleSeen.Wide, 8, (0f, 1.1f, -0.95f, 0.2f, 0.22f), (0f, 1.06f, -0.75f, 0.3f, 0.36f), (0f, 0.98f, -0.1f, 0.36f, 0.42f), (0f, 1.02f, 0.5f, 0.27f, 0.4f), (0f, 1.12f, 0.75f, 0.15f, 0.24f));
        bool was = m.solid;
        m.solid = false;
        Body(CastleStuff.Hide, coat, CastleSeen.Close, 7, (0f, 1.14f, 0.6f, 0.16f, 0.24f), (0f, 1.22f, 1f, 0.12f, 0.17f), (0f, 1.2f, 1.18f, 0.12f, 0.15f), (0f, 1.02f, 1.42f, 0.085f, 0.1f));
        Legs(Darker(coat, 0.8f), 0.2f, 0.72f, 0.48f, -0.7f, 0.05f);
        for (int s = -1; s <= 1; s += 2) Body(CastleStuff.Hide, new Color32(214, 204, 184, 255), CastleSeen.Close, 5, (s * 0.09f, 1.32f, 1.1f, 0.03f, 0.03f), (s * 0.27f, 1.4f, 1.14f, 0.022f, 0.022f), (s * 0.32f, 1.56f, 1.17f, 0.006f, 0.006f));
        m.solid = was;
    }

    public void Pig(Vector2 p, float turn, int seed)
    {
        Stand(p, turn, null);
        bool was = m.solid;
        m.solid = false;
        var coat = seed % 2 == 0 ? new Color32(206, 150, 130, 255) : new Color32(98, 80, 70, 255);
        Body(CastleStuff.Hide, coat, CastleSeen.Close, 7, (0f, 0.46f, -0.5f, 0.12f, 0.14f), (0f, 0.46f, -0.32f, 0.21f, 0.24f), (0f, 0.43f, 0.05f, 0.22f, 0.25f), (0f, 0.45f, 0.36f, 0.16f, 0.2f), (0f, 0.38f, 0.56f, 0.09f, 0.11f), (0f, 0.32f, 0.7f, 0.055f, 0.055f));
        Legs(coat, 0.12f, 0.28f, 0.27f, -0.3f, 0.035f);
        m.solid = was;
    }

    public void Dog(Vector2 p, float turn, int seed, bool lies, float? high = null)
    {
        Stand(p, turn, high);
        int first = m.faces.Count;
        bool was = m.solid;
        m.solid = false;
        var coat = Dogs[seed % Dogs.Length];
        float up = lies ? 0.15f : 0.46f;
        Body(CastleStuff.Hide, coat, CastleSeen.Close, 7, (0f, up, -0.34f, 0.07f, 0.08f), (0f, up, -0.24f, 0.1f, 0.12f), (0f, up - 0.01f, 0.08f, 0.1f, 0.13f), (0f, up + 0.03f, 0.24f, 0.085f, 0.12f), (0f, up + 0.13f, 0.36f, 0.055f, 0.07f));
        float y = up + (lies ? 0.08f : 0.24f);
        Body(CastleStuff.Hide, coat, CastleSeen.Close, 6, (0f, y, 0.34f, 0.06f, 0.07f), (0f, y + 0.01f, 0.45f, 0.065f, 0.065f), (0f, y - 0.04f, 0.6f, 0.03f, 0.032f));
        for (int s = -1; s <= 1; s += 2) Body(CastleStuff.Hide, Darker(coat, 0.7f), CastleSeen.Near, 4, (s * 0.05f, y + 0.05f, 0.4f, 0.025f, 0.02f), (s * 0.08f, y - 0.06f, 0.42f, 0.02f, 0.012f));
        Body(CastleStuff.Hide, coat, CastleSeen.Close, 4, (0f, up + 0.04f, -0.36f, 0.022f, 0.022f), (0.05f, up + (lies ? -0.08f : 0.2f), -0.6f, 0.01f, 0.01f));
        if (!lies) Legs(coat, 0.065f, 0.4f, 0.2f, -0.26f, 0.02f);
        else for (int s = -1; s <= 1; s += 2) Body(CastleStuff.Hide, coat, CastleSeen.Close, 4, (s * 0.07f, 0.06f, 0.14f, 0.03f, 0.03f), (s * 0.07f, 0.035f, 0.46f, 0.022f, 0.022f));
        m.solid = was;
        Told(CastleBeastKind.Dog, turn, seed, first, lies);
    }

    static readonly Color32[] Cats = { new(74, 68, 62, 255), new(178, 118, 66, 255), new(206, 198, 184, 255), new(46, 44, 46, 255) };

    public void Cat(Vector2 p, float turn, int seed, bool lies, float high)
    {
        Stand(p, turn, high);
        bool was = m.solid;
        m.solid = false;
        var coat = Cats[seed % Cats.Length];
        Vector3 head = lies ? new Vector3(0f, 0.15f, 0.2f) : new Vector3(0f, 0.32f, 0.1f);
        if (lies) Body(CastleStuff.Hide, coat, CastleSeen.Close, 7, (0f, 0.06f, -0.2f, 0.04f, 0.045f), (0f, 0.08f, -0.12f, 0.085f, 0.08f), (0f, 0.08f, 0.04f, 0.08f, 0.075f), (0f, 0.1f, 0.16f, 0.045f, 0.05f));
        else Body(CastleStuff.Hide, coat, CastleSeen.Close, 7, (0f, 0.02f, -0.1f, 0.07f, 0.06f), (0f, 0.09f, -0.06f, 0.085f, 0.085f), (0f, 0.2f, 0.02f, 0.06f, 0.06f), (0f, 0.28f, 0.07f, 0.04f, 0.04f));
        Body(CastleStuff.Hide, coat, CastleSeen.Close, 6, (0f, head.y, head.z - 0.05f, 0.035f, 0.035f), (0f, head.y + 0.01f, head.z, 0.055f, 0.05f), (0f, head.y - 0.01f, head.z + 0.05f, 0.03f, 0.025f));
        for (int s = -1; s <= 1; s += 2)
        {
            Body(CastleStuff.Hide, Darker(coat, 0.8f), CastleSeen.Near, 4, (s * 0.032f, head.y + 0.035f, head.z - 0.005f, 0.02f, 0.012f), (s * 0.038f, head.y + 0.085f, head.z - 0.01f, 0.002f, 0.002f));
            Body(CastleStuff.Hide, coat, CastleSeen.Near, 4, (s * 0.035f, lies ? 0.03f : 0.2f, lies ? 0.12f : 0.07f, 0.022f, 0.022f), (s * 0.03f, 0.018f, lies ? 0.27f : 0.12f, 0.018f, 0.016f));
        }
        Body(CastleStuff.Hide, Darker(coat, 0.85f), CastleSeen.Close, 5, (0f, 0.05f, -0.16f, 0.022f, 0.022f), (0.13f, 0.0f, -0.24f, 0.02f, 0.02f), (0.17f, -0.14f, -0.2f, 0.014f, 0.014f));
        m.solid = was;
    }

    public void Hen(Vector2 p, float turn, int seed, bool pecks, float? high = null, float size = 1f)
    {
        Stand(p, turn, high);
        int first = m.faces.Count;
        bool was = m.solid;
        m.solid = false;
        var coat = Hens[seed % Hens.Length];
        Body(CastleStuff.Fleece, coat, CastleSeen.Close, 6, (0f, 0.31f * size, -0.23f * size, 0.02f * size, 0.07f * size), (0f, 0.23f * size, -0.12f * size, 0.075f * size, 0.08f * size), (0f, 0.2f * size, 0.02f, 0.085f * size, 0.09f * size), (0f, 0.24f * size, 0.12f * size, 0.045f * size, 0.055f * size));
        Vector3 head = pecks ? new Vector3(0f, 0.06f, 0.24f) * size : new Vector3(0f, 0.37f, 0.17f) * size;
        Body(CastleStuff.Fleece, coat, CastleSeen.Close, 5, (0f, 0.24f * size, 0.1f * size, 0.045f * size, 0.05f * size), (head.x, head.y, head.z, 0.028f * size, 0.032f * size));
        Body(CastleStuff.Hide, new Color32(178, 44, 34, 255), CastleSeen.Near, 4, (0f, head.y + 0.035f * size, head.z - 0.01f, 0.006f, 0.02f), (0f, head.y + 0.03f * size, head.z + 0.035f * size, 0.005f, 0.012f));
        Body(CastleStuff.Hide, new Color32(206, 156, 70, 255), CastleSeen.Near, 4, (0f, head.y, head.z + 0.025f * size, 0.012f, 0.01f), (0f, head.y - 0.01f, head.z + 0.06f * size, 0.002f, 0.002f));
        for (int s = -1; s <= 1; s += 2) m.Beam(new Vector3(s * 0.035f, 0.15f, 0.01f) * size, new Vector3(s * 0.04f, 0f, 0.02f) * size, 0.012f, 0.012f);
        m.solid = was;
        Told(CastleBeastKind.Hen, turn, seed, first);
    }
}
