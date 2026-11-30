using System.Collections.Generic;
using UnityEngine;

// What makes an island alive (D37): its biome's plants in layers that grow together, the stone and sand it is made of, and its animals by role (birds, shore life, fish, prey, predators, scavengers, and on the strangest islands creatures out of myth), each predator with prey to eat and a sign that it is near. An island takes its own share of its biome's life by its size (an islet holds birds and crabs; only a large island has room for a bear) and its seed, so two islands of one biome differ.
public enum PlantLayer
{
    Canopy,
    Understory,
    Ground,
    Shore,
    Water,
}

public enum PlantHabit
{
    Grove,
    Scattered,
    Carpet,
    Clump,
    Lone,
    Fringe,
}

public enum StoneKind
{
    Sand,
    Shingle,
    Pebbles,
    Boulders,
    Slabs,
    Columns,
    Scree,
    Crust,
    Crystals,
    Glass,
    Bone,
    Ice,
    Mud,
    Earth,
}

public enum StoneShape
{
    Rounded,
    Angular,
    Flat,
    Flaky,
    Jagged,
    Columnar,
    Porous,
    Crystalline,
    Fine,
}

public enum StonePlace
{
    Beach,
    River,
    Cliff,
    High,
    Low,
    Everywhere,
}

public enum LifeRole
{
    Bird,
    Shore,
    Fish,
    Prey,
    Predator,
    Scavenger,
    Myth,
}

public enum BodySize
{
    Tiny,
    Small,
    Medium,
    Large,
    Huge,
}

public enum ActiveAt
{
    Day,
    Dusk,
    Night,
    Always,
}

public sealed class Plant
{
    public string name, gives = "";
    public PlantLayer layer;
    public PlantHabit habit;
    public Vector2 height;
    public IslandGround[] grounds;
    public string[] with = System.Array.Empty<string>();
    public Color colour;
}

public sealed class Stone
{
    public string name, note = "";
    public StoneKind kind;
    public StoneShape shape;
    public StonePlace place;
    public Color colour;
    public bool sharp;
}

public sealed class Animal
{
    public string name, ways = "", tell = "", gives = "";
    public LifeRole role;
    public BodySize body;
    public ActiveAt active;
    public string[] eats = System.Array.Empty<string>();
    public SiteSize smallest = SiteSize.Tiny;
    public float strangeFrom;

    public bool Hunts => role == LifeRole.Predator || role == LifeRole.Myth && eats.Length > 0;
}

public sealed class Nature
{
    public string biome;
    public readonly List<Plant> plants = new();
    public readonly List<Stone> stones = new();
    public readonly List<Animal> animals = new();
    public readonly Dictionary<string, Color> goods = new();
    public readonly Dictionary<string, Color> made = new();

    public Plant Plant(string name) => plants.Find(p => p.name == name);

    public Animal Animal(string name) => animals.Find(a => a.name == name);

    readonly struct RockLike
    {
        public readonly StoneKind[] kinds;
        public readonly StonePlace[] places;
        public readonly bool placeFirst;

        public RockLike(bool placeFirst, StonePlace[] places, params StoneKind[] kinds)
        {
            this.placeFirst = placeFirst;
            this.places = places;
            this.kinds = kinds;
        }
    }

    static readonly RockLike[] rockLikes =
    {
        new(true, new[] { StonePlace.High, StonePlace.Everywhere, StonePlace.Low, StonePlace.Cliff }, StoneKind.Slabs, StoneKind.Boulders, StoneKind.Columns, StoneKind.Crystals, StoneKind.Ice, StoneKind.Glass, StoneKind.Bone),
        new(false, new[] { StonePlace.Everywhere, StonePlace.High, StonePlace.Low, StonePlace.Cliff }, StoneKind.Boulders, StoneKind.Bone, StoneKind.Slabs, StoneKind.Columns, StoneKind.Glass, StoneKind.Crystals, StoneKind.Ice),
        new(false, new[] { StonePlace.Low, StonePlace.High, StonePlace.Cliff, StonePlace.Everywhere, StonePlace.River, StonePlace.Beach }, StoneKind.Scree, StoneKind.Shingle, StoneKind.Pebbles, StoneKind.Glass, StoneKind.Crust, StoneKind.Boulders, StoneKind.Slabs, StoneKind.Bone),
        new(false, new[] { StonePlace.Beach, StonePlace.River, StonePlace.Everywhere, StonePlace.Low, StonePlace.High, StonePlace.Cliff }, StoneKind.Shingle, StoneKind.Pebbles, StoneKind.Crust, StoneKind.Boulders, StoneKind.Bone, StoneKind.Scree, StoneKind.Slabs, StoneKind.Glass),
        new(false, new[] { StonePlace.Cliff, StonePlace.High, StonePlace.Everywhere, StonePlace.Low }, StoneKind.Columns, StoneKind.Slabs, StoneKind.Crystals, StoneKind.Ice, StoneKind.Boulders, StoneKind.Glass, StoneKind.Bone),
        new(false, new[] { StonePlace.Cliff, StonePlace.High, StonePlace.Everywhere, StonePlace.Low }, StoneKind.Slabs, StoneKind.Columns, StoneKind.Boulders, StoneKind.Crystals, StoneKind.Ice, StoneKind.Glass, StoneKind.Bone),
    };

