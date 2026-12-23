using System;
using UnityEngine;

// A ship's planks as paintings (docs/design/studies/city-from-ground/quarters/hulks/light/): her side in one tone (tarred, old tar, brown, bleached), a row a strake, each row's planks butted where they fall, every plank its own age, the shadow of the strake above it, the caulk in its seams, the iron in its frames with the rust under it, tar worn off in patches, weed below the water and creeping over it; and her deck, planks end to end with pitch between. Laid by where along the ship and how many strakes up a point is (Along, Up), so a skin of any few faces shows every plank. The rows run from Under below the water to Rows; both ways a painting meets itself, but its top row is never laid beside its lowest.
public static class HullPaint
{
    public const int Rows = 20, Under = 2, Strakes = Rows - Under, Butts = 2;
    public const float Long = 14f, Strake = 0.35f;
    public const int DeckRows = 16;
    public const float DeckLong = 8f, DeckPlank = 0.27f;

    public static float Up(float strakes) => (Under + strakes) / Rows;

    public static float Along(float metres) => metres / Long;

    static float U(int a, int b, int salt) => 0.5f + 0.5f * KitNoise.Hash(a, b, salt);

    public static float Ease(float from, float to, float x)
    {
        float t = Mathf.Clamp01((x - from) / (to - from));
        return t * t * (3f - 2f * t);
    }

    public static float Woven(float x, float y, int around, int up, int salt)
    {
        int ix = Mathf.FloorToInt(x), iy = Mathf.FloorToInt(y);
        float fx = x - ix, fy = y - iy, u = fx * fx * (3f - 2f * fx), v = fy * fy * (3f - 2f * fy);
        int x0 = ix % around, x1 = (ix + 1) % around, y0 = iy % up, y1 = (iy + 1) % up;
        return 0.5f + 0.5f * Mathf.Lerp(Mathf.Lerp(KitNoise.Hash(x0, y0, salt), KitNoise.Hash(x1, y0, salt), u), Mathf.Lerp(KitNoise.Hash(x0, y1, salt), KitNoise.Hash(x1, y1, salt), u), v);
    }

    readonly struct Tones
    {
        public readonly Color weed, worn, seam;
        public readonly Color[,] planks;

        public Tones(string tone)
        {
            weed = KitMesh.ColourOf(RigShapes.Weed);
            worn = KitMesh.ColourOf(tone == RigShapes.Tar ? RigShapes.OldTar : tone == RigShapes.Bleached ? RigShapes.Plank : RigShapes.Brown);
            seam = Color.Lerp(Color.black, KitMesh.ColourOf(RigShapes.Tar), 0.6f);
            planks = new Color[Rows, Butts];
            for (int r = 0; r < Rows; r++)
                for (int k = 0; k < Butts; k++)
                {
                    float own = 0.93f + 0.14f * U(r, k, 9403 + tone.Length);
                    string laid = r < Under ? RigShapes.Weed : PlankOf(tone, U(r, k, 9401 + 7 * tone.Length));
                    var c = Color.Lerp(KitMesh.ColourOf(laid), KitMesh.ColourOf(tone), laid == RigShapes.Fresh ? 0.35f : 0f);
                    planks[r, k] = new Color(c.r * own, c.g * own, c.b * own, 1f);
                }
        }
    }

    static string PlankOf(string tone, float u)
    {
        if (u < 0.06f) return RigShapes.Fresh;
        if (tone == RigShapes.Tar) return u < 0.22f ? RigShapes.OldTar : u < 0.3f ? RigShapes.Brown : RigShapes.Tar;
        if (tone == RigShapes.OldTar) return u < 0.2f ? RigShapes.OldPlank : u < 0.36f ? RigShapes.Brown : RigShapes.OldTar;
        if (tone == RigShapes.Bleached) return u < 0.3f ? RigShapes.Plank : u < 0.38f ? RigShapes.OldPlank : RigShapes.Bleached;
        return u < 0.22f ? RigShapes.OldTar : u < 0.38f ? RigShapes.OldPlank : RigShapes.Brown;
    }

    static (int plank, float off) Butted(int row, float along, int salt)
    {
        float shift = U(row, 0, salt), least = float.MaxValue;
        int plank = Butts - 1;
        for (int k = 0; k < Butts; k++)
        {
            float at = Mathf.Repeat(shift + (k + 0.28f * U(row, k + 1, salt)) / Butts, 1f), past = Mathf.Repeat(along - at, 1f);
            if (past < least) (least, plank) = (past, k);
        }
        float next = float.MaxValue;
        for (int k = 0; k < Butts; k++)
        {
            float at = Mathf.Repeat(shift + (k + 0.28f * U(row, k + 1, salt)) / Butts, 1f);
            next = Mathf.Min(next, Mathf.Repeat(at - along, 1f));
        }
        return (plank, Mathf.Min(least, next));
    }

    static Color Times(Color c, float by) => new(c.r * by, c.g * by, c.b * by, 1f);

    const float Frames = 0.7f, Nail = 0.013f;

