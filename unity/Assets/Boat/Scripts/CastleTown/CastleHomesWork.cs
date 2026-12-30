using System.Collections.Generic;
using UnityEngine;

// Where the castle town works (#1824): the smithy and the tannery open to the street, the mill with its wheel in the stream, the warehouses with a hoist over a great door, and the lofts where nets are mended and hung.
public sealed partial class CastleHomes
{
    void Works(float w, float d)
    {
        float low = Lowest(w, d), high = 3.6f, back = -d + (plot.use == CastlePlan.Use.Smithy ? 3.7f : 2.6f);
        var timber = Timbers[1];
        bool smith = plot.use == CastlePlan.Use.Smithy;
        m.Use(CastleStuff.Rubble, FootStone);
        m.Box(-w, w, low, -0.02f, -d, d, CastleMason.Side.Under);
        if (smith)
        {
            Hollow(-w, w, -d, back, low, high, CastleStuff.Rubble, FootStone, new List<CastleHole> { Gap(w - 1.2f, 1f, 0f, 2.05f) }, new List<CastleHole> { Gap(w, 0.9f, 1.1f, 0.9f) });
            OpenDoor(new CastleFront(m, new Vector2(w, back), new Vector2(-w, back)), w - 1.2f, 1f, 2.05f, Paints[4], false);
            SmithRoom(-w, w, -d, back, high);
            m.Use(CastleStuff.Rubble, FootStone);
        }
        else m.Box(-w, w, 0f, high, -d, back, CastleMason.Side.Under | CastleMason.Side.Top);
        m.Box(-w, -w + 0.5f, 0f, high, back, d, CastleMason.Side.Under | CastleMason.Side.Top | CastleMason.Side.Back);
        m.Use(CastleStuff.Timber, timber, CastleSeen.Wide);
        foreach (float x in new[] { 0f, w - 0.2f }) m.Cube(x, 0f, d - 0.25f, 0.3f, high, 0.3f, CastleMason.Side.Under);
        m.Box(-w, w, high - 0.3f, high, d - 0.4f, d - 0.1f);
        m.Use(CastleStuff.Tile, Tiles[3]);
        m.Gable(-w, w, -d, d, high, d * 0.95f, 0.6f, 0.18f, false);
        m.Use(CastleStuff.Plaster, Plasters[4]);
        var was = m.Within(0f, 0f, 0f, 90f);
        m.GableEnd(-d, d, high, d * 0.95f, w, true);
        m.GableEnd(-d, d, high, d * 0.95f, -w, false);
        m.Set(was);
        if (smith)
        {
            m.Use(CastleStuff.Rubble, new Color32(150, 128, 108, 255), CastleSeen.Wide);
            m.Box(-3.9f, -1.7f, 0f, 1f, back, back + 1.5f, CastleMason.Side.Under);
            m.Pavilion(-3.9f, -1.7f, back, back + 1.5f, 2.3f, high + 0.4f, 0.6f, 0.4f);
            m.Box(-3.3f, -2.3f, high + 0.3f, high + d * 0.95f + 2f, back + 0.2f, back + 1.1f);
            m.solid = false;
            Burning(-2.8f, 0.96f, back + 0.8f);
            m.solid = true;
            m.Use(CastleStuff.Iron, new Color32(62, 60, 60, 255), CastleSeen.Close);
            m.Cube(-0.9f, 0f, back + 2f, 0.42f, 0.62f, 0.42f);
            m.Cube(-0.9f, 0.62f, back + 2f, 0.9f, 0.2f, 0.26f);
        }
        else
            foreach (float x in new[] { -2.6f, -0.4f, 1.8f })
            {
                Barrel(x, 0f, 0.4f, 0.75f, 0.9f);
                m.Use(CastleStuff.Water, new Color32(110, 74, 48, 255), CastleSeen.Close);
                m.Drum(x, 0.4f, 0.66f, 0.66f, 0.7f, 0.92f, 8);
            }
        m.Use(CastleStuff.Planks, new Color32(120, 90, 60, 255), CastleSeen.Close);
        m.Box(w - 2.6f, w - 0.7f, 0.8f, 0.9f, back + 0.2f, back + 1.1f);
        for (int s = 0; s < 2; s++) m.Cube(w - 2.4f + s * 1.5f, 0f, back + 0.65f, 0.12f, 0.8f, 0.7f);
        Stack(w * 0.6f, -d + 1.1f, high, high + d * 0.95f + 0.6f);
    }

