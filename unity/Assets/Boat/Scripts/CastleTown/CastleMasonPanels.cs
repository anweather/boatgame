using UnityEngine;

// A great wall as it is seen from far off (#1824): past the distance at which its stones are painted a wall is one colour a face, and a face can be eight metres by twelve. So where the walls ask for it (panels, the ground's height) such a face is laid a second time for the far distance alone, in panels of some four metres, each a little darker, paler or warmer than the next, with dark runs down from the battlements and moss and weed at the foot, greenest where it stands in water.
public sealed partial class CastleMason
{
    public const float PanelWide = 4.4f, PanelHigh = 3f, PanelLeast = 10f, WeedTo = 1.7f;

    public System.Func<Vector2, float> panels;
    public CastleSeen panelled = CastleSeen.Far;

    static readonly Color32 Weed = new(66, 66, 50, 255), Mossed = new(104, 108, 74, 255);

    bool Panelled((Vector3 at, Vector3 n) a, (Vector3 at, Vector3 n) b, (Vector3 at, Vector3 n) c, (Vector3 at, Vector3 n) d, Vector3 n, float area)
    {
        if (panels == null || area < PanelLeast || Mathf.Abs(n.y) > 0.5f || (seen & panelled) != panelled || stuff is not (CastleStuff.Rubble or CastleStuff.Ashlar)) return false;
        var (p, q, r, s) = Mathf.Abs(b.at.y - a.at.y) < Mathf.Abs(d.at.y - a.at.y) ? (a, b, c, d) : (b, c, d, a);
        if (p.at.y > s.at.y) (p, q, r, s) = (r, s, p, q);
        int wide = Mathf.Clamp(Mathf.RoundToInt((q.at - p.at).magnitude / PanelWide), 1, 12), high = Mathf.Clamp(Mathf.RoundToInt((s.at - p.at).magnitude / PanelHigh), 1, 12);
        if (wide * high < 2) return false;
        var (was, own, held) = (seen, tint, solid);
        seen = (CastleSeen)((int)was - (int)panelled);
        Put(a.at, b.at, c.at, d.at, n, a.n, b.n, c.n, d.n, false);
        (seen, solid) = (panelled, false);
        float foot = Mathf.Max(0f, panels(new Vector2(p.at.x + n.x * 1.5f, p.at.z + n.z * 1.5f))), top = Mathf.Max(r.at.y, s.at.y);
        (Vector3 at, Vector3 n) At(int i, int j)
        {
            float u = i / (float)wide, v = j / (float)high;
            return (Vector3.Lerp(Vector3.Lerp(p.at, q.at, u), Vector3.Lerp(s.at, r.at, u), v), Vector3.Lerp(Vector3.Lerp(p.n, q.n, u), Vector3.Lerp(s.n, r.n, u), v));
        }
        for (int k = 0; k < wide * high; k++)
        {
            int i = k % wide, j = k / wide;
            var (e, f, g, h) = (At(i, j), At(i + 1, j), At(i + 1, j + 1), At(i, j + 1));
            if (g.at.y < -0.4f) continue;
            tint = Weathered(own, (e.at + g.at) * 0.5f, foot, top);
            Put(e.at, f.at, g.at, h.at, n, e.n, f.n, g.n, h.n, false);
        }
        (seen, tint, solid) = (was, own, held);
        return true;
    }

    static Color32 Weathered(Color32 own, Vector3 p, float foot, float top)
    {
        var along = new Vector2(p.x + p.z * 0.31f, p.z - p.x * 0.27f);
        float broad = CastleNoise.Rolling(along + new Vector2(0f, p.y * 1.7f), 11f, 901), small = Seeded.Unit(Mathf.RoundToInt(p.x * 2f), Mathf.RoundToInt(p.y * 2f), Mathf.RoundToInt(p.z * 2f), 902), runs = CastleNoise.Rolling(along, 4.3f, 903);
        float light = 0.78f + 0.30f * broad + 0.13f * small, run = Mathf.Clamp01((runs - 0.52f) * 3.4f) * Mathf.Clamp01(1.1f - (top - p.y) / 9f), warm = 0.05f * (Seeded.Unit(Mathf.RoundToInt(p.x), Mathf.RoundToInt(p.z), Mathf.RoundToInt(p.y), 904) - 0.4f);
        light *= 1f - 0.36f * run;
        var made = new Color(own.r / 255f * light * (1f + warm), own.g / 255f * light, own.b / 255f * light * (1f - warm), 1f);
        float up = p.y - foot, moss = Mathf.Clamp01(1.25f - up / (2.2f + 3f * broad)) * 0.55f;
        made = Color.Lerp(made, Mossed, moss);
        if (foot < 0.6f) made = Color.Lerp(made, Weed, Mathf.Clamp01(1.15f + 0.75f * (small - 0.5f) + 0.8f * (broad - 0.5f) - p.y / WeedTo) * 0.8f);
        return made;
    }
}
