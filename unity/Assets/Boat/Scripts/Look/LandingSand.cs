using System;
using System.Threading.Tasks;

// The sand one lands on, drawn once into six square pictures that repeat without a seam (brief 635): ripples left by waves, with crests that fork, end and begin again; the dry sand's dents; what the highest wave leaves (weed, sticks, shells); the small gullies of water running back; crabs' holes with their pellets and a gull's prints; and shingle. Each keeps the ground's lean in its first two channels, a tone in the third and how soon a thing shows in the fourth. From fixed seeds, so every player sees the same; LandingSandShown makes the texture and BeachSand.hlsl lays it on the beaches.
public static class LandingSand
{
    public const int Side = 1024, Sizes = 11, Pictures = 6, Channels = 4;
    public const int Ripples = 0, Dry = 1, Strand = 2, Runnels = 3, Shingle = 4, Life = 5;
    public const float LeanMost = 1.2f;
    public static readonly float[] Across = { 3.2f, 3.7f, 2.1f, 3.4f, 2.6f, 4.6f };

    const int Mask = Side - 1;

    sealed class Sheet
    {
        public readonly float texel;
        public readonly float[] high = new float[Side * Side], tone = new float[Side * Side], soon = new float[Side * Side];

        public Sheet(int picture) => texel = Across[picture] / Side;

        public void Each(float x, float y, float reach, Action<int, float, float> at)
        {
            int left = (int)MathF.Floor((x - reach) / texel), right = (int)MathF.Ceiling((x + reach) / texel), low = (int)MathF.Floor((y - reach) / texel), top = (int)MathF.Ceiling((y + reach) / texel);
            for (int j = low; j <= top; j++)
                for (int i = left; i <= right; i++) at((j & Mask) * Side + (i & Mask), i * texel - x, j * texel - y);
        }

        public byte[] Bytes()
        {
            var bytes = new byte[Side * Side * Channels];
            for (int j = 0; j < Side; j++)
                for (int i = 0; i < Side; i++)
                {
                    int k = (j * Side + i) * Channels;
                    float along = high[j * Side + ((i + 1) & Mask)] - high[j * Side + ((i - 1) & Mask)], up = high[((j + 1) & Mask) * Side + i] - high[((j - 1) & Mask) * Side + i];
                    bytes[k] = Leaning(along / (2f * texel));
                    bytes[k + 1] = Leaning(up / (2f * texel));
                    bytes[k + 2] = Share(tone[j * Side + i]);
                    bytes[k + 3] = Share(soon[j * Side + i]);
                }
            return bytes;
        }
    }

    static byte Leaning(float lean) => Share(0.5f + 0.5f * lean / LeanMost);

    static byte Share(float v) => (byte)(Math.Clamp(v, 0f, 1f) * 255f + 0.5f);

    public static byte[] Pixels()
    {
        var made = new Func<Sheet>[] { Rippled, Dented, Stranded, Gullied, Stony, Lived };
        var whole = new byte[Pictures * Side * Side * Channels];
        Parallel.For(0, Pictures, p => made[p]().Bytes().CopyTo(whole, p * Side * Side * Channels));
        return whole;
    }

    public static byte[][] Levels() => Levels(Pixels());

    public static byte[][] Levels(byte[] whole)
    {
        var levels = new byte[Sizes][];
        levels[0] = whole;
        for (int level = 1; level < Sizes; level++) levels[level] = Halved(levels[level - 1], Side >> level);
        return levels;
    }

    static byte[] Halved(byte[] from, int side)
    {
        int row = 2 * side * Channels;
        var to = new byte[Pictures * side * side * Channels];
        Parallel.For(0, Pictures * side, j =>
        {
            for (int k = 0; k < side * Channels; k++)
            {
                int a = 2 * j * row + 2 * (k - k % Channels) + k % Channels;
                to[j * side * Channels + k] = (byte)((from[a] + from[a + Channels] + from[a + row] + from[a + row + Channels] + 2) >> 2);
            }
        });
        return to;
    }

