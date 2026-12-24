using UnityEngine;

// The crowns of home's trees as a few large sprays with a drawn edge (#1709, -cut-leaves), in place of a lump under a card a leaf: at the end of each bough a fan of twigs that grow on the way the bough was going, some up, some hanging, with sky between one bough's and the next's; lit by the head they are part of and by the whole crown, dark within and bright at the rim. Far off a tree keeps its lumps.
public static partial class IslandPlantShapes
{
    static readonly Color CrownTint = new(0.86f, 0.92f, 0.86f);

    static bool CutHere(in Leafage l, Level level) => CutLeaves.On && l.spray != null && level != Level.Far;

    static void Head(PlantBrush b, Vector3 at, float r, in Leafage l, Level level)
    {
        var spray = l.spray.Value;
        Vector3 fork = l.fork, grows = at - fork, flat = V(1f, l.flat, 1f);
        grows.y *= 0.5f;
        float reach = Mathf.Max(0.1f, l.reach);
        bool out_ = new Vector2(grows.x, grows.z).magnitude > 0.35f * r;
        grows = out_ ? grows.normalized : Vector3.up;
        (Vector3, float) Lit(Vector3 p)
        {
            var own = p - at;
            own = V(own.x / r, own.y / (r * flat.y), own.z / r);
            var whole = V(p.x - fork.x, 0f, p.z - fork.z) / reach;
            float high = Mathf.Clamp01(0.5f + 0.5f * own.y), rim = Mathf.Clamp01(whole.magnitude);
            return ((whole * 0.7f + own * 0.55f + Vector3.up * 0.5f).normalized, Mathf.Clamp01(0.72f * high * high + 0.3f * Mathf.Clamp01(own.magnitude - 0.35f) + 0.12f * rim - 0.06f));
        }
        int count = level == Level.Whole ? l.sprays : Mathf.Max(3, l.sprays * 4 / 10);
        float turned = b.U() * 6.28f, longer = level == Level.Whole ? 1f : 1.16f;
        for (int k = 0; k < count; k++)
        {
            float a = turned + k * 2.39996f, up = Mathf.Lerp(-0.45f, 1.1f, (k + 0.5f) / count) + b.U(-0.15f, 0.15f), length = r * b.U(1.05f, 1.5f) * longer;
            var way = Vector3.Scale(PlantBrush.Way(a, up), flat) + grows * (out_ ? 0.5f : 0.1f);
            var foot = at - grows * (0.35f * r) + Vector3.Scale(PlantBrush.Way(a, up), flat) * (r * b.U(0f, 0.22f));
            var face = Vector3.up + V(way.x, 0f, way.z) * 0.35f + V(b.U(-0.6f, 0.6f), 0f, b.U(-0.6f, 0.6f));
            if (up > 0.75f) face = PlantBrush.Way(a + 1.57f + b.U(-0.7f, 0.7f), 0.3f);
            b.cut.Spray(spray, foot, way, face, length, length * b.U(0.92f, 1.12f), b.U(-0.03f, 0.12f), b.U(0.45f, 1f), Lit, b.U() < 0.5f);
            b.Lay(spray, Toned(b, l.tint ?? CrownTint), 0.3f);
        }
    }

    const int FarSprays = 5;

    static void FarCrown(PlantBrush b, Vector3 foot, Vector3 size, in Leafage l)
    {
        (Vector3, float) Lit(Vector3 p)
        {
            var own = V((p.x - foot.x) / size.x, (p.y - foot.y) / size.y, (p.z - foot.z) / size.z);
            return ((own * 0.8f + Vector3.up * 0.35f).normalized, Mathf.Clamp01(0.25f + 0.45f * Mathf.Clamp01(own.y) + 0.35f * Mathf.Min(1f, own.magnitude)));
        }
        for (int k = 0; k < FarSprays; k++)
        {
            float a = k * 2.0944f + 0.4f, up = k < 3 ? 0.55f : 1.3f;
            var way = k < 3 ? V(Mathf.Sin(a) * size.x, size.y * 0.75f, Mathf.Cos(a) * size.x) : V(0.1f, size.y, 0.1f);
            var face = k < 3 ? Vector3.up + V(Mathf.Sin(a + 1.2f), 0f, Mathf.Cos(a + 1.2f)) * 0.6f : V(Mathf.Sin(a), 0f, Mathf.Cos(a));
            float length = k < 3 ? way.magnitude * 1.05f : size.y * 1.05f;
            b.cut.Spray(l.spray.Value, foot - way.normalized * (0.12f * length), way, face, length, k < 3 ? length * 1.35f : size.x * 1.95f, 0f, 0.4f, Lit, k % 2 == 0);
            b.Lay(l.spray.Value, l.tint ?? CrownTint, 0.2f);
        }
    }

