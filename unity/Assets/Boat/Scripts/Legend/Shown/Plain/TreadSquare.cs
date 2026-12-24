using UnityEngine;

// The square round the view the tracks are trodden into the grass in (K45, Tread.hlsl): two bytes a texel, how flat a hoof has pressed it and how bright the print beside it glows, laid from a night's prints at a moment. Places are round the island's middle.
public sealed class TreadSquare
{
    public const int Size = 256;
    public const float Side = 32f, Texel = Side / Size, Pressed = 0.1f, Held = 0.24f, MovedBy = 4f, Every = 0.5f;

    public readonly byte[] cells = new byte[Size * Size * 2];
    public Vector2 corner;
    public int laid;

    public void Middle(Vector2 at) => corner = new Vector2(Mathf.Round(at.x), Mathf.Round(at.y)) - Vector2.one * (Side * 0.5f);

    public void Lay(HoofTrack track, UnicornIsland island, double world)
    {
        System.Array.Clear(cells, 0, cells.Length);
        laid = 0;
        foreach (var p in track.prints)
        {
            var at = p.at - corner;
            if (!p.fore || p.made > world || at.x < -Held || at.y < -Held || at.x > Side + Held || at.y > Side + Held) continue;
            laid++;
            Press(at, Pressed, Held, island.Glow(p, world));
        }
        GroundMarks.LayAt(track, out var lay, out _);
        if (world >= track.layFrom) Press(lay - corner, GroundMarks.LayWide * 0.55f, 0f, 0f);
    }

    void Press(Vector2 at, float pressed, float held, float glow)
    {
        float reach = Mathf.Max(pressed * 1.6f, held);
        int x0 = Mathf.Max(0, (int)((at.x - reach) / Texel)), x1 = Mathf.Min(Size - 1, (int)((at.x + reach) / Texel) + 1);
        int y0 = Mathf.Max(0, (int)((at.y - reach) / Texel)), y1 = Mathf.Min(Size - 1, (int)((at.y + reach) / Texel) + 1);
        for (int y = y0; y <= y1; y++)
            for (int x = x0; x <= x1; x++)
            {
                float off = (new Vector2((x + 0.5f) * Texel, (y + 0.5f) * Texel) - at).magnitude;
                int k = (y * Size + x) * 2;
                cells[k] = System.Math.Max(cells[k], (byte)(255f * Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(pressed * 1.6f, pressed, off))));
                if (held > 0f) cells[k + 1] = System.Math.Max(cells[k + 1], (byte)(255f * Mathf.Sqrt(glow) * Mathf.SmoothStep(0f, 1f, 1f - off / held)));
            }
    }
}
