using UnityEngine;

// People of the castle town as simple standing figures (#1824), in the clothes of their work, always at the side of a way and never in it. They stand in for the game's own people.
public sealed class CastleFolk
{
    static readonly Color32[] Coats = { new(142, 74, 56, 255), new(84, 104, 82, 255), new(74, 90, 122, 255), new(152, 122, 74, 255), new(118, 92, 76, 255), new(170, 150, 120, 255), new(96, 66, 80, 255) };
    static readonly Color32[] Skins = { new(214, 168, 134, 255), new(186, 134, 100, 255), new(146, 98, 72, 255), new(226, 184, 152, 255) };
    static readonly Color32[] Linens = { new(226, 218, 200, 255), new(204, 190, 164, 255), new(90, 74, 60, 255), new(60, 54, 52, 255) };

    readonly CastlePlan plan;
    readonly CastleMason m;
    int count;

    public CastleFolk(CastlePlan plan, CastleMason mason)
    {
        this.plan = plan;
        m = mason;
    }

    float Dice(int k) => Seeded.Unit(77, count, k);

    public void One(Vector2 at, float turn, bool guard = false, float? high = null)
    {
        count++;
        m.Stand(at, high ?? plan.ground.High(at), new Vector2(Mathf.Sin(turn * Mathf.Deg2Rad), Mathf.Cos(turn * Mathf.Deg2Rad)));
        bool was = m.solid, skirt = !guard && Dice(1) < 0.5f;
        m.solid = false;
        float tall = 0.94f + 0.1f * Dice(2);
        var coat = guard ? new Color32(46, 66, 112, 255) : Coats[(int)(Dice(3) * 7f) % 7];
        var skin = Skins[(int)(Dice(4) * 4f) % 4];
        m.Use(CastleStuff.Cloth, skirt ? Coats[(int)(Dice(5) * 7f) % 7] : new Color32(88, 74, 60, 255), CastleSeen.Close);
        if (skirt) m.Drum(0f, 0f, 0.3f, 0.15f, 0.04f, 0.98f * tall, 7, 0f, false);
        else
            for (int s = -1; s <= 1; s += 2) m.Drum(s * 0.1f, s * 0.05f, 0.07f, 0.1f, 0f, 0.86f * tall, 5, 0f, false);
        m.Use(CastleStuff.Cloth, coat, CastleSeen.Close);
        m.Drum(0f, 0f, skirt ? 0.16f : 0.21f, 0.15f, 0.8f * tall, 1.08f * tall, 7, 0f, false);
        m.Drum(0f, 0f, 0.15f, 0.2f, 1.08f * tall, 1.42f * tall, 7);
        float lift = Dice(6);
        for (int s = -1; s <= 1; s += 2)
        {
            Vector3 shoulder = new(s * 0.22f, 1.38f * tall, 0f), elbow = new(s * 0.29f, 1.1f * tall, 0.03f), hand = lift < 0.35f ? new Vector3(s * 0.12f, 1.04f * tall, 0.27f) : s > 0 && lift < 0.6f ? new Vector3(0.36f, 1.3f * tall, 0.22f) : new Vector3(s * 0.27f, 0.84f * tall, 0.09f);
            m.Use(CastleStuff.Cloth, coat, CastleSeen.Close);
            m.Beam(shoulder, elbow, 0.1f, 0.1f);
            m.Beam(elbow, hand, 0.08f, 0.08f);
            m.Use(CastleStuff.Skin, skin, CastleSeen.Near);
            m.Beam(hand, hand + (hand - elbow).normalized * 0.09f, 0.07f, 0.07f);
        }
        m.Use(CastleStuff.Skin, skin, CastleSeen.Close);
        m.Drum(0f, 0.01f, 0.06f, 0.06f, 1.4f * tall, 1.5f * tall, 6, 0f, false);
        m.Drum(0f, 0.02f, 0.07f, 0.105f, 1.48f * tall, 1.6f * tall, 7, 0f, false);
        m.Drum(0f, 0.02f, 0.105f, 0.07f, 1.6f * tall, 1.72f * tall, 7);
        m.Use(guard ? CastleStuff.Iron : CastleStuff.Cloth, guard ? new Color32(128, 130, 134, 255) : Linens[(int)(Dice(7) * 4f) % 4], CastleSeen.Close);
        if (guard || Dice(8) < 0.5f) m.Drum(0f, 0.01f, guard ? 0.2f : 0.23f, guard ? 0.1f : 0.09f, 1.64f * tall, 1.7f * tall, 8, 0f, false);
        m.Drum(0f, 0f, 0.125f, 0.05f, 1.62f * tall, 1.79f * tall, 7);
        if (guard)
        {
            m.Use(CastleStuff.Timber, new Color32(150, 122, 84, 255), CastleSeen.Close);
            m.Beam(new Vector3(0.34f, 0f, 0.14f), new Vector3(0.36f, 2.3f, 0.2f), 0.035f, 0.035f);
            m.Use(CastleStuff.Iron, new Color32(150, 152, 156, 255), CastleSeen.Close);
            m.Drum(0.36f, 0.2f, 0.05f, 0.005f, 2.28f, 2.58f, 4, 0f, false);
        }
        else if (Dice(9) < 0.25f)
        {
            m.Use(CastleStuff.Straw, new Color32(176, 142, 92, 255), CastleSeen.Close);
            m.Drum(0f, 0.32f, 0.14f, 0.19f, 0.92f * tall, 1.08f * tall, 7);
        }
        m.solid = was;
    }
}
