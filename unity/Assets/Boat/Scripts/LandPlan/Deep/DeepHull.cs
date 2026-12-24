// The ship that came down on her masts and is lived in upside down (brief 316): her hull as a solid shell of planks with the keel for a ridge, her frames inside, the doors sawn in her and the place where her side fell out; metres along her, up from her rail and across.
using UnityEngine;
using static DeepSums;

public sealed class DeepHull
{
    public readonly float half = 13.5f, high = 6.6f, beam = 3.9f;

    float Across(float along, float up)
    {
        float s = along / half, low = Mathf.Clamp01((high - 0.25f - up) / high), fine = s > 0f ? 1f - s * s * s : 1f - 0.55f * s * s * s * s;
        float belly = Mathf.Sqrt(Mathf.Clamp01(low * (2f - low)));
        return beam * Mathf.Max(0f, fine) * belly * (1f - 0.12f * Eased(0.55f, 1f, low)) - 0.02f;
    }

    static readonly (Vector3 c, float r)[] Doors = { (new Vector3(-7.5f, 3.1f, 3.4f), 0.72f), (new Vector3(4.6f, 2.6f, 3.4f), 0.68f), (new Vector3(-2.5f, 6.4f, 0.6f), 0.7f), (new Vector3(8f, 3.4f, -3f), 0.7f) };

    public float Off(Vector3 p)
    {
        float body = Mathf.Max((Mathf.Abs(p.z) - Across(p.x, p.y)) * 0.86f, Mathf.Max(Mathf.Abs(p.x) - half, p.y - high));
        float shell = Mathf.Abs(body + 0.12f) - 0.12f, rib = Mathf.Abs(Mathf.Repeat(p.x + 0.75f, 1.5f) - 0.75f) - 0.13f;
        float frames = Mathf.Max(Mathf.Max(rib, body + 0.05f), -(body + 0.44f));
        float d = Mathf.Min(shell, frames);
        float keel = Mathf.Max(Mathf.Abs(p.z) - 0.2f, Mathf.Max(Mathf.Abs(p.y - high - 0.05f) - 0.35f, Mathf.Abs(p.x + 0.4f) - half + 0.6f));
        d = Mathf.Min(d, keel);
        float wall = Mathf.Max(Mathf.Min(Mathf.Abs(p.x + 4.4f), Mathf.Abs(p.x - 5.8f)) - 0.09f, body + 0.05f);
        wall = Mathf.Max(wall, 1.25f - new Vector2(p.y - 2.6f, p.z).magnitude);
        d = Mathf.Min(d, wall);
        d = Mathf.Max(d, 0.1f - p.y);
        float fallen = Egg(p, new Vector3(0.6f, 1.2f, 3.6f), new Vector3(2.8f, 2.3f, 2f)) + 0.35f * Mottle(p, 0.8f, 31801);
        d = Without(d, fallen, 0.1f);
        d = Without(d, Egg(p, new Vector3(11.6f, 1.6f, -1.6f), new Vector3(2f, 1.7f, 2.2f)) + 0.3f * Mottle(p, 0.7f, 31802), 0.1f);
        foreach (var (c, r) in Doors)
        {
            var way = c.y > 6f ? Vector3.up : new Vector3(0f, 0.35f, c.z > 0f ? 0.94f : -0.94f);
            d = Without(d, Rod(p, c - way * 1.1f, c + way * 1.1f, r, r), 0.06f);
        }
        float moss = Mathf.Max(body, 0f);
        float grown = Mottle(p, 1.6f, 31803);
        if (grown > 0.12f && body > -0.3f) d = Join(d, Mathf.Abs(body - 0.05f) - 0.35f * (grown - 0.12f) + 0.08f * Mottle(p, 0.35f, 31804) + (p.y < 0.4f ? 1f : 0f) + DoorNear(p), 0.12f);
        return Mathf.Max(d, moss - 0.6f);
    }

    static float DoorNear(Vector3 p)
    {
        float near = 0f;
        foreach (var (c, r) in Doors) near = Mathf.Max(near, 1f - ((p - c).magnitude - r) * 1.4f);
        return Mathf.Max(near, 0f);
    }

    public DeepStuff Stuff(Vector3 p, out Color c)
    {
        float body = (Mathf.Abs(p.z) - Across(p.x, p.y)) * 0.86f, grown = Mottle(p, 1.6f, 31803);
        if (body > 0.02f && p.y > 0.4f && grown > 0.14f && p.y < high)
        {
            c = Color.Lerp(new Color(0.8f, 0.66f, 0.42f), new Color(0.72f, 0.46f, 0.48f), Eased(-0.15f, 0.2f, Mottle(p, 2.7f, 31805)));
            c = Color.Lerp(new Color(0.42f, 0.36f, 0.27f), c, Eased(0.14f, 0.34f, grown + 0.2f * Mottle(p, 0.45f, 31807)));
            return DeepStuff.Coral;
        }
        float plank = GorgeNoise.Hash(Mathf.FloorToInt(p.y / 0.27f), Mathf.FloorToInt(p.x / 3.1f + 0.5f * (Mathf.FloorToInt(p.y / 0.27f) & 1)), p.z > 0f ? 1 : 2, 31806);
        c = Color.Lerp(new Color(0.32f, 0.26f, 0.2f), new Color(0.54f, 0.46f, 0.35f), plank);
        return DeepStuff.Oak;
    }
}