    static Sheet Rippled()
    {
        var sheet = new Sheet(Ripples);
        float waves = Across[Ripples] / 0.088f;
        var crests = Combed(11, waves, 0.2f, MathF.PI / 2f, 0.36f, 6);
        var rungs = Combed(12, waves * 1.35f, 0.25f, 0f, 0.55f, 3);
        var where = SandWaves.Noise(13, 2f, 6f);
        var strength = SandWaves.Noise(14, 3f, 9f);
        var grain = SandWaves.Noise(15, 60f, 240f);
        var patches = SandWaves.Noise(16, 2.5f, 26f);
        float[] aside = SandWaves.Noise(17, 1.5f, 4.5f), along = SandWaves.Noise(18, 1.5f, 4.5f);
        (crests, rungs) = (Swayed(crests, aside, along), Swayed(rungs, aside, along));
        for (int k = 0; k < Side * Side; k++)
        {
            float crest = 0.5f + 0.5f * crests[k], sharp = crest * MathF.Sqrt(crest), laddered = Eased((where[k] - 0.35f) / 0.9f), strong = 0.55f + 0.45f * Eased(0.5f + 0.6f * strength[k]);
            sheet.high[k] = 0.0125f * strong * (sharp + 0.07f * laddered * (1f - 0.6f * sharp) * (0.5f + 0.5f * rungs[k])) + 0.00035f * grain[k];
            sheet.tone[k] = 0.5f + strong * (sharp - 0.45f);
            sheet.soon[k] = 0.5f + 0.5f * Held(0.9f * patches[k]);
        }
        return sheet;
    }

    static float[] Swayed(float[] field, float[] aside, float[] along)
    {
        const float Most = 0.011f * Side;
        var swayed = new float[field.Length];
        for (int j = 0; j < Side; j++)
            for (int i = 0; i < Side; i++)
            {
                int k = j * Side + i;
                float x = i + Side + 0.5f * Most * aside[k], y = j + Side + Most * along[k];
                int left = (int)x, low = (int)y;
                float f = x - left, g = y - low;
                float At(int a, int b) => field[((low + b) & Mask) * Side + ((left + a) & Mask)];
                swayed[k] = (At(0, 0) * (1f - f) + At(1, 0) * f) * (1f - g) + (At(0, 1) * (1f - f) + At(1, 1) * f) * g;
            }
        return swayed;
    }

    static float[] Combed(int seed, float waves, float loose, float way, float fan, int rounds)
    {
        var field = SandWaves.Noise(seed, waves * 0.7f, waves * 1.3f);
        for (int r = 0; r < rounds; r++)
        {
            field = SandWaves.Kept(field, (x, y) =>
            {
                float far = MathF.Sqrt(x * x + y * y), off = (far - waves) / (waves * loose), turned = MathF.Atan2(y, x) - way;
                turned -= MathF.PI * MathF.Round(turned / MathF.PI);
                return MathF.Exp(-off * off - turned * turned / (fan * fan));
            });
            for (int k = 0; k < field.Length; k++) field[k] = Held(1.7f * field[k]);
        }
        return field;
    }