    public void Barrel(float x, float y, float z, float r, float high)
    {
        m.Use(CastleStuff.Planks, new Color32(132, 98, 62, 255), CastleSeen.Close);
        m.Drum(x, z, r * 0.84f, r, y, y + high * 0.5f, 8, 0f, false);
        m.Drum(x, z, r, r * 0.84f, y + high * 0.5f, y + high, 8);
        m.Use(CastleStuff.Iron, new Color32(58, 54, 50, 255), CastleSeen.Near);
        foreach (float t in new[] { 0.2f, 0.8f }) m.Drum(x, z, r * 0.94f, r * 0.94f, y + high * t - 0.03f, y + high * t + 0.03f, 8, 0f, false);
    }

    void Mill(float w, float d)
    {
        float low = Lowest(w, d) - 1.4f, high = 6.4f, rise = w * 1.25f;
        m.Use(CastleStuff.Rubble, FootStone);
        m.Box(-w, w, low, 3.4f, -d, d, CastleMason.Side.Under | CastleMason.Side.Top);
        m.Use(CastleStuff.Planks, new Color32(140, 112, 82, 255));
        m.Box(-w - 0.15f, w + 0.15f, 3.4f, high, -d - 0.15f, d + 0.15f, CastleMason.Side.Top);
        m.GableEnd(-w - 0.15f, w + 0.15f, high, rise, d + 0.15f, true);
        m.GableEnd(-w - 0.15f, w + 0.15f, high, rise, -d - 0.15f, false);
        m.Use(CastleStuff.Tile, Tiles[2]);
        m.Gable(-w - 0.15f, w + 0.15f, -d - 0.15f, d + 0.15f, high, rise, 0.45f, 0.18f, true);
        var face = new CastleFront(m, new Vector2(w, d), new Vector2(-w, d));
        face.Door(w * 0.7f, 0f, 1.5f, 2.3f, Paints[4], true);
        face.Window(w * 1.45f, 1f, 2.1f, 0.9f, Paints[4], true, true);
        new CastleFront(m, new Vector2(w, d + 0.15f), new Vector2(-w, d + 0.15f)).Window(w, 4.2f, 5.4f, 1f, Paints[4], true, false);
        Wheel(-d - 1.35f, low + 2.6f, 2.9f);
    }

    void Wheel(float z, float y, float r)
    {
        bool was = m.solid;
        m.solid = false;
        int first = m.faces.Count;
        m.Use(CastleStuff.Planks, new Color32(98, 76, 54, 255), CastleSeen.Wide);
        const int many = 14;
        for (int k = 0; k < many; k++)
        {
            Vector2 a = CastleMason.Round(r, k * 360f / many), b = CastleMason.Round(r, (k + 1f) * 360f / many), c = CastleMason.Round(r + 0.35f, k * 360f / many), i = CastleMason.Round(r - 0.45f, k * 360f / many);
            foreach (float at in new[] { z - 0.65f, z + 0.65f }) m.Beam(new Vector3(a.x, y + a.y, at), new Vector3(b.x, y + b.y, at), 0.12f, 0.34f);
            m.Beam(new Vector3(i.x, y + i.y, z), new Vector3(c.x, y + c.y, z), 1.3f, 0.06f);
            if (k % 2 == 0)
                foreach (float at in new[] { z - 0.65f, z + 0.65f }) m.Beam(new Vector3(0f, y, at), new Vector3(a.x, y + a.y, at), 0.1f, 0.14f);
        }
        m.Beam(new Vector3(0f, y, z - 1f), new Vector3(0f, y, z + 1.6f), 0.34f, 0.34f);
        Vector3 hub = m.At(0f, y, z);
        plan.turning.Add(new CastleTurning { at = hub, axis = m.At(0f, y, z + 1f) - hub, pace = 38f, first = first, last = m.faces.Count });
        m.solid = was;
    }