    public static bool Loose(Stone s) => s.shape == StoneShape.Fine || s.kind == StoneKind.Sand || s.kind == StoneKind.Mud || s.kind == StoneKind.Earth;

    public Stone RockOf(IslandRocks.Kind rock)
    {
        var like = rockLikes[(int)rock];
        Stone best = null, any = null;
        int bestScore = int.MaxValue;
        foreach (var s in stones)
        {
            if (Loose(s)) continue;
            any ??= s;
            int kind = System.Array.IndexOf(like.kinds, s.kind), place = System.Array.IndexOf(like.places, s.place);
            if (kind < 0) continue;
            if (place < 0) place = like.places.Length;
            int score = like.placeFirst ? place * 100 + kind : kind * 100 + place;
            if (score < bestScore)
            {
                bestScore = score;
                best = s;
            }
        }
        return best ?? any;
    }

    public static SiteSize RoomFor(BodySize body) => body switch
    {
        BodySize.Huge => SiteSize.Large,
        BodySize.Large => SiteSize.Medium,
        BodySize.Medium => SiteSize.Small,
        _ => SiteSize.Tiny,
    };
}

public sealed class IslandNature
{
    public Nature of;
    public readonly List<Plant> plants = new();
    public readonly List<Stone> stones = new();
    public readonly List<Animal> animals = new();

    public IEnumerable<Animal> Predators => animals.FindAll(a => a.Hunts);

    public static IslandNature For(IslandRecipe recipe, SiteSize size)
    {
        var n = Natures.Of(recipe.biome.id);
        var life = new IslandNature { of = n };
        int seed = recipe.seed;
        float U(int k) => Seeded.Plan(seed, 1700 + k);
        bool tiny = size == SiteSize.Tiny;
        for (int k = 0; k < n.plants.Count; k++)
        {
            var p = n.plants[k];
            if (tiny && p.layer == PlantLayer.Canopy && p.habit != PlantHabit.Fringe && U(k) < 0.6f) continue;
            if (U(100 + k) < 0.2f && n.plants.FindAll(x => x.layer == p.layer).Count > 1 && life.plants.Exists(x => x.layer == p.layer)) continue;
            life.plants.Add(p);
        }
        life.stones.AddRange(n.stones);
        var room = new List<Animal>();
        foreach (var a in n.animals)
            if (size >= a.smallest && size >= global::Nature.RoomFor(a.body) || a.role == LifeRole.Bird || a.role == LifeRole.Fish) room.Add(a);
        for (int k = 0; k < room.Count; k++)
        {
            var a = room[k];
            if (a.strangeFrom > 0f && recipe.strangeness < a.strangeFrom) continue;
            float keep = a.role switch { LifeRole.Bird => 0.85f, LifeRole.Fish => 0.9f, LifeRole.Shore => 0.8f, LifeRole.Prey => 0.75f, LifeRole.Scavenger => 0.6f, LifeRole.Predator => 0.65f, _ => 0.7f };
            if (U(200 + k) < keep) life.animals.Add(a);
        }
        if (!life.animals.Exists(a => a.role == LifeRole.Prey))
        {
            var prey = room.Find(a => a.role == LifeRole.Prey && a.strangeFrom <= recipe.strangeness);
            if (prey != null) life.animals.Add(prey);
        }
        life.animals.RemoveAll(a => a.Hunts && !life.animals.Exists(b => b != a && System.Array.IndexOf(a.eats, b.name) >= 0));
        return life;
    }
}