    static Sheet Dented()
    {
        var sheet = new Sheet(Dry);
        var draws = new SandDraws(21);
        var broad = SandWaves.Noise(22, 5f, 8f);
        var close = SandWaves.Noise(23, 14f, 60f);
        var grain = SandWaves.Noise(24, 90f, 300f);
        for (int k = 0; k < Side * Side; k++) sheet.high[k] = 0.008f * broad[k] + 0.0007f * close[k];
        for (int n = 0; n < 300; n++)
        {
            float x = draws.Between(0f, Across[Dry]), y = draws.Between(0f, Across[Dry]), wide = 0.07f + 0.13f * draws.Unit() * draws.Unit(), deep = wide * draws.Between(0.06f, 0.15f), turn = draws.Between(0f, 6.283f), slim = draws.Between(0.55f, 1f);
            float c = MathF.Cos(turn), s = MathF.Sin(turn);
            sheet.Each(x, y, wide * 2.2f, (k, a, b) =>
            {
                float u = (a * c + b * s) / wide, v = (b * c - a * s) / (wide * slim), r = u * u + v * v;
                sheet.high[k] += deep * (0.22f * MathF.Exp(-(r - 1.9f) * (r - 1.9f)) - MathF.Exp(-1.3f * r * r));
            });
        }
        for (int k = 0; k < Side * Side; k++)
        {
            sheet.tone[k] = 0.5f + 17f * sheet.high[k];
            sheet.high[k] += 0.00016f * grain[k];
        }
        for (int n = 0; n < 900; n++)
        {
            float x = draws.Between(0f, Across[Dry]), y = draws.Between(0f, Across[Dry]), wide = 0.0022f + 0.006f * draws.Unit() * draws.Unit(), soon = draws.Between(0.35f, 1f), turn = draws.Between(0f, 6.283f);
            float c = MathF.Cos(turn), s = MathF.Sin(turn);
            sheet.Each(x, y, wide * 1.6f, (k, a, b) =>
            {
                float u = (a * c + b * s) / wide, v = (b * c - a * s) / (wide * 0.6f), r = u * u + v * v;
                if (r > 1.6f) return;
                sheet.soon[k] = MathF.Max(sheet.soon[k], soon * Eased(1.6f - r));
                sheet.high[k] += 0.0018f * Eased(1.2f - r);
            });
        }
        return sheet;
    }

    static Sheet Stranded()
    {
        var sheet = new Sheet(Strand);
        var draws = new SandDraws(31);
        float all = Across[Strand];
        var tangled = SandWaves.Noise(32, 5f, 16f);
        Array.Fill(sheet.tone, 0.2f);
        const int Things = 9000;
        for (int n = 0; n < Things; n++)
        {
            float soon = 0.02f + 0.98f * MathF.Pow((n + 1f) / Things, 1.15f), x = draws.Between(0f, all), y = draws.Between(0f, all), kind = draws.Unit();
            float lies = 0.2f * draws.Bell() + 0.55f * tangled[At(x, y, all)];
            if (kind < 0.84f) Strip(sheet, x, y, draws.Between(-1f, 1f) * 1.2f + lies, 0.004f + 0.034f * draws.Unit() * draws.Unit(), draws.Between(0.0009f, 0.0032f), 9f * draws.Bell(), draws.Between(0.04f, 0.34f), soon);
            else if (kind < 0.91f) Weed(sheet, ref draws, x, y, lies, soon);
            else if (kind < 0.96f) Strip(sheet, x, y, 0.7f * draws.Bell() + lies, draws.Between(0.05f, 0.17f), draws.Between(0.0016f, 0.0045f), 0.8f * draws.Bell(), draws.Between(0.42f, 0.66f), soon);
            else Shell(sheet, ref draws, x, y, soon);
        }
        for (int n = 0; n < 70; n++) Shell(sheet, ref draws, draws.Between(0f, all), draws.Between(0f, all), draws.Between(0.72f, 1f));
        return sheet;
    }

    static int At(float x, float y, float all) => ((int)(y / all * Side) & Mask) * Side + ((int)(x / all * Side) & Mask);

    static void Strip(Sheet sheet, float x, float y, float turn, float longs, float half, float bends, float tone, float soon)
    {
        float step = sheet.texel * 0.8f;
        int steps = (int)(longs / step) + 1;
        for (int i = 0; i <= steps; i++)
        {
            float share = i / (float)steps, wide = half * (0.55f + 0.45f * MathF.Sqrt(MathF.Max(0f, 4f * share * (1f - share))));
            Dab(sheet, x, y, wide, tone * (0.85f + 0.3f * share), soon, 0.9f);
            x += MathF.Cos(turn) * step;
            y += MathF.Sin(turn) * step;
            turn += bends * step * (1f + 1.5f * MathF.Sin(share * 7f + tone * 40f));
        }
    }