    public static KitPainting Side(string name, string tone)
    {
        var tones = new Lazy<Tones>(() => new Tones(tone));
        bool dark = tone == RigShapes.Tar, pale = tone == RigShapes.Bleached;
        Color At(float u, float v)
        {
            var t = tones.Value;
            float across = v * Rows, along = u * Long;
            int row = Mathf.Clamp((int)across, 0, Rows - 1);
            float f = across - row, low = f * Strake, high = (1f - f) * Strake, strake = across - Under;
            var (plank, off) = Butted(row, u, 9407);
            var c = t.planks[row, plank];
            float patch = Woven(u * 9f, v * 11f, 9, 11, 9411), fine = Woven(u * 37f, v * 60f, 37, 60, 9412);
            float wear = Ease(0.56f, 0.8f, patch * 0.7f + fine * 0.3f);
            if (row >= Under) c = Color.Lerp(c, t.worn, wear * (dark ? 0.4f : 0.3f));
            float grain = Woven(u * 60f, v * 400f, 60, 400, 9413 + row % 5), streak = Woven(u * 14f, v * 140f, 14, 140, 9414);
            float shade = 1f + (grain - 0.5f) * 0.16f + (streak - 0.5f) * 0.14f;
            float creep = 0.35f + 0.9f * patch + 0.7f * (fine - 0.5f);
            c = Color.Lerp(c, Times(t.weed, 0.85f + 0.3f * fine), Ease(creep + 0.12f, creep - 0.12f, strake));
            c = Times(c, 1f - 0.22f * Ease(3.2f, 0.6f, strake));
            shade *= 1f - 0.34f * Ease(0.075f, 0.004f, high);
            shade *= 1f + (dark ? 0.32f : 0.1f) * Ease(0.034f, 0.014f, low) * Ease(0.004f, 0.014f, low);
            c = Times(c, shade);
            float frame = Mathf.Abs(Mathf.Repeat(along + 0.5f * Frames, Frames) - 0.5f * Frames);
            foreach (float at in new[] { 0.26f, 0.72f })
            {
                float up = (f - at) * Strake, nail = Mathf.Sqrt(frame * frame + up * up);
                if (row < Under) break;
                float run = Ease(0.012f, 0.003f, frame) * Ease(-0.1f - 0.12f * patch, -0.01f, up) * Ease(0.01f, -0.005f, up);
                c = Color.Lerp(c, new Color(0.3f, 0.16f, 0.09f, 1f), run * (pale ? 0.42f : 0.3f));
                c = Color.Lerp(c, t.seam, 0.75f * Ease(Nail, Nail * 0.6f, nail));
            }
            float butt = Ease(0.009f, 0.004f, off * Long), seam = Ease(0.011f, 0.004f, low);
            return Color.Lerp(c, t.seam, Mathf.Max(butt, seam) * (dark ? 0.8f : 0.9f));
        }
        return new KitPainting(name, 2048, 1024, At);
    }

    public static KitPainting Deck(string name)
    {
        var planks = new Lazy<Color[,]>(() =>
        {
            var all = new Color[DeckRows, Butts];
            for (int r = 0; r < DeckRows; r++)
                for (int k = 0; k < Butts; k++)
                {
                    float u = U(r, k, 9421);
                    all[r, k] = Times(KitMesh.ColourOf(u < 0.24f ? RigShapes.OldPlank : u < 0.29f ? RigShapes.Fresh : RigShapes.Plank), 0.92f + 0.14f * U(r, k, 9422));
                }
            return all;
        });
        var pitch = new Lazy<Color>(() => KitMesh.ColourOf(RigShapes.Tar));
        Color At(float u, float v)
        {
            float across = v * DeckRows, along = u * DeckLong;
            int row = Mathf.Clamp((int)across, 0, DeckRows - 1);
            float f = across - row, side = Mathf.Min(f, 1f - f) * DeckPlank;
            var (plank, off) = Butted(row, u, 9427);
            float patch = Woven(u * 5f, v * 4f, 5, 4, 9431), grain = Woven(u * 40f, v * 260f, 40, 260, 9432), fine = Woven(u * 11f, v * 90f, 11, 90, 9433);
            var c = Times(planks.Value[row, plank], 0.94f + 0.12f * patch + (grain - 0.5f) * 0.14f + (fine - 0.5f) * 0.12f);
            float frame = Mathf.Abs(Mathf.Repeat(along + 0.4f, 0.8f) - 0.4f);
            foreach (float at in new[] { 0.25f, 0.75f })
            {
                float up = (f - at) * DeckPlank;
                c = Color.Lerp(c, pitch.Value, 0.6f * Ease(0.011f, 0.006f, Mathf.Sqrt(frame * frame + up * up)));
            }
            return Color.Lerp(c, pitch.Value, 0.92f * Mathf.Max(Ease(0.0095f, 0.005f, side), Ease(0.008f, 0.003f, off * DeckLong)));
        }
        return new KitPainting(name, 1024, 512, At, 50f);
    }
}
