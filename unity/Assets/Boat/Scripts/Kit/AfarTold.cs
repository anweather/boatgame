using UnityEngine;

// What a whole building throws toward an eye from one spot of its shape from afar (#1766), under every sun of AfarLight, gathered look by look (Add), and the one colour that throws the same back from the shape's own facing there (Answer): the best over all the suns, a dark one counting as much as a bright one.
public sealed class AfarTold
{
    public const float WholeSmooth = 0.05f, ShapeSmooth = 0f;
    const float Darkest = 1e-6f;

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
            float bright = AfarLight.Bright(wanted), weighs = 1f / Mathf.Max(Darkest, bright * bright);
            both += AfarLight.Times(light, Vector3.Max(Vector3.zero, wanted - gloss)) * weighs;
            own += AfarLight.Times(light, light) * weighs;
        }
        return new Vector3(both.x / own.x, both.y / own.y, both.z / own.z);
    }
}