    static void Weed(Sheet sheet, ref SandDraws draws, float x, float y, float lies, float soon)
    {
        float turn = lies + 0.5f * draws.Bell(), tone = draws.Between(0.03f, 0.3f), longs = 0.03f + 0.15f * draws.Unit() * draws.Unit();
        int limbs = 2 + (int)(5f * draws.Unit());
        for (int l = 0; l < limbs; l++)
        {
            float off = longs * draws.Unit() * 0.7f, side = 0.8f * draws.Bell();
            Strip(sheet, x + MathF.Cos(turn) * off, y + MathF.Sin(turn) * off, turn + side, longs * draws.Between(0.3f, 0.9f), draws.Between(0.001f, 0.0034f), 12f * draws.Bell(), tone, soon);
            if (draws.Unit() < 0.4f) Dab(sheet, x + MathF.Cos(turn) * off, y + MathF.Sin(turn) * off, draws.Between(0.004f, 0.008f), tone * 0.8f, soon, 1f);
        }
    }

    static void Dab(Sheet sheet, float x, float y, float wide, float tone, float soon, float round)
    {
        float reach = wide + sheet.texel * 1.2f;
        sheet.Each(x, y, reach + sheet.texel, (k, a, b) =>
        {
            float far = MathF.Sqrt(a * a + b * b), within = Math.Clamp((reach - far) / sheet.texel, 0f, 1f);
            if (far < reach + sheet.texel && soon * within >= sheet.soon[k]) sheet.tone[k] = tone;
            if (within <= 0f) return;
            sheet.soon[k] = MathF.Max(sheet.soon[k], soon * within);
            sheet.high[k] = MathF.Max(sheet.high[k], round * MathF.Sqrt(MathF.Max(0f, wide * wide - far * far)));
        });
    }

    static void Shell(Sheet sheet, ref SandDraws draws, float x, float y, float soon)
    {
        float wide = draws.Between(0.006f, 0.017f), turn = draws.Between(0f, 6.283f), c = MathF.Cos(turn), s = MathF.Sin(turn), tone = draws.Between(0.8f, 1f), slim = draws.Between(0.65f, 0.95f);
        sheet.Each(x, y, wide * 1.3f, (k, a, b) =>
        {
            float u = (a * c + b * s) / wide, v = (b * c - a * s) / (wide * slim), narrow = 0.55f + 0.45f * Eased(0.5f + 0.5f * v), r = MathF.Sqrt(u * u / (narrow * narrow) + v * v), within = Math.Clamp((1f - r) * wide / sheet.texel + 0.5f, 0f, 1f);
            if (within <= 0f) return;
            float ribs = 0.5f + 0.5f * MathF.Cos(MathF.Atan2(u, v + 1.15f) * 26f);
            sheet.tone[k] = tone - 0.07f * ribs;
            sheet.soon[k] = MathF.Max(sheet.soon[k] * (1f - within), soon * within);
            sheet.high[k] = wide * 0.45f * MathF.Sqrt(MathF.Max(0f, 1f - r * r)) + 0.0005f * ribs;
        });
    }

    static Sheet Gullied()
    {
        var sheet = new Sheet(Runnels);
        var draws = new SandDraws(41);
        float all = Across[Runnels];
        float[] sways = SandWaves.Noise(42, 6f, 30f), fine = SandWaves.Noise(43, 24f, 80f), ink = new float[Side * Side];
        for (int n = 0; n < 17; n++)
        {
            float headX = all * ((n * 0.618034f + 0.03f * draws.Bell()) % 1f), headY = draws.Between(0f, all), longs = draws.Between(0.9f, 2.3f), spreads = draws.Between(0.05f, 0.16f);
            int threads = 12 + (int)(16f * draws.Unit());
            for (int t = 0; t < threads; t++) Thread(sheet, ref draws, sways, fine, ink, headX, headY, longs, spreads);
        }
        for (int k = 0; k < ink.Length; k++) (sheet.high[k], sheet.tone[k], sheet.soon[k]) = (-0.0017f * ink[k], ink[k], ink[k]);
        return sheet;
    }