    void Store(float w, float d)
    {
        float low = Lowest(w, d), high = plot.use == CastlePlan.Use.NetLoft ? 5.6f : 6.6f, rise = d * 1.05f;
        bool loft = plot.use == CastlePlan.Use.NetLoft;
        var body = loft ? new Color32(136, 116, 92, 255) : Pick(Stones, 11);
        m.Use(CastleStuff.Rubble, loft ? FootStone : body);
        m.Box(-w, w, low, loft ? 2.9f : high, -d, d, CastleMason.Side.Under | CastleMason.Side.Top);
        m.Use(loft ? CastleStuff.Planks : CastleStuff.Rubble, body);
        if (loft) m.Box(-w - 0.1f, w + 0.1f, 2.9f, high, -d - 0.1f, d + 0.1f, CastleMason.Side.Top);
        var was = m.Within(0f, 0f, 0f, 90f);
        m.GableEnd(-d, d, high, rise, w, true);
        m.GableEnd(-d, d, high, rise, -w, false);
        m.Set(was);
        var tile = Pick(Tiles, 42);
        m.Use(CastleStuff.Tile, tile);
        m.Gable(-w, w, -d, d, high, rise, 0.45f, 0.18f, false);
        var paint = Pick(Paints, 18);
        for (int s = 0; s < 2; s++)
        {
            var face = s == 0 ? new CastleFront(m, new Vector2(w, d), new Vector2(-w, d)) : new CastleFront(m, new Vector2(-w, -d), new Vector2(w, -d));
            face.Door(w, 0f, 2.4f, 2.6f, paint, true);
            int bays = Mathf.Max(1, Mathf.RoundToInt((w - 2f) / 2.4f));
            for (int k = 0; k < bays; k++)
                foreach (float u in new[] { (w - 1.8f) * (k + 0.5f) / bays, w * 2f - (w - 1.8f) * (k + 0.5f) / bays })
                {
                    face.Window(u, 1.1f, 2.1f, 0.8f, paint, true, true);
                    face.Window(u, 3.9f, 4.9f, 0.8f, paint, true, !loft);
                }
        }
        foreach (var end in new[] { new CastleFront(m, new Vector2(w, -d), new Vector2(w, d)), new CastleFront(m, new Vector2(-w, d), new Vector2(-w, -d)) })
        {
            foreach (float u in new[] { d * 0.6f, d * 1.4f })
            {
                end.Window(u, 1.1f, 2.1f, 0.85f, paint, true, true);
                end.Window(u, 3.9f, 4.9f, 0.85f, paint, true, !loft);
            }
            end.Window(d, high + 0.7f, high + 1.9f, 0.9f, paint, true, false);
        }
        Hoist(d, high, rise, tile, paint);
        if (loft) Nets(w, d);
        else
        {
            Barrel(w - 0.6f, 0f, d + 0.5f, 0.36f, 0.95f);
            Barrel(w - 1.4f, 0f, d + 0.45f, 0.36f, 0.95f);
        }
    }

    void Hoist(float d, float high, float rise, Color32 tile, Color32 paint)
    {
        m.Use(CastleStuff.Planks, new Color32(140, 114, 84, 255), CastleSeen.Wide);
        m.Box(-1.3f, 1.3f, high - 0.3f, high + 2.6f, d * 0.2f, d + 0.12f, CastleMason.Side.Under | CastleMason.Side.Top | CastleMason.Side.Back);
        m.GableEnd(-1.3f, 1.3f, high + 2.6f, 1.6f, d + 0.12f, true);
        new CastleFront(m, new Vector2(1.3f, d + 0.12f), new Vector2(-1.3f, d + 0.12f)).Door(1.3f, high + 0.2f, 1.4f, 2f, paint, false);
        m.Use(CastleStuff.Tile, tile, CastleSeen.Wide);
        m.Gable(-1.3f, 1.3f, d * 0.05f, d + 0.12f, high + 2.6f, 1.6f, 0.3f, 0.14f, true);
        bool was = m.solid;
        m.solid = false;
        m.Use(CastleStuff.Timber, Timbers[1], CastleSeen.Close);
        m.Beam(new Vector3(0f, high + 3.1f, d - 0.6f), new Vector3(0f, high + 3.1f, d + 1.5f), 0.18f, 0.2f);
        m.Use(CastleStuff.Straw, new Color32(178, 154, 110, 255), CastleSeen.Close);
        m.Beam(new Vector3(0f, high + 3f, d + 1.3f), new Vector3(0f, high - 1.6f, d + 1.3f), 0.05f, 0.05f);
        m.solid = was;
    }

    void Nets(float w, float d)
    {
        bool was = m.solid;
        m.solid = false;
        m.Use(CastleStuff.Timber, Timbers[1], CastleSeen.Close);
        m.Beam(new Vector3(-w + 0.4f, 2.7f, d + 0.75f), new Vector3(-1.6f, 2.7f, d + 0.75f), 0.09f, 0.09f);
        for (int s = 0; s < 2; s++) m.Beam(new Vector3(-w + 0.6f + s * (w - 2.4f), 2.7f, d), new Vector3(-w + 0.6f + s * (w - 2.4f), 2.7f, d + 0.8f), 0.07f, 0.07f);
        m.Use(CastleStuff.Cloth, new Color32(112, 104, 84, 255), CastleSeen.Close);
        for (float x = -w + 0.5f; x < -1.7f; x += 0.8f)
        {
            float fall = 1f + 0.8f * Seeded.Unit(plot.seed, (int)(x * 11f), 7);
            m.Quad(new Vector3(x + 0.75f, 2.7f - fall, d + 0.8f), new Vector3(x, 2.7f - fall * 0.7f, d + 0.8f), new Vector3(x, 2.7f, d + 0.76f), new Vector3(x + 0.75f, 2.7f, d + 0.76f));
        }
        m.solid = was;
    }
}
