using System.Collections.Generic;
using UnityEngine;
using static CastleShape;

// What is built on the castle island as it is read from a kilometre and more (#1823): the castle's walls and swept roofs, gatehouse, towers, the sea gate, the village's roofs, temple and shrine, as plain blocks in the same places, sizes and colours, about two thousand triangles for all of it. Terraces, trees and ground have their own far levels.
public static class CastleIsleFar
{
    public const float From = 1150f;
    static readonly Color tile = CastleColours.Slate, white = CastleColours.White;

    static void Skirt(CastleShape s, float a, float b, float low, float ia, float ib, float high, Color c)
    {
        Vector3[] o = { V(-a, low, -b), V(a, low, -b), V(a, low, b), V(-a, low, b) }, i = { V(-ia, high, -ib), V(ia, high, -ib), V(ia, high, ib), V(-ia, high, ib) };
        for (int k = 0; k < 4; k++)
        {
            int n = (k + 1) % 4;
            var look = (o[k] + o[n]) * 0.5f;
            s.Quad(o[k], o[n], i[n], i[k], CastleIsleStuff.Earth, c, new Vector3(look.x, a, look.z));
            Vector3 up = V(0f, 0.75f, 0f), mid = Vector3.Lerp(o[k], o[n], 0.5f), edge = V(0f, -0.35f, 0f);
            s.Quad(o[k] + edge, mid + edge, mid, o[k] + up * 0.6f, CastleIsleStuff.Earth, c * 0.7f, new Vector3(look.x, 0f, look.z));
            s.Quad(mid + edge, o[n] + edge, o[n] + up * 0.6f, mid, CastleIsleStuff.Earth, c * 0.7f, new Vector3(look.x, 0f, look.z));
        }
    }

    static void Roof(CastleShape s, float a, float b, float low, float over, float high, Color c)
    {
        Skirt(s, a + over, b + over, low, a * 0.86f, b * 0.56f, low + high * 0.4f, c);
        float x = a * 0.95f, z = b * 0.58f, y = low + high * 0.4f, top = low + high;
        foreach (int e in new[] { -1, 1 })
        {
            s.Quad(V(-x, y, e * z), V(x, y, e * z), V(x, top, 0f), V(-x, top, 0f), CastleIsleStuff.Earth, c, V(0f, z, e * high));
            s.Triangle(V(e * x, y, -z), V(e * x, y, z), V(e * x, top, 0f), CastleIsleStuff.Earth, white, V(e, 0f, 0f));
        }
    }

    static void House(CastleShape s, Vector3 foot, float degrees, float a, float b, float top, float over, float high, Color walls, Color roof)
    {
        s.Frame(foot, degrees);
        s.Box(-a, a, -0.6f, top, -b, b, CastleIsleStuff.Earth, walls, Sides.Round);
        Roof(s, a, b, top - 0.3f, over, high, roof);
    }

