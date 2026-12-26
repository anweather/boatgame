using UnityEngine;

// What a whole building throws toward an eye from one spot of its shape from afar (#1766), under the few suns of AfarLight or all of them, gathered look by look (Add), and the one colour that throws the same back from the shape's own facing there (Answer); or, for a face of one tone, that colour with the face's corners leant out of the sun or spread as far as the building there answers it like a hollow or a round thing (Rounded): the best over all the suns, a dark one counting as much as a bright one.
public sealed class AfarTold
{
    public const float WholeSmooth = 0.05f, ShapeSmooth = 0f;
    const float Darkest = 1e-6f, Evenly = 1.6f;

    static readonly (float lean, float spread)[] bends = { (0f, 0f), (0.3f, 0f), (0.7f, 0f), (0f, 0.6f), (0f, 1.3f) };

    readonly Vector3[] thrown;
    Vector3 from;
    float much;

    public AfarTold(int suns = AfarLight.Few) => thrown = new Vector3[suns];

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

    public void Add((Vector3 colour, Vector3 facing, float shade) seen, Vector3 toward, float counts, AfarGleam gleam)
    {
        much += counts;
        from += toward * counts;
        gleam.Add(thrown, seen.colour, seen.facing, seen.shade, counts);
    }

    public void Add(AfarTold other)
    {
        much += other.much;
        from += other.from;
        for (int sun = 0; sun < thrown.Length; sun++) thrown[sun] += other.thrown[sun];
    }

    public static Vector3[] Bent(AfarShape.Face face, int bend, out Vector3 leant)
    {
        var (lean, spread) = bends[bend];
        var middle = Vector3.zero;
        foreach (var p in face.at) middle += p / face.at.Length;
        float reach = 1e-3f;
        foreach (var p in face.at) reach = Mathf.Max(reach, (p - middle).magnitude);
        leant = face.Way * (1f - lean) + Vector3.down * lean;
        var facings = new Vector3[face.at.Length];
        for (int i = 0; i < facings.Length; i++) facings[i] = (leant + (face.at[i] - middle) * (spread / reach)).normalized;
        return facings;
    }

    public (int bend, Vector3 colour) Rounded(AfarShape.Face face)
    {
        var (best, least) = ((0, Vector3.zero), float.MaxValue);
        var cells = new int[face.at.Length + 1];
        for (int bend = 0; bend < bends.Length; bend++)
        {
            var facings = Bent(face, bend, out var leant);
            for (int i = 0; i < facings.Length; i++) cells[i] = AfarGleam.Cell(facings[i]);
            cells[^1] = AfarGleam.Cell(leant.normalized);
            var (colour, off) = Quickly(cells, bends[bend].spread > 0f ? 0 : cells.Length - 1);
            if (off < least) (best, least) = ((bend, colour), off);
        }
        return best;
    }

    (Vector3 colour, float off) Quickly(int[] cells, int first)
    {
        Vector3 both = Vector3.zero, own = Vector3.zero, all = Vector3.zero;
        for (int sun = 0; sun < thrown.Length; sun++)
        {
            var light = Vector3.zero;
            for (int i = first; i < cells.Length; i++) light += AfarGleam.Thrown(cells[i], sun);
            light /= cells.Length - first;
            var wanted = Vector3.Max(Vector3.zero, thrown[sun] / much - AfarLight.Sheen);
            float weighs = 1f / Mathf.Max(Darkest, AfarLight.Bright(wanted) * AfarLight.Bright(wanted));
            both += AfarLight.Times(light, wanted) * weighs;
            own += AfarLight.Times(light, light) * weighs;
            all += AfarLight.Times(wanted, wanted) * weighs;
        }
        var colour = new Vector3(both.x / own.x, both.y / own.y, both.z / own.z);
        var left = all - AfarLight.Times(colour, both);
        return (colour, left.x + left.y + left.z);
    }

    public Vector3 Shown(int sun) => thrown[sun] / much;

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