    static void Thread(Sheet sheet, ref SandDraws draws, float[] sways, float[] fine, float[] ink, float headX, float headY, float longs, float spreads)
    {
        float all = Across[Runnels], from = longs * 0.55f * draws.Unit() * draws.Unit(), to = longs * draws.Between(0.6f, 1f), own = draws.Bell(), drift = 0f, x = headX + 0.25f * spreads * own * from, wide = draws.Between(0.0025f, 0.0075f), step = sheet.texel * 0.7f;
        for (float past = from; past < to; past += step)
        {
            float y = headY + past, opened = Eased(past / longs * 1.4f), sway = sways[At(x + 10f * all, y, all)], near = fine[At(x + 10f * all + 0.05f * own, y, all)];
            drift += (0.42f * sway + 0.55f * near * (0.35f + opened) + 0.75f * spreads * own * opened - drift) * 0.045f;
            x += drift * step;
            float fades = Eased((past - from) / 0.12f) * Eased((to - past) / 0.35f), w = wide * (0.7f + 0.8f * opened);
            sheet.Each(x, y, w * 2f, (k, a, b) => ink[k] = MathF.Max(ink[k], fades * Eased(1.25f - (a * a + b * b) / (w * w * 1.6f))));
        }
    }

    static Sheet Lived()
    {
        var sheet = new Sheet(Life);
        var draws = new SandDraws(51);
        float all = Across[Life];
        for (int n = 0; n < 9; n++)
        {
            float x = all * ((0.13f + n * 0.754878f) % 1f), y = all * ((0.31f + n * 0.569840f) % 1f), hole = draws.Between(0.009f, 0.017f), faces = draws.Between(0f, 6.283f), reach = draws.Between(0.13f, 0.3f);
            int balls = (int)draws.Between(120f, 330f);
            for (int b = 0; b < balls; b++)
            {
                float turned = faces + (0.5f * MathF.Round(draws.Bell() * 2.4f) + 0.12f * draws.Bell()) * 0.9f, far = hole * 2.1f + reach * MathF.Sqrt(draws.Unit()) * (1f - 0.25f * MathF.Abs(turned - faces)), ball = draws.Between(0.0026f, 0.0052f);
                if (far > hole * 1.9f) Ball(sheet, x + MathF.Cos(turned) * far, y + MathF.Sin(turned) * far, ball);
            }
            sheet.Each(x, y, hole * 3f, (k, a, b) =>
            {
                float r = MathF.Sqrt(a * a + b * b) / hole, open = Eased((1.15f - r) / 0.35f), rim = MathF.Exp(-(r - 1.55f) * (r - 1.55f) * 6f);
                sheet.high[k] += 0.004f * rim - 0.01f * open;
                sheet.tone[k] = MathF.Max(sheet.tone[k], open);
                sheet.soon[k] = MathF.Max(sheet.soon[k], MathF.Max(open, 0.8f * rim));
            });
        }
        for (int walk = 0; walk < 3; walk++)
        {
            float y = all * (0.17f + 0.33f * walk), sways = draws.Between(0.12f, 0.3f), begins = draws.Between(0f, 6.283f), stride = all / MathF.Round(all / 0.118f);
            bool turned = walk == 1;
            for (int n = 0; n * stride < all - 1e-3f; n++)
            {
                float past = n * stride, side = n % 2 == 0 ? 1f : -1f, bent = past / all * 6.283185f, up = y + sways * MathF.Sin(bent + begins), way = MathF.Atan(sways * 6.283185f / all * MathF.Cos(bent + begins)) + (turned ? MathF.PI : 0f);
                Gull(sheet, past - MathF.Sin(way) * 0.021f * side + 0.004f * draws.Bell(), up + MathF.Cos(way) * 0.021f * side + 0.004f * draws.Bell(), way - 0.2f * side + 0.07f * draws.Bell(), draws.Between(0.7f, 1f));
            }
        }
        return sheet;
    }

