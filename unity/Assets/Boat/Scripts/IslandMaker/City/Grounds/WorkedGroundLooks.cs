using System.Linq;
using UnityEngine;

// What a worked ground is covered with (WorkedGround): the bare pad, the scar of a cut, the turf on a bank, the trodden way, the floor indoors.
public sealed partial class WorkedGround
{
    public static TestPalette Trodden(TestPalette p)
    {
        if (p.wet.g <= p.wet.r) return p;
        var wet = Color.Lerp(p.wet, new Color(p.earth.r * TroddenDark, p.earth.g * TroddenDark, p.earth.b * TroddenDark), TroddenShare);
        return new TestPalette(p.lush, p.dry, p.seeding, p.earth, wet, p.shingle, p.bed, p.rock, p.snow, p.sand);
    }

    public TestLook Look(float x, float z, float height, float slope, float hollow)
    {
        var look = Bare(x, z, height, slope, hollow);
        float wear = worn == null ? 0f : worn(x, z);
        if (wear > 0f) look = Trodden(look, wear, x, z);
        return Grounded(look, x, z, wear);
    }

    static TestLook Trodden(TestLook look, float wear, float x, float z)
    {
        float earth = Mathf.Max(look.earth, Mathf.Clamp01(wear * (1f + 0.25f * TestGround.Noise(x / 0.8f, z / 0.8f, 3171))));
        float gravel = Mathf.Clamp01(wear * (1f - wear) * 3.2f * (0.6f + 0.5f * TestGround.Noise(x / 0.5f, z / 0.5f, 3173)));
        float room = Mathf.Max(0f, 1f - look.bed - look.mud - look.rock);
        float shingle = Mathf.Min(Mathf.Max(look.shingle, gravel * 0.45f), room);
        earth = Mathf.Min(earth, room - shingle);
        return new TestLook(look.bed, look.mud, shingle, earth, look.lush * (1f - 0.7f * wear), look.seeding * (1f - wear), look.rock, look.snow, Mathf.Min(look.sand, Mathf.Max(0f, room - shingle - earth)));
    }

    TestLook Grounded(TestLook look, float x, float z, float wear)
    {
        if (feet == null && footed == null && Works.walls.Count == 0) return look;
        float past = Contact.Past(x, z);
        if (Indoors(new Vector2(x, z))) return IndoorLook(x, z);
        if (past >= HaloBand) return look;
        float clear = Clearing(x, z, past);
        float band = 1f - Mathf.Clamp01((past - 0.1f) / (ContactBand + 0.4f * TestGround.Noise(x / 1.3f, z / 1.3f, 3175)));
        float halo = 1f - Mathf.Clamp01((past - ContactBand * 0.5f) / (HaloBand - ContactBand * 0.5f));
        float damp = band * band;
        float bare = look.earth + look.shingle;
        float mud = Mathf.Min(bare, 0.6f * damp);
        float earth = Mathf.Max(0f, look.earth - mud);
        float lush = Mathf.Max(look.lush, Mathf.Max(damp, Mathf.Lerp(look.lush, 1f, HaloLush * halo)));
        float seeding = Mathf.Max(look.seeding, band * 0.55f * (1f - wear));
        float drip = Mathf.Clamp01(1f - (past - 0.05f) / (DripReach + 0.35f * TestGround.Noise(x / 0.9f, z / 0.9f, 3177)));
        float room = Mathf.Max(0f, 1f - look.bed - look.mud - mud - look.shingle - earth - look.rock - look.snow - look.sand);
        float wet = Mathf.Min(room, DripWet * drip * drip * (0.7f + 0.3f * TestGround.Noise(x / 0.4f, z / 0.4f, 3179)));
        if (past < Underfoot) earth = Mathf.Max(earth, room - wet + earth);
        return Bared(new TestLook(look.bed, look.mud + mud + wet, look.shingle, earth, lush, seeding, look.rock, look.snow, look.sand), clear);
    }

    TestLook IndoorLook(float x, float z)
    {
        float wear = 0f;
        if (trodIndoors != null)
        {
            indoorWays ??= new WornLines(trodIndoors().Select(l => (l, WayHalf)));
            float past = indoorWays.Past(x, z);
            wear = 1f - Mathf.Clamp01((past - 0.15f * TestGround.Noise(x / 0.7f, z / 0.7f, 3211)) / WayReach);
            wear *= wear * (3f - 2f * wear);
        }
        float mud = Mathf.Clamp01(FloorDamp + WayDark * wear * (0.8f + 0.25f * TestGround.Noise(x / 0.35f, z / 0.35f, 3213)));
        return new TestLook(0f, mud, 0f, 1f - mud, 0f, 0f);
    }

    static TestLook Turfed(TestLook under, float earth) => new(0f, 0f, 0.05f, Mathf.Clamp01(earth), under.lush * 0.85f, under.seeding);

    static TestLook PadLook(float x, float z, float bare, float inside, TestLook under)
    {
        float edge = Mathf.Clamp01((inside + 0.7f * TestGround.Noise(x / 1.8f, z / 1.8f, 3105) + 0.3f * TestGround.Noise(x / 0.6f, z / 0.6f, 3106)) / 1.4f);
        float worn = Mathf.Clamp01(bare * edge * (0.8f + 0.35f * TestGround.Noise(x / 3f, z / 3f, 3101) + 0.15f * TestGround.Noise(x / 0.9f, z / 0.9f, 3103)));
        return new TestLook(0f, 0f, 0.08f * worn, Mathf.Clamp01(worn * 1.2f) * 0.92f, under.lush * 0.6f, under.seeding * (1f - worn));
    }

    static TestLook ScarLook(float x, float z, GroundWorked w, TestLook under)
    {
        float deep = Mathf.Clamp01((w.Cut - RockBelow) / 1.2f + 0.4f * TestGround.Noise(x / 2.5f, z / 2.5f, 3107));
        float rock = Mathf.Max(under.rock, deep);
        float stony = Mathf.Clamp01(0.25f + 0.3f * TestGround.Noise(x / 1.3f, z / 1.3f, 3109)) * (1f - rock);
        float lip = Mathf.Clamp01(1f - w.Cut / 0.35f) * 0.6f;
        return new TestLook(0f, 0f, stony, Mathf.Max(0f, 1f - rock - stony - lip), under.lush, 0f, rock);
    }

    static TestLook Bared(TestLook look, float c)
    {
        if (c <= 0f) return look;
        float room = Mathf.Max(0f, 1f - look.bed - look.mud - look.shingle - look.rock - look.snow - look.sand);
        return new TestLook(look.bed, look.mud, look.shingle, Mathf.Lerp(look.earth, room, c), look.lush * (1f - c), look.seeding * (1f - c), look.rock, look.snow, look.sand);
    }
}
