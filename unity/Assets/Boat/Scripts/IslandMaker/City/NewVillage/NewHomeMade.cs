using System.Collections.Generic;
using UnityEngine;

// The new village made ready to be drawn, on a worker (#1631): what stands at a moment (NewHomeStands), and of each thing not made before its picture near by in the looks' own paints, its picture farther off in one draw, its lamps (each lit at its home's own hour, NewHomeEvening) and what stops a body; a thing whose key has not changed is the one made last time, so a home that gains a post costs one home and nothing else. Slot is a thing's place whatever its step, so the old one is taken away as the new one comes.
public sealed class NewHomeMade
{
    public sealed class Piece
    {
        public Stood stood;
        public string slot;
        public KitMesh near, plain;
        public List<(Vector3 at, float wide)> lamps = new();
        public List<NearSolids.Box> solids;
    }

    public readonly VillageRising rising;
    public readonly List<Piece> pieces = new();
    public int made;

    public static int StepOf(Stood s) => s.home ? int.Parse(s.key.Split(' ')[2], System.Globalization.CultureInfo.InvariantCulture) : 0;

    public static string SlotOf(Stood s)
    {
        if (s.slot != null) return s.slot;
        int last = s.key.LastIndexOf(' ');
        return last > 0 && (s.home || !s.key.StartsWith("yard") && !s.key.StartsWith("shore") && !s.key.StartsWith("sail") && !s.key.StartsWith("seat") && !s.key.StartsWith("camp seat") && !s.key.StartsWith("saved") && char.IsDigit(s.key[last + 1])) ? s.key.Substring(0, last) : s.key;
    }

    public NewHomeMade(NewVillagePlan plan, VillageRising rising, NewHomeMade before)
    {
        this.rising = rising;
        var known = new Dictionary<string, Piece>();
        if (before != null)
            foreach (var p in before.pieces) known[p.stood.key] = p;
        foreach (var s in NewHomeStands.At(plan, rising, false))
        {
            if (known.TryGetValue(s.key, out var kept))
            {
                pieces.Add(kept);
                continue;
            }
            made++;
            var recipe = s.make();
            var piece = new Piece { stood = s, slot = SlotOf(s), near = new KitMesh(), plain = new KitMesh { plain = true }, solids = NewHomeSolids.Of(plan.village, s, recipe, StepOf(s)) };
            piece.near.Add(recipe, Vector3.zero, Quaternion.identity);
            piece.plain.Add(recipe, Vector3.zero, Quaternion.identity);
            foreach (var g in recipe.glows)
                if (g.look == CityLooks.Glow) piece.lamps.Add((s.corner + s.Turn * g.at, g.size.x));
            pieces.Add(piece);
        }
    }

    public int NearTriangles
    {
        get
        {
            int n = 0;
            foreach (var p in pieces) n += p.near.Triangles;
            return n;
        }
    }

    public int PlainTriangles
    {
        get
        {
            int n = 0;
            foreach (var p in pieces) n += p.plain.Triangles;
            return n;
        }
    }
}