    static void Ball(Sheet sheet, float x, float y, float wide) => sheet.Each(x, y, wide * 1.5f, (k, a, b) =>
    {
        float r = MathF.Sqrt(a * a + b * b) / wide;
        if (r > 1.4f) return;
        sheet.high[k] = MathF.Max(sheet.high[k], wide * MathF.Sqrt(MathF.Max(0f, 1f - r * r)));
        sheet.tone[k] = MathF.Max(sheet.tone[k], 0.14f + 0.16f * Eased((r - 0.7f) * 3f));
        sheet.soon[k] = MathF.Max(sheet.soon[k], Eased((1.4f - r) / 0.4f));
    });

    static void Gull(Sheet sheet, float x, float y, float way, float deep)
    {
        float c = MathF.Cos(way), s = MathF.Sin(way);
        sheet.Each(x, y, 0.055f, (k, a, b) =>
        {
            float u = a * c + b * s + 0.012f, v = b * c - a * s, toes = 0f;
            for (int t = -1; t <= 1; t++)
            {
                float turn = 0.52f * t, longs = t == 0 ? 0.05f : 0.044f, along = u * MathF.Cos(turn) + v * MathF.Sin(turn), off = v * MathF.Cos(turn) - u * MathF.Sin(turn), wide = 0.0031f * (1.15f - 0.4f * along / longs);
                toes = MathF.Max(toes, Eased(1.5f - MathF.Abs(off) / wide) * Eased((along + 0.004f) / 0.005f) * Eased((longs - along) / 0.007f));
            }
            float web = Eased((0.036f - MathF.Sqrt(u * u + v * v)) / 0.006f) * Eased((u - 1.6f * MathF.Abs(v)) / 0.006f + 0.6f), pressed = deep * MathF.Max(toes, 0.3f * web);
            if (pressed <= 0.01f) return;
            sheet.high[k] -= 0.0042f * pressed;
            sheet.tone[k] = MathF.Max(sheet.tone[k], 0.42f * pressed);
            sheet.soon[k] = MathF.Max(sheet.soon[k], Eased(pressed * 2.5f));
        });
    }

    static Sheet Stony()
    {
        var sheet = new Sheet(Shingle);
        var draws = new SandDraws(61);
        float all = Across[Shingle];
        Array.Fill(sheet.high, -1f);
        const int Stones = 15000;
        for (int n = 0; n < Stones; n++)
        {
            float big = draws.Unit(), wide = 0.0075f + 0.035f * MathF.Pow(big, 5f) + 0.008f * draws.Unit(), slim = draws.Between(0.58f, 0.95f), turn = draws.Between(0f, 6.283f), c = MathF.Cos(turn), s = MathF.Sin(turn), thick = wide * draws.Between(0.4f, 0.62f), lies = 0.006f * draws.Unit() - 0.12f * thick, tone = draws.Unit(), square = draws.Between(2f, 2.9f);
            sheet.Each(draws.Between(0f, all), draws.Between(0f, all), wide * 1.05f, (k, a, b) =>
            {
                float u = MathF.Abs(a * c + b * s) / wide, v = MathF.Abs(b * c - a * s) / (wide * slim), r = MathF.Pow(u, square) + MathF.Pow(v, square);
                if (r >= 1f) return;
                float up = lies + thick * MathF.Sqrt(1f - r);
                if (up <= sheet.high[k]) return;
                sheet.high[k] = up;
                sheet.tone[k] = tone;
                sheet.soon[k] = Eased((1f - r) * 1.6f) * Math.Clamp(0.45f + up * 45f, 0f, 1f);
            });
        }
        for (int k = 0; k < sheet.high.Length; k++) if (sheet.high[k] < -0.5f) sheet.high[k] = -0.004f;
        return sheet;
    }

    static float Held(float v) => 1f - 2f / (MathF.Exp(2f * v) + 1f);

    static float Eased(float t)
    {
        t = Math.Clamp(t, 0f, 1f);
        return t * t * (3f - 2f * t);
    }
}
