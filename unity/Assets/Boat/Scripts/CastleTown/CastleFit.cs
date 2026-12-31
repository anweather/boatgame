using System;
using UnityEngine;

// What a room of the castle town is fitted out with (#1824), in the room's own frame: its corner at nought, x and z along its walls, y up from its floor. Everything laid here belongs to that room (CastleRoom) and is drawn only where one may look into it. This file is the room itself, its walls as one stands before them, and what burns in it; CastleFitWalls its panels, hangings, ceilings and windows; CastleFitThings its furniture; CastleFitSmall what lies on it.
public sealed partial class CastleFit
{
    public static readonly Color32 Walnut = new(84, 56, 38, 255), Oak = new(122, 88, 56, 255), PaleOak = new(152, 116, 76, 255), Sooty = new(52, 40, 32, 255), Gold = new(204, 166, 84, 255), Black = new(44, 40, 38, 255), Steel = new(158, 160, 164, 255), Pewter = new(150, 152, 150, 255), Copper = new(144, 96, 68, 255), Clay = new(168, 98, 66, 255), Linen = new(226, 216, 194, 255), Limewash = new(226, 218, 200, 255), PaleStone = new(206, 196, 172, 255), Brick = new(150, 84, 62, 255);
    public static readonly Color32 Crimson = new(122, 44, 40, 255), Blue = new(52, 70, 104, 255), Green = new(64, 88, 62, 255), Ochre = new(158, 122, 62, 255);
    public static readonly Color32[] Dyes = { Crimson, Blue, Green, Ochre };

    public readonly CastleMason m;
    public readonly CastlePlan plan;
    readonly CastleFolk folk;
    readonly CastleMason.Frame outside;
    readonly (byte room, bool indoors, bool solid) was;
    public readonly CastleRoom room;
    public readonly float U, V, H;

    public CastleFit(CastleMason mason, CastlePlan plan, CastleFolk folk, string name, Vector3 corner, Vector3 size, float turn = 0f)
    {
        (m, this.plan, this.folk) = (mason, plan, folk);
        (U, H, V) = (size.x, size.y, size.z);
        was = (m.room, m.indoors, m.solid);
        outside = m.Within(corner.x, corner.y, corner.z, turn);
        room = CastleRoom.At(m, name, size);
        plan.rooms.Add(room);
        m.room = room.number = (byte)plan.rooms.Count;
        (m.indoors, m.solid) = (true, true);
    }

    public void Done()
    {
        m.Set(outside);
        (m.room, m.indoors, m.solid) = was;
    }

    public void Use(CastleStuff stuff, Color32 tint) => m.Use(stuff, tint, CastleSeen.Room);

    public void Wood(Color32 tint) => Use(CastleStuff.Planks, tint);

    public void Soft(Action lay)
    {
        bool held = m.solid;
        m.solid = false;
        lay();
        m.solid = held;
    }

    public void In(float x, float y, float z, float turn, Action lay)
    {
        var before = m.Within(x, y, z, -turn);
        lay();
        m.Set(before);
    }

    public void Before(int wall, Action<float> lay)
    {
        var before = wall switch { 0 => m.Within(0f, 0f, 0f, 0f), 1 => m.Within(U, 0f, 0f, 90f), 2 => m.Within(U, 0f, V, 180f), _ => m.Within(0f, 0f, V, -90f) };
        lay(wall % 2 == 0 ? U : V);
        m.Set(before);
    }

    public void Way(int wall, float middle, float beyond = 1.05f)
    {
        Before(wall, _ => room.doors.Add((m.At(Along(wall, middle), 0f, 0.9f), m.At(Along(wall, middle), 0f, -beyond))));
    }

    public float Along(int wall, float place) => wall switch { 0 or 1 => place, 2 => U - place, _ => V - place };

    public float Dice(int k, int l = 0) => Seeded.Unit(room.number * 131 + 17, k, l);

    public static Vector3 P(float x, float y, float z) => new(x, y, z);

