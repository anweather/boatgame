using System.Collections.Generic;

// Which parts of a mesh can throw their shade and lay their depth as one draw (691): neither asks what a part is painted with, only which of its sides are drawn, so parts that follow one another in the mesh and are drawn from the same sides are one run of its corners. A part whose own shader has a say in it (cut leaves, water) stays by itself, and a run of one is no run: nothing would be saved.
public static class ShadeRuns
{
    public const int Own = -1;

    public readonly struct Run
    {
        public readonly int first, parts, from, count, sides;

        public Run(int first, int parts, int from, int count, int sides) => (this.first, this.parts, this.from, this.count, this.sides) = (first, parts, from, count, sides);

        public bool Holds(int part) => part >= first && part < first + parts;
    }

    public static List<Run> Of(IReadOnlyList<(int from, int count, int sides)> parts)
    {
        var runs = new List<Run>();
        for (int first = 0, next; first < parts.Count; first = next)
        {
            var (from, count, sides) = parts[first];
            next = first + 1;
            if (sides == Own) continue;
            while (next < parts.Count && parts[next].sides == sides && parts[next].from == from + count) count += parts[next++].count;
            if (next - first > 1) runs.Add(new Run(first, next - first, from, count, sides));
        }
        return runs;
    }

    public static int Order(string look)
    {
        if (System.Array.IndexOf(CityLooks.CutSheets, look) >= 0 || look == CityLooks.Missing) return 2;
        return OrderOfPaint(KitMesh.PaintOf(look));
    }

    public static int OrderOfPaint(string paint)
    {
        if (paint == nameof(KitLook.Sail)) return 2;
        foreach (var look in BothSides)
            if (paint == look.ToString()) return 1;
        return 0;
    }

    static readonly KitLook[] BothSides = { KitLook.Cloth };
}
