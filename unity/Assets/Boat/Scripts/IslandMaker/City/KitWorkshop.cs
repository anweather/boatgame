using UnityEngine;

// The workshop row's building (C37): open to the street under a deep awning so the work is seen from the way, its back and sides walled in its city's own wall, a bench at the street edge, a rack of stock along one wall and its trade's own thing by the bench; each city gives it its own looks, roof and trade (KitWorkshop.Of), so no two cities' workshops are alike and none is like a house of its own city.
public enum WorkshopRoof { Gable, Flat, Lean, Dome, Thatch }

public sealed class WorkshopOf
{
    public string wall, corner, plinth, roof, frame, bench, stock, trade;
    public WorkshopRoof kind;
    public float high = 3f, awning = 1.6f, plinthHigh, rise = 1.4f;
    public SolidShape tradeShape = SolidShape.Round;
    public Vector3 tradeSize = new(0.9f, 1f, 0.9f);
    public bool lashed;
}

public static class KitWorkshop
{
    public const float Inset = 0.3f, Thick = 0.4f, BenchHigh = 0.85f, BenchDeep = 0.7f;

    public static void Make(KitRecipe r, WorkshopOf k)
    {
        var v = r.variant;
        float w = r.frontage - Inset * 2f, z0 = Inset + k.awning, d = Mathf.Max(3f, r.depth - z0 - Inset), high = k.high + (v.tall == 1 ? 0.4f : 0f);
        float open = w - 2f * Thick - 0.6f;
        KitBuildings.Shell(r, k.wall, k.corner, k.plinth, Inset, z0, w, d, high, Thick, k.plinthHigh, new[] { new KitOpening(Thick + 0.3f, open, high - 0.4f) }, null, new[] { new KitOpening(d * 0.5f - 0.4f, 0.8f, 0.7f, 1.3f) });
        float x0 = Inset, x1 = Inset + w;
        foreach (float x in new[] { x0 + 0.15f, x1 - 0.15f })
        {
            KitParts.Post(r, k.frame, new Vector3(x, 0f, Inset + 0.15f), high - 0.2f, 0.16f);
            if (k.lashed) KitParts.Lashing(r, new Vector3(x, high - 0.4f, Inset + 0.15f), 0.12f);
        }
        KitParts.Beam(r, k.frame, new Vector3(x0, high - 0.2f, Inset + 0.15f), new Vector3(x1, high - 0.2f, Inset + 0.15f), 0.16f, false);
        float top = high;
        switch (k.kind)
        {
            case WorkshopRoof.Gable: KitParts.ShingleRoof(r, k.roof, k.wall, new Vector3(x0 - 0.1f, high, Inset), w + 0.2f, r.depth - Inset * 2f, k.rise, true); top += k.rise; break;
            case WorkshopRoof.Flat: KitParts.FlatRoof(r, k.roof, k.wall, new Vector3(x0, high, Inset), w, r.depth - Inset * 2f, 0.25f, 0.5f, 0.2f); top += 0.75f; break;
            case WorkshopRoof.Lean:
                r.Begin(KitPart.ShingleRoof, k.roof);
                float run = r.depth - Inset * 2f;
                r.Add(SolidShape.Box, k.roof, new Vector3(Inset + w * 0.5f, high + k.rise * 0.5f, Inset + run * 0.5f), new Vector3(w + 0.3f, 0.12f, Mathf.Sqrt(run * run + k.rise * k.rise)), Quaternion.Euler(-Mathf.Atan2(k.rise, run) * Mathf.Rad2Deg, 0f, 0f));
                top += k.rise;
                break;
            case WorkshopRoof.Dome:
                r.Begin(KitPart.ShingleRoof, k.roof);
                r.Add(SolidShape.Dome, k.roof, new Vector3(Inset + w * 0.5f, high + k.rise * 0.5f, Inset + (r.depth - Inset * 2f) * 0.5f), new Vector3(w + 0.6f, k.rise, r.depth - Inset * 2f + 0.2f), Quaternion.identity);
                top += k.rise;
                break;
            default: KitParts.Pitch(r, k.roof, new Vector3(Inset + w * 0.5f, high, Inset + (r.depth - Inset * 2f) * 0.5f), w + 0.4f, r.depth - Inset * 2f + 0.3f, k.rise, false); top += k.rise; break;
        }
        float bz = Inset + 0.35f;
        KitBuildings.Legs(r, k.frame, x0 + 0.5f, bz, x0 + w * 0.45f, bz + BenchDeep - 0.1f, BenchHigh, 0.1f, false);
        KitParts.Plank(r, k.bench, new Vector3(x0 + 0.4f, BenchHigh, bz - 0.05f), new Vector3(x0 + w * 0.45f + 0.1f, BenchHigh + 0.08f, bz + BenchDeep));
        float rx = v.door == 0 ? x1 - Thick - 0.5f : x0 + Thick + 0.5f;
        for (int i = 0; i < 3; i++)
        {
            float y = 0.5f + i * 0.7f;
            KitParts.Beam(r, k.stock, new Vector3(rx, y, z0 + 0.6f), new Vector3(rx, y, z0 + d - 0.6f), 0.18f, true);
        }
        var at = new Vector3(x0 + w * 0.72f, 0f, Inset + 0.7f + (v.extra == 1 ? 0.3f : 0f));
        r.Begin(KitPart.Tub, k.trade);
        r.Add(k.tradeShape, k.trade, at + Vector3.up * (k.tradeSize.y * 0.5f), k.tradeSize, Quaternion.identity);
        r.Door(Inset + w * 0.5f, Mathf.Min(open, 2.4f), Mathf.Min(KitBuildings.DoorHigh, high - 0.4f), Inset);
        r.Block(SolidShape.Box, k.wall, new Vector3(x0, 0f, z0), new Vector3(x1, high, z0 + d));
        r.Block(k.kind == WorkshopRoof.Flat ? SolidShape.Box : SolidShape.Prism, k.roof, new Vector3(x0, high, Inset), new Vector3(x1, top, r.depth - Inset));
    }
}