    public static CastleShape Make(CastleIsleRaised land)
    {
        var s = new CastleShape { firm = false };
        var mid = new Vector3(CastleKeep.Middle.x, CastleIslePlan.CourtHigh, CastleKeep.Middle.y);
        float x = CastleKeep.Court.x, z = CastleKeep.Court.y;
        s.Frame(mid);
        Vector3[] foot = { V(-x - 3f, -15f, -z - 3f), V(x + 3f, -15f, -z - 3f), V(x + 3f, -15f, z + 3f), V(-x - 3f, -15f, z + 3f) }, head = { V(-x, 0f, -z), V(x, 0f, -z), V(x, 0f, z), V(-x, 0f, z) };
        for (int k = 0; k < 4; k++)
        {
            int n = (k + 1) % 4;
            var look = foot[k] + foot[n];
            s.Quad(foot[k], foot[n], head[n], head[k], CastleIsleStuff.Earth, CastleColours.Granite * 0.85f, new Vector3(look.x, 0f, look.z));
            s.Quad(head[k], head[n], head[n] + V(0f, 2.5f, 0f), head[k] + V(0f, 2.5f, 0f), CastleIsleStuff.Earth, white, new Vector3(look.x, 0f, look.z));
            s.Quad(head[k] + V(0f, 2.5f, 0f), head[n] + V(0f, 2.5f, 0f), head[n] * 0.985f + V(0f, 3f, 0f), head[k] * 0.985f + V(0f, 3f, 0f), CastleIsleStuff.Earth, tile, Vector3.up);
        }
        s.Frame(mid + CastleKeep.KeepAt);
        s.Box(-CastleKeep.HalfA[0] - 1.2f, CastleKeep.HalfA[0] + 1.2f, -0.5f, CastleKeep.Foot, -CastleKeep.HalfB[0] - 1.2f, CastleKeep.HalfB[0] + 1.2f, CastleIsleStuff.Earth, CastleColours.Granite, Sides.Round);
        for (int l = 0; l < 4; l++)
        {
            float a = CastleKeep.HalfA[l], b = CastleKeep.HalfB[l], y = CastleKeep.Floor(l), top = y + CastleKeep.Storey - CastleKeep.Slab;
            s.Box(-a, a, y + 0.9f, top + 0.4f, -b, b, CastleIsleStuff.Earth, white, Sides.Round);
            s.Box(-a - 0.05f, a + 0.05f, y, y + 0.95f, -b - 0.05f, b + 0.05f, CastleIsleStuff.Earth, CastleColours.Dark, Sides.Round);
            if (l < 3) Skirt(s, a + 1.9f, b + 1.9f, top - 0.75f, CastleKeep.HalfA[l + 1], CastleKeep.HalfB[l + 1], top + 0.7f, tile);
            else Roof(s, a, b, top - 0.35f, 2.15f, 5f, tile);
        }
        foreach (var (tx, tz, half, high) in new[] { (-x + 5f, -z + 5f, 4.6f, 6.4f), (x - 5f, -z + 5f, 4.2f, 3f), (-x + 5f, z - 5f, 4.6f, 6.4f), (x - 5f, z - 5f, 4.2f, 3f) }) House(s, mid + V(tx, 0f, tz), 0f, half * (high > 4f ? 0.8f : 1f), half * (high > 4f ? 0.8f : 1f), high, 1.5f, 2.6f, white, tile);
        House(s, mid + V(-x + 2.6f, 1.3f, CastleKeep.GateZ), 90f, 5.1f, 3.5f, 3f, 1.3f, 3f, white, tile);
        foreach (var p in land.plan.plots)
        {
            float c = Mathf.Cos(p.degrees * Mathf.Deg2Rad), d = Mathf.Sin(p.degrees * Mathf.Deg2Rad), back = p.retainer ? p.halfZ - 4.3f : 0f;
            House(s, new Vector3(p.at.x - back * d, p.high, p.at.y + back * c), p.degrees, p.retainer ? p.halfX - 2.6f : p.halfX, p.retainer ? 3.6f : p.halfZ, 2.9f, 1f, 2.4f, p.seed % 3 == 0 ? CastleColours.Cedar : white, p.seed % 3 == 1 && !p.retainer ? CastleColours.Roof : tile);
        }
        var gate = land.plan.Of("the shrine").at - CastleIslePlan.SeaGate;
        s.Frame(new Vector3(CastleIslePlan.SeaGate.x, 0f, CastleIslePlan.SeaGate.y), Mathf.Atan2(gate.y, gate.x) * Mathf.Rad2Deg - 90f);
        foreach (float e in new[] { -1f, 1f }) s.Box(e * 5.7f - 0.75f, e * 5.7f + 0.75f, -3f, 13.7f, -0.75f, 0.75f, CastleIsleStuff.Earth, CastleColours.Red, Sides.Round);
        s.Box(-7.8f, 7.8f, 10.6f, 11.6f, -0.4f, 0.4f, CastleIsleStuff.Earth, CastleColours.Red);
        s.Box(-9f, 9f, 13.6f, 15.1f, -0.7f, 0.7f, CastleIsleStuff.Earth, CastleColours.Red);
        s.Box(-9.8f, 9.8f, 15.1f, 15.7f, -0.95f, 0.95f, CastleIsleStuff.Earth, CastleColours.Dark);
        return s;
    }

    public static void Holy(CastleShape s, Vector3 shrine, float shrineTurned, Vector3 temple, float templeTurned, Vector3 tower)
    {
        s.firm = false;
        House(s, shrine, shrineTurned, 3.8f, 3f, 3.6f, 1.35f, 3f, CastleColours.Red, CastleColours.Brown);
        House(s, temple, templeTurned, 4.6f, 3.7f, 3.8f, 1.75f, 4.1f, white, tile);
        s.Frame(tower, templeTurned);
        for (int l = 0; l < 3; l++)
        {
            float a = 2.2f - 0.32f * l, y = 0.7f + l * 2.75f;
            s.Box(-a, a, y - (l == 0 ? 1.5f : 0f), y + 2.4f, -a, a, CastleIsleStuff.Earth, white, Sides.Round);
            Skirt(s, a + 1.5f, a + 1.5f, y + 2f, l == 2 ? 0.1f : a - 0.2f, l == 2 ? 0.1f : a - 0.2f, y + (l == 2 ? 4f : 2.9f), tile);
        }
    }
}