    public static Color32 Shade(Color32 c, float k) => new((byte)Mathf.Clamp(c.r * k, 0f, 255f), (byte)Mathf.Clamp(c.g * k, 0f, 255f), (byte)Mathf.Clamp(c.b * k, 0f, 255f), 255);

    public const float Sat = 0.46f - CastleFolk.SeatsAt;

    public void Is(float x, float z, float turn, CastleRole role, string act, float from = 0f, float to = 0f, float up = 0f) => folk.Within(m, room.name, P(x, act.EndsWith("on a seat") ? up + Sat : up, z), turn, role, act, from, to);

    void Burns(Vector3 at, float strong, bool allDay)
    {
        Vector3 here = m.At(at);
        room.flames.Add(new CastleFlame { at = here, strong = strong, allDay = allDay });
    }

    static readonly Color32 Outer = new(224, 58, 14, 255), Mid = new(250, 108, 28, 255), Heart = new(255, 196, 108, 255), Ember = new(206, 48, 12, 255);

    public const float WheelByDay = 0.2f;

    public void Candle(float x, float y, float z, float tall = 0.16f, bool dish = true, float byDay = 0f)
    {
        Soft(() =>
        {
            if (dish)
            {
                Use(CastleStuff.Iron, Black);
                m.Drum(x, z, 0.06f, 0.02f, y, y + 0.025f, 6);
            }
            Use(CastleStuff.Plaster, new Color32(234, 224, 198, 255));
            m.Drum(x, z, 0.015f, 0.014f, y + 0.02f, y + tall, 5);
            m.Use(CastleStuff.Lamp, Heart, byDay > 0f ? CastleSeen.Room : CastleSeen.Night);
            m.Loft(new[] { P(x, y + tall + 0.005f, z), P(x, y + tall + 0.025f, z), P(x, y + tall + 0.07f, z) }, new[] { new Vector2(0.006f, 0.006f), new Vector2(0.012f, 0.012f), new Vector2(0.001f, 0.001f) }, 4, false);
        });
        if (byDay > 0f) Burns(P(x, y + tall + 0.05f, z), byDay, true);
        Burns(P(x, y + tall + 0.05f, z), 1f - byDay, false);
    }

    void Tongue(Vector3 foot, float wide, float tall, Color32 tint, int sides, float lean = 0f)
    {
        Use(CastleStuff.Lamp, tint);
        m.Loft(new[] { foot, foot + P(lean * 0.4f, tall * 0.32f, 0f), foot + P(lean * 0.2f, tall * 0.66f, 0f), foot + P(lean, tall, 0f) }, new[] { new Vector2(wide * 0.6f, wide * 0.6f), new Vector2(wide, wide), new Vector2(wide * 0.5f, wide * 0.5f), new Vector2(0.002f, 0.002f) }, sides, false);
    }

    const int FlamesOfAFire = 5;
    const float FireWide = 0.8f;

