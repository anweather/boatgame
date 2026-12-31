using System.Collections.Generic;
using UnityEngine;

// The Valley Island's plants (#1770, ValleyLife): the living downs' own, their oaks kept to dry ground; alders where a wood stands in the wet; tall grass and rushes in the damp hollows; and where scree ends, boulders with bracken and thorns between them. Muddy says how wet a place is, stony how near the scree.
public static partial class PlantRules
{
    static readonly PlantRule[] valley = Valleyed();

    public static PlantRule[] Valley => valley;

    static float Damp(PlantPlace at) => S(0.5f, 0.66f, at.living.muddy);

    static float Scree(PlantPlace at) => at.Green ? at.living.stony : 0f;

    static PlantRule[] Valleyed()
    {
        var all = new List<PlantRule>
        {
            new() { kind = IslandPlant.Alder, shapes = 3, every = 5.4f, share = 0.85f, room = 1.6f, crown = 2.6f, stem = 0.24f, size = new Vector2(0.65f, 1.1f), steepest = 0.6f, fromAWay = 1.8f, sunk = 0.1f, where = at => at.living.Of(Grows.Wood) * Damp(at) },
            new() { kind = IslandPlant.Oak, shapes = 3, every = 19f, share = 0.6f, room = 2.6f, crown = 6.2f, stem = 0.45f, size = new Vector2(0.9f, 1.3f), steepest = 0.6f, fromAWay = 2.2f, sunk = 0.15f, where = at => at.living.Of(Grows.Wood) * (1f - Damp(at)) },
            new() { kind = IslandPlant.Willow, shapes = 3, every = 23f, share = 0.6f, room = 3f, crown = 4.4f, stem = 0.4f, size = new Vector2(0.65f, 1.05f), steepest = 0.35f, fromAWay = 2f, sunk = 0.1f, where = at => (at.living.grows is Grows.Reed or Grows.Meadow ? 1f : 0f) * Damp(at) },
        };
        foreach (var rule in LivingDowns())
        {
            if (rule.kind == IslandPlant.Sarsen || rule.kind == IslandPlant.Flint) continue;
            if (rule.kind == IslandPlant.Anthill) (rule.every, rule.group, rule.size) = (15f, 2, new Vector2(0.45f, 1f));
            if (rule.kind == IslandPlant.Bluebell) rule.every = 1.3f;
            if (rule.kind == IslandPlant.SwordGrass && rule.inWater) rule.every *= 1.25f;
            if (rule.kind == IslandPlant.SeaKale) (rule.every, rule.share) = (4.5f, 0.75f);
            if (rule.kind == IslandPlant.Oak)
            {
                var where = rule.where;
                rule.where = at => where(at) * (1f - Damp(at)) * (1f - 0.7f * Scree(at));
                if (rule.every < 10f) (rule.kind, rule.where) = (IslandPlant.Ash, at => where(at) * (1f - Damp(at)) * (1f - 0.5f * Scree(at)) * S(0.7f, 0.6f, at.glade));
            }
            all.Add(rule);
        }
        all.AddRange(new PlantRule[]
        {
            new() { kind = IslandPlant.Hawthorn, shapes = 2, every = 11f, share = 0.55f, room = 1.4f, crown = 2f, stem = 0.16f, size = new Vector2(0.55f, 1.1f), combed = true, steepest = 1f, fromAWay = 1.4f, sunk = 0.08f, where = at => Scree(at) * S(0.4f, 0.6f, at.glade) },
            new() { kind = IslandPlant.MossBoulder, shapes = 3, every = 7f, share = 0.7f, room = 1f, size = new Vector2(0.7f, 2.6f), withSlope = 0.7f, steepest = 0.7f, fromAWay = 1f, sunk = 0.3f, group = 2, groupReach = 3.5f, where = at => Scree(at) * S(0.3f, 0.6f, at.bed) },
            new() { kind = IslandPlant.Bracken, shapes = 2, every = 1.9f, share = 0.9f, room = 0.25f, size = new Vector2(0.75f, 1.35f), steepest = 1f, fromAWay = 0.6f, where = at => PlantFields.Band(0.08f, 0.3f, 0.8f, 1.1f, Scree(at)) * S(0.36f, 0.52f, at.glade) },
            new() { kind = IslandPlant.MeadowGrass, shapes = 3, every = 1.3f, share = 0.9f, size = new Vector2(0.95f, 1.5f), withSlope = 0.6f, fromAWay = 0.25f, where = at => InMeadow(at) * Damp(at) * S(0.3f, 0.5f, at.bed) },
            new() { kind = IslandPlant.Marram, shapes = 2, every = 1.25f, share = 0.92f, room = 0.15f, size = new Vector2(0.65f, 1.35f), combed = true, fromAWay = 0.4f, sunk = 0.05f, lowest = 0.35f, where = at => at.living.bedside * S(0.3f, 0.5f, at.bed) },
            new() { kind = IslandPlant.SwordGrass, shapes = 3, every = 2.2f, share = 0.8f, room = 0.2f, size = new Vector2(0.5f, 0.9f), combed = true, fromAWay = 0.5f, group = 2, groupReach = 0.8f, where = at => InMeadow(at) * Damp(at) * S(0.42f, 0.6f, at.glade) },
        });
        foreach (var rule in PlantBanks.Of(LivingBiome))
            if (rule.kind != IslandPlant.WetStreak) all.Add(rule);
        foreach (var rule in PlantBeaches.Of(LivingBiome))
        {
            if (rule.kind == IslandPlant.Strewn) rule.sunk = 0.035f;
            if (rule.kind == IslandPlant.StormLeft) (rule.every, rule.size) = (9f, new Vector2(0.8f, 1.7f));
            all.Add(rule);
        }
        return Trees(all);
    }

    static PlantRule[] Trees(List<PlantRule> all)
    {
        var first = all.FindAll(r => r.crown > 0f);
        first.AddRange(all.FindAll(r => r.crown <= 0f));
        return first.ToArray();
    }
}
