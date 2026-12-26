using UnityEngine;

// What a whole building throws toward an eye from one spot of its shape from afar (#1766), under every sun of AfarLight, gathered look by look (Add), and the one colour that throws the same back from the shape's own facing there (Answer), leant out of the sun as far as the building there answers it less, a dark room not at all, and spread at its corners as far as it answers like a round thing (Turned): the best over all the suns, a dark one counting as much as a bright one.
public sealed class AfarTold
{
    public const float WholeSmooth = 0.05f, ShapeSmooth = 0f;
    const float Darkest = 1e-6f, Evenly = 1.6f;

    static readonly float[] leans = { 0f, 0.3f, 0.6f, 0.85f, 1f }, spreads = { 0f, 0.6f, 1.2f, 2f }, flat = { 0f };

    readonly Vector3[] thrown = new Vector3[AfarLight.Suns];
    Vector3 from;
    float much;

    public bool Known => much > 0f;

    public void Add((Vector3 colour, Vector3 facing, float shade) seen, Vector3 toward, float counts)
    {
        much += counts;
        from += toward * counts;
        for (int sun = 0; sun < thrown.Length; sun++)
        {
            var back = seen.shade > 0f
                ? (AfarLight.Times(seen.colour, AfarLight.Sky(seen.facing)) * AfarLight.Matt + AfarLight.Gloss(sun, seen.facing, toward, WholeSmooth, false)) * seen.shade
                : AfarLight.Times(seen.colour, AfarLight.Light(sun, seen.facing)) + AfarLight.Gloss(sun, seen.facing, toward, WholeSmooth, true);
            thrown[sun] += back * counts;
        }
    }

    public void Add(AfarTold other)
    {
        much += other.much;
        from += other.from;
        for (int sun = 0; sun < thrown.Length; sun++) thrown[sun] += other.thrown[sun];
    }

    public Vector3[] Turned(AfarShape.Face face, bool round)
    {
        var middle = Vector3.zero;
        foreach (var p in face.at) middle += p / face.at.Length;
        float reach = 1e-3f;
        foreach (var p in face.at) reach = Mathf.Max(reach, (p - middle).magnitude);
        Vector3[] best = null;
        float least = float.MaxValue;
        foreach (float spread in round ? spreads : flat)
            foreach (float lean in leans)
            {
                var ways = new Vector3[face.at.Length + 1];
                ways[^1] = face.Way * (1f - lean) + Vector3.down * lean;
                for (int i = 0; i < face.at.Length; i++) ways[i] = (ways[^1] + (face.at[i] - middle) * (spread / reach)).normalized;
                ways[^1] = ways[^1].normalized;
                var seen = spread > 0f ? ways : new[] { ways[^1] };
                float off = Off(Answer(seen), seen);
                if (off >= least) continue;
                least = off;
                best = ways;
            }
        return best;
    }

    float Off(Vector3 colour, Vector3[] facings)
    {
        float off = 0f;
        for (int sun = 0; sun < thrown.Length; sun++)
        {
            var wanted = thrown[sun] / much;
            var shown = Vector3.zero;
            foreach (var n in facings) shown += (AfarLight.Times(AfarLight.Light(sun, n), colour) + AfarLight.Gloss(sun, n, from.normalized, ShapeSmooth, true)) / facings.Length;
            off += (shown - wanted).sqrMagnitude * Weighs(wanted);
        }
        return off;
    }

    static float Weighs(Vector3 wanted) => 1f / Mathf.Max(Darkest, Mathf.Pow(AfarLight.Bright(wanted), Evenly));

    public Vector3 Answer(params Vector3[] facings)
    {
        Vector3 both = Vector3.zero, own = Vector3.zero, toward = from.normalized;
        for (int sun = 0; sun < thrown.Length; sun++)
        {
            Vector3 light = Vector3.zero, gloss = Vector3.zero;
            foreach (var n in facings)
            {
                light += AfarLight.Light(sun, n) / facings.Length;
                gloss += AfarLight.Gloss(sun, n, toward, ShapeSmooth, true) / facings.Length;
            }
            var wanted = thrown[sun] / much;
            float weighs = Weighs(wanted);
            both += AfarLight.Times(light, Vector3.Max(Vector3.zero, wanted - gloss)) * weighs;
            own += AfarLight.Times(light, light) * weighs;
        }
        return new Vector3(both.x / own.x, both.y / own.y, both.z / own.z);
    }
}
