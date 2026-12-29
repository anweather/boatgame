using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// What the castle town's ground is laid with (#1824), a picture of 0.75 m a dot for its page: how far each place is from setts, from flags, from trodden earth and from ploughed land, 128 at the edge and 32 a metre, more inside.
static class Ground
{
    public const float Dot = 0.75f, West = -450f, South = -410f;
    public const int Wide = 1340, Deep = 947;

    public static IEnumerable<(string, byte[], object)> Parts(CastlePlan plan)
    {
        var bytes = new byte[Wide * Deep * 4];
        var crops = new byte[Wide * Deep * 4];
        System.Threading.Tasks.Parallel.For(0, Deep, j =>
        {
            for (int i = 0; i < Wide; i++)
            {
                var p = new Vector2(West + i * Dot, South + j * Dot);
                int k = (j * Wide + i) * 4;
                float setts = -4f, flags = -4f, earth = -4f, field = -4f;
                foreach (var w in plan.ways)
                {
                    float off = w.half - w.line.Off(p);
                    if (w.alley || w.track) earth = Mathf.Max(earth, off);
                    else setts = Mathf.Max(setts, off);
                }
                foreach (var s in plan.squares)
                {
                    float off = Inside(s.ring, p);
                    if (s.paving == "flags") flags = Mathf.Max(flags, off);
                    else setts = Mathf.Max(setts, off);
                }
                (setts, flags, earth, field) = CastleGrounds.Laid(plan, p, setts, flags, earth, field);
                bytes[k] = Told(setts);
                bytes[k + 1] = Told(flags);
                bytes[k + 2] = Told(earth);
                bytes[k + 3] = Told(field);
                var at = CastleFields.At(plan, p);
                crops[k] = (byte)((int)at.crop * 32);
                crops[k + 1] = (byte)(at.within * 255f);
                crops[k + 2] = Told(at.edge);
                crops[k + 3] = (byte)(at.tone * 255f);
            }
        });
        yield return ("laid", bytes, new { cell = Dot, wide = Wide, deep = Deep, at = new[] { West, South } });
        yield return ("crops", crops, null);
    }

    static byte Told(float metres) => (byte)Mathf.Clamp(Mathf.RoundToInt(128f + metres * 32f), 0, 255);

    static float Inside(Vector2[] ring, Vector2 p)
    {
        float least = 99f;
        for (int k = 0; k < ring.Length; k++)
        {
            Vector2 a = ring[k], d = ring[(k + 1) % ring.Length] - a;
            least = Mathf.Min(least, (p - a - d * Mathf.Clamp01(Vector2.Dot(p - a, d) / d.sqrMagnitude)).magnitude);
        }
        return CastleLine.Holds(ring, p) ? least : -least;
    }
}