    public void Fire(float x, float y, float z, float half, float strong = 9f)
    {
        Soft(() =>
        {
            Use(CastleStuff.Timber, new Color32(46, 34, 28, 255));
            for (int k = 0; k < 5; k++) m.Beam(P(x - half * (0.95f - 0.1f * k), y + 0.07f + 0.07f * (k % 2), z - 0.16f + 0.08f * k), P(x + half * (0.75f + 0.05f * k), y + 0.12f + 0.05f * (k % 3), z + 0.14f - 0.07f * k), 0.12f, 0.12f);
            for (int k = 0; k < 14; k++)
            {
                Use(CastleStuff.Lamp, k % 3 == 0 ? Mid : Ember);
                m.Cube(x + half * (Seeded.Unit(k, 11) * 1.8f - 0.9f), y + 0.01f, z - 0.2f + 0.4f * Seeded.Unit(k, 12), 0.09f, 0.05f, 0.08f, CastleMason.Side.Under);
            }
            for (int k = 0; k < 26; k++)
            {
                float u = Seeded.Unit(k, 13) * 2f - 1f, tall = half * (0.55f + 0.75f * Seeded.Unit(k, 14)) * (1.15f - 0.65f * Mathf.Abs(u)), lean = 0.16f * (Seeded.Unit(k, 15) - 0.5f), deep = 0.26f * (Seeded.Unit(k, 16) - 0.5f);
                float wide = half * (0.055f + 0.045f * Seeded.Unit(k, 17));
                Vector3 foot = P(x + u * half * 0.75f, y + 0.1f, z + deep);
                Tongue(foot, wide, tall * (k % 7 == 0 ? 0.55f : 1f), k % 7 == 0 ? Heart : k % 5 < 2 ? Mid : Outer, 5, lean);
            }
        });
        for (int k = 0; k < FlamesOfAFire; k++) Burns(P(x + half * FireWide * (2f * k / (FlamesOfAFire - 1) - 1f), y + half * 0.75f, z), strong / FlamesOfAFire, true);
        plan.burning.Add(m.At(P(x, y + half * 0.75f, z)));
    }

    public void Coals(float x, float y, float z, float strong)
    {
        Burns(P(x, y, z), strong, true);
        plan.burning.Add(m.At(P(x, y, z)));
    }

    public void Wheel(float x, float y, float z, float r, int many, float to)
    {
        Soft(() =>
        {
            Use(CastleStuff.Iron, Black);
            for (int k = 0; k < many; k++)
            {
                Vector2 a = CastleMason.Round(r, k * 360f / many), b = CastleMason.Round(r, (k + 1) * 360f / many);
                m.Beam(P(x + a.x, y, z + a.y), P(x + b.x, y, z + b.y), 0.05f, 0.08f, CastleMason.Side.Ends);
                if (k % 2 == 0) m.Beam(P(x + a.x, y, z + a.y), P(x, y, z), 0.035f, 0.035f);
                if (k % (many / 4) == 0) m.Beam(P(x + a.x, y + 0.04f, z + a.y), P(x, y + r, z), 0.018f, 0.018f);
            }
            m.Beam(P(x, y + r, z), P(x, to, z), 0.025f, 0.025f);
        });
        for (int k = 0; k < many; k++)
        {
            Vector2 a = CastleMason.Round(r, k * 360f / many);
            Candle(x + a.x, y + 0.04f, z + a.y, byDay: WheelByDay);
        }
        plan.burning.Add(m.At(P(x, y - 0.15f, z)));
    }

    public void Lantern(float x, float y, float z, float to)
    {
        Soft(() =>
        {
            Use(CastleStuff.Iron, Black);
            m.Beam(P(x, to, z), P(x, y + 0.34f, z), 0.018f, 0.018f);
            m.Drum(x, z, 0.12f, 0.02f, y + 0.24f, y + 0.36f, 6, 0f, false);
            m.Drum(x, z, 0.1f, 0.1f, y - 0.02f, y, 6, 0f, true, true);
            for (int k = 0; k < 6; k++)
            {
                Vector2 a = CastleMason.Round(0.095f, k * 60f);
                m.Beam(P(x + a.x, y, z + a.y), P(x + a.x, y + 0.25f, z + a.y), 0.012f, 0.012f, CastleMason.Side.Ends);
            }
            Tongue(P(x, y + 0.05f, z), 0.03f, 0.13f, Heart, 5);
        });
        Burns(P(x, y + 0.12f, z), 2.6f, true);
        plan.burning.Add(m.At(P(x, y + 0.05f, z)));
    }

    public void Sconce(float x, float y)
    {
        Soft(() =>
        {
            Use(CastleStuff.Iron, Black);
            m.Box(x - 0.07f, x + 0.07f, y - 0.12f, y + 0.2f, 0.01f, 0.03f);
            m.Beam(P(x, y - 0.06f, 0.02f), P(x, y, 0.2f), 0.03f, 0.03f);
        });
        Candle(x, y, 0.2f);
    }
}
