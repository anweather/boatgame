using System.Collections.Generic;
using UnityEngine;

// The crowns of an ordinary planted island's trees taller than a hut, as its far shape holds them (#1709, -cut-leaves): the trees alone, laid by the same rules from the same seed as when the island is raised (IslandPlanting, its rocks and palms left out, so a tree here and there stands a step aside), each as high as its shape, its leaves in heaps where the real tree has them (PlantedHeaps), none where the broken rock has no ground for it (IRockAfar), and in the colour its leaves have from far off (farther out the ground alone wears it, FromFarOff: how much of what the sea sees is crowns, on green ground and elsewhere), so a wood does not go out when the near island gives way to its far shape. Home's are HomePlanted's own.
public static class PlantedCrowns
{
    public const float High = 0.95f;

    public static Color Leaf(IslandPlant kind) => kind switch
    {
        IslandPlant.RedPine => new Color(0.072f, 0.094f, 0.055f, 1f),
        IslandPlant.Birch => new Color(0.199f, 0.228f, 0.047f, 1f),
        IslandPlant.Oak => new Color(0.165f, 0.215f, 0.064f, 1f),
        IslandPlant.Ash => new Color(0.085f, 0.144f, 0.034f, 1f),
        IslandPlant.Alder => new Color(0.08f, 0.137f, 0.03f, 1f),
        IslandPlant.Willow => new Color(0.144f, 0.202f, 0.05f, 1f),
        IslandPlant.ButtressTree or IslandPlant.BrowsedTree => new Color(0.095f, 0.152f, 0.039f, 1f),
        IslandPlant.StiltTree => new Color(0.184f, 0.25f, 0.091f, 1f),
        IslandPlant.UmbrellaThorn => new Color(0.162f, 0.18f, 0.06f, 1f),
        IslandPlant.Ohia => new Color(0.112f, 0.132f, 0.046f, 1f),
        IslandPlant.OldThicket => new Color(0.085f, 0.1f, 0.036f, 1f),
        _ => default,
    };

    public static Color Bark(IslandPlant kind) => kind switch
    {
        IslandPlant.RedPine => new Color(0.22f, 0.095f, 0.045f, 1f),
        IslandPlant.Birch => new Color(0.42f, 0.4f, 0.34f, 1f),
        IslandPlant.ButtressTree or IslandPlant.BrowsedTree => new Color(0.17f, 0.125f, 0.08f, 1f),
        _ => new Color(0.11f, 0.075f, 0.05f, 1f),
    };

    public static float Tall(IslandPlant kind, int shape) => Whole(kind, WindCushion.Own(kind, shape));

    static float Whole(IslandPlant kind, int shape) => kind switch
    {
        IslandPlant.RedPine => shape == 0 ? 14.3f : shape == 1 ? 12.2f : 15.8f,
        IslandPlant.Birch => shape == 0 ? 9.2f : shape == 1 ? 7.8f : 10.2f,
        IslandPlant.Oak or IslandPlant.Ash => 8.9f,
        IslandPlant.Alder => shape == 0 ? 10.7f : shape == 1 ? 8.9f : 12.2f,
        IslandPlant.Willow => 7.6f,
        IslandPlant.Hawthorn => 3.1f,
        IslandPlant.ButtressTree => shape == 0 ? 18.8f : shape == 1 ? 16.1f : 21.6f,
        IslandPlant.BrowsedTree => shape == 0 ? 29.7f : shape == 1 ? 27.6f : 31.7f,
        IslandPlant.TreeFern => shape == 0 ? 3.5f : shape == 1 ? 2.6f : 4.6f,
        IslandPlant.StiltTree => shape == 2 ? 7f : 5.6f,
        IslandPlant.Nipa => 3.4f,
        IslandPlant.UmbrellaThorn => shape < 2 ? 4.9f : 3.8f,
        IslandPlant.OldThicket => shape == 0 ? 5f : 4.4f,
        IslandPlant.Ohia => shape == 0 ? 8.7f : shape == 1 ? 6.9f : 10.1f,
        _ => 0f,
    };

    public readonly struct Crown
    {
        public readonly Vector2 at;
        public readonly float foot, high, half, deep;
        public readonly Color leaf, bark;
        public readonly bool round;
        public readonly PlantedHeaps.Heap[] heaps;

        public Crown(Vector2 at, float foot, float high, float half, float deep, Color leaf, Color bark, bool round, PlantedHeaps.Heap[] heaps) => (this.at, this.foot, this.high, this.half, this.deep, this.leaf, this.bark, this.round, this.heaps) = (at, foot, high, half, deep, leaf, bark, round, heaps);
    }