    static void RoofCrown(PlantBrush b, Vector3 foot, Vector3 size, in Leafage l, int sprays)
    {
        (Vector3, float) Lit(Vector3 p)
        {
            var own = V((p.x - foot.x) / size.x, (p.y - foot.y) / size.y, (p.z - foot.z) / size.z);
            return ((own * 0.6f + Vector3.up * 0.6f).normalized, Mathf.Clamp01(0.2f + 0.5f * Mathf.Clamp01(own.y) + 0.35f * Mathf.Min(1f, own.magnitude)));
        }
        float share = sprays > 3 ? 0.72f : 1f;
        for (int k = 0; k < sprays; k++)
        {
            float a = k * (sprays > 3 ? 2.39996f : 2.0944f) + 0.4f, up = sprays > 3 ? Mathf.Lerp(0.35f, 1.05f, (k + 0.5f) / sprays) : 0.8f;
            Vector3 out_ = V(Mathf.Sin(a), 0f, Mathf.Cos(a)), way = V(out_.x * size.x, size.y * up, out_.z * size.x), face = Vector3.up * 0.9f + V(out_.z, 0f, -out_.x) * (k % 2 == 0 ? 0.35f : -0.35f) - out_ * 0.3f;
            float length = way.magnitude * (sprays > 3 ? 0.95f : 1.2f);
            b.cut.Spray(l.spray.Value, foot + V(0f, size.y * (up - 0.55f), 0f) - way.normalized * (0.2f * length), way, face, length, size.x * 1.75f * share, 0.12f, 0.4f, Lit, k % 2 == 0);
            b.Lay(l.spray.Value, l.tint ?? CrownTint, 0.2f);
        }
    }

    static ForestShapes.Shape CutWoodFern(int shape, Level level)
    {
        var b = new PlantBrush(35900 + shape * 43);
        int fronds = By(level, 11, 7, 4);
        for (int f = 0; f < fronds; f++)
        {
            float a = f * 2.39996f + shape, length = b.U(0.95f, 1.3f) * By(level, 100, 100, 104) * 0.01f;
            Frond(b, V(0f, -0.02f, 0f), PlantBrush.Way(a, Mathf.Lerp(1.45f, 0.75f, (f + 0.5f) / fronds)), length, 0.44f, b.U(0.2f, 0.5f), By(level, 4, 2, 1), f % 3 == 2, Mathf.Lerp(0.95f, 0.5f, (float)f / fronds));
        }
        return b.Done(0.25f);
    }

    static void Frond(PlantBrush b, Vector3 root, Vector3 way, float length, float wide, float bend, int parts, bool second, float open)
    {
        float from = second ? 0.51f : 0.01f, to = from + 0.48f;
        if (b.U() < 0.5f) (from, to) = (to, from);
        b.cut.Strip(LeafSpray.FernFronds, from, to, root, way, length, length * wide, bend, parts, 0.1f, open, 0.6f);
        float shade = b.U(0.85f, 1.12f);
        b.Lay(LeafSpray.FernFronds, new Color(shade, shade, shade), 0.4f);
    }

    static void CutTreeFern(PlantBrush b, Vector3 crown, Level level)
    {
        int fronds = By(level, 13, 9, 7);
        for (int f = 0; f < fronds; f++)
            Frond(b, crown, PlantBrush.Way(f * 2.39996f, Mathf.Lerp(0.95f, 0.2f, (f + 0.5f) / fronds)), b.U(1.9f, 2.5f), 0.44f, b.U(0.55f, 0.75f), By(level, 6, 3, 2), f % 4 != 3, Mathf.Lerp(1f, 0.6f, (float)f / fronds));
    }

    static void CutBanana(PlantBrush b, Vector3 top, Vector3 way, float length, int parts)
    {
        bool torn = b.U() < 0.6f;
        float from = torn ? 0.335f : 0.015f, to = from + 0.29f, shade = b.U(0.85f, 1.12f);
        if (b.U() < 0.5f) (from, to) = (to, from);
        b.cut.Strip(LeafSpray.Blades, from, to, top, way, length, length * 0.33f, b.U(0.4f, 0.7f), parts, 0.2f, b.U(0.7f, 1f), 0.8f);
        b.Lay(LeafSpray.Blades, new Color(shade, shade, shade), 0.5f);
    }
}
