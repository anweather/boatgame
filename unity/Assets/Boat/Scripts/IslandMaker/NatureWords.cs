using System.Collections.Generic;
using UnityEngine;

// The short words the biomes' tables of life are written in (D37): a plant, a stone and an animal each on a line, a creature out of myth, and a biome's life with the colours of its plants, its goods and what is made there.
internal static class NatureWords
{
    public const PlantLayer Ca = PlantLayer.Canopy, Un = PlantLayer.Understory, Gr = PlantLayer.Ground, Sh = PlantLayer.Shore, Wa = PlantLayer.Water;
    public const PlantHabit Gv = PlantHabit.Grove, Sc = PlantHabit.Scattered, Cp = PlantHabit.Carpet, Cl = PlantHabit.Clump, Lo = PlantHabit.Lone, Fr = PlantHabit.Fringe;
    public const LifeRole Bi = LifeRole.Bird, So = LifeRole.Shore, Fi = LifeRole.Fish, Py = LifeRole.Prey, Pr = LifeRole.Predator, Sv = LifeRole.Scavenger, My = LifeRole.Myth;
    public const BodySize Ti = BodySize.Tiny, Sm = BodySize.Small, Me = BodySize.Medium, La = BodySize.Large, Hu = BodySize.Huge;
    public const ActiveAt Dy = ActiveAt.Day, Dk = ActiveAt.Dusk, Nt = ActiveAt.Night, Al = ActiveAt.Always;

    static readonly string[] Met = { Natures.Roc, Natures.Raptors, Natures.LongNeck, Natures.Unicorn, Natures.Giant };

    static IslandGround[] At(string where)
    {
        var list = new List<IslandGround>();
        foreach (char c in where)
            switch (c)
            {
                case 'B': list.Add(IslandGround.Beach); break;
                case 'L': list.Add(IslandGround.Low); break;
                case 'M': list.Add(IslandGround.Mid); break;
                case 'H': list.Add(IslandGround.High); break;
                case 'C': list.Add(IslandGround.Cliff); break;
                case 'W': list.Add(IslandGround.Lake); list.Add(IslandGround.River); break;
                case 'F': list.Add(IslandGround.Field); break;
            }
        return list.ToArray();
    }

    public static Plant P(string name, PlantLayer layer, PlantHabit habit, float low, float high, string where, string gives, params string[] with) =>
        new Plant { name = name, layer = layer, habit = habit, height = new Vector2(low, high), grounds = At(where), gives = gives, with = with };

    public static Stone S(string name, StoneKind kind, StoneShape shape, StonePlace place, float r, float g, float b, bool sharp = false, string note = "") =>
        new Stone { name = name, kind = kind, shape = shape, place = place, colour = new Color(r, g, b, 1f), sharp = sharp, note = note };

    public static Animal A(string name, LifeRole role, BodySize body, ActiveAt active, string ways, string tell = "", string gives = "", params string[] eats) =>
        new Animal { name = name, role = role, body = body, active = active, ways = ways, tell = tell, gives = gives, eats = eats };

    public static Animal Myth(Animal a, float from)
    {
        a.strangeFrom = from;
        a.met = System.Array.IndexOf(Met, a.name) >= 0;
        return a;
    }

    public static Nature Life(string id, Plant[] plants, Stone[] stones, Animal[] animals)
    {
        var n = new Nature { biome = id };
        n.plants.AddRange(plants);
        n.stones.AddRange(stones);
        n.animals.AddRange(animals);
        return n;
    }

    public static Nature Tone(this Nature n, string plant, float r, float g, float b)
    {
        n.Plant(plant).colour = new Color(r, g, b, 1f);
        return n;
    }

    public static Nature Good(this Nature n, string good, float r, float g, float b)
    {
        n.goods[good] = new Color(r, g, b, 1f);
        return n;
    }

    public static Nature Made(this Nature n, string thing, float r, float g, float b)
    {
        n.made[thing] = new Color(r, g, b, 1f);
        return n;
    }
}