    public static (float half, float deep) Spread(IslandPlant kind, int shape) => kind switch
    {
        IslandPlant.RedPine => (3.5f, 5.4f),
        IslandPlant.Birch => (1.6f, 4.8f),
        IslandPlant.Oak or IslandPlant.Ash => (4.4f, 3.8f),
        IslandPlant.Alder => (2.2f, 8.2f),
        IslandPlant.Willow => (4.1f, 5f),
        IslandPlant.ButtressTree => shape == 1 ? (5f, 6f) : (5f, 7.5f),
        IslandPlant.BrowsedTree => (6.3f, 5.3f),
        IslandPlant.StiltTree => (2.7f, 2.5f),
        IslandPlant.UmbrellaThorn => (3.3f, 1.5f),
        IslandPlant.OldThicket => (3.3f, 2.2f),
        IslandPlant.Ohia => shape == 1 ? (2.5f, 2.1f) : shape == 2 ? (3.4f, 3.3f) : (3.1f, 2.7f),
        _ => default,
    };

    public static int Heaps(IslandPlant kind) => kind == IslandPlant.Birch ? 1 : Round(kind) && kind is not (IslandPlant.UmbrellaThorn or IslandPlant.StiltTree) ? 3 : 2;

    public static bool Peaked(IslandPlant kind, int heap) => !Round(kind) || heap > 0 && heap == Heaps(kind) - 1;

    public static bool Round(IslandPlant kind) => kind is not (IslandPlant.RedPine or IslandPlant.Birch or IslandPlant.Alder);

    static PlantedHeaps.Heap[] HeapsOn(PlantedPiece p)
    {
        if (PlantedHeaps.Of(p.kind, WindCushion.Own(p.kind, p.shape)) is not { } own) return null;
        var placed = WindPruned.Placed(p.at + Vector3.down * p.sunk, p.turn, p.up == default ? Vector3.up : p.up, p.size, p.high, p.blown, p.tilt);
        var heaps = new PlantedHeaps.Heap[own.Length];
        for (int k = 0; k < own.Length; k++) heaps[k] = own[k].Placed(placed, p.size, p.high);
        return heaps;
    }

    public static bool Stand(IslandPlan plan) => CutLeaves.On && plan.made != null && (plan.planted ?? plan.woodsAfar) is { home: null } planted && IslandLeaves.Of(planted.biome) != null && (planted.rules ?? PlantRules.Of(planted.biome)) != null;

    public static (Color crowns, float onGreen, float elsewhere) FromFarOff(string biome) => biome switch
    {
        "jungle" => (Leaf(IslandPlant.ButtressTree), 0.6f, 0.18f),
        "mangrove" => (Leaf(IslandPlant.StiltTree), 0.3f, 0.76f),
        "downs" => (Leaf(IslandPlant.Oak), 0.37f, 0.16f),
        "pines" => (new Color(0.084f, 0.107f, 0.054f, 1f), 0.48f, 0.15f),
        "thorn" => (Leaf(IslandPlant.UmbrellaThorn), 0.12f, 0.02f),
        _ => default,
    };

    public static Color Over(IslandPlan plan, Vector2 local, Color ground)
    {
        if (!Stand(plan)) return ground;
        var (crowns, onGreen, elsewhere) = FromFarOff((plan.planted ?? plan.woodsAfar).biome);
        return Color.Lerp(ground, crowns, plan.made.GroundAt(local) is MadeLook.Low or MadeLook.Mid or MadeLook.High ? onGreen : elsewhere);
    }

    public static List<Crown> Of(IslandPlan plan)
    {
        var crowns = new List<Crown>();
        if (!Stand(plan)) return crowns;
        var planted = plan.planted ?? plan.woodsAfar;
        var laid = IslandPlanting.Lay(planted, plan.made, BeachPlants.Heights(plan, out int n, out float step), n, step, plan.half, new List<Vector3>(), true);
        foreach (var p in laid.pieces)
        {
            var leaf = Leaf(p.kind);
            if (leaf.a <= 0f || plan.rockAfar?.Found?.Refuses(p.Local) == true) continue;
            float high = Tall(p.kind, p.shape) * p.high * High;
            var (half, deep) = Spread(p.kind, WindCushion.Own(p.kind, p.shape));
            crowns.Add(new Crown(WindPruned.TopOver(p, high), p.at.y - p.sunk, high, half * p.size, deep * p.high, leaf, Bark(p.kind), Round(p.kind), HeapsOn(p)));
        }
        return crowns;
    }
}
