using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// One great storm over the home island for the study of people on foot: its hours (HoursOfStorm), the village's ruin under it, the palms and buildings that still stand at each moment, and so what a person could do at any place then. The village's own ruin (HomeVillageRuin) says what goes in the first half and what in the second; a palm out on the island goes under whichever wind first bears it down.
public sealed class HomeInTheStorm
{
    const float Ruins = RuiningStorm.WindSpeed / HoursOfStorm.OurStrongest;

    public readonly HoursOfStorm hours;
    public readonly WindOverHome home;
    public readonly HomeVillageRuin ruin;
    public readonly float[] palmsGo;
    readonly Dictionary<(int turn, int epoch), WindOverHome.Shares> kept = new();

    public static HomeVillagePlan Village(IslandPlan p, int seed) => HomeVillage.Lay(HomeVillageSite.Of(seed, p.village, p.villageWay, p.villageLevel, p.villageRound, p.dockFrom, p.dockLength, (x, z) => p.Height(new Vector2(x, z))));

    public HomeInTheStorm(IslandPlan island, HomeVillagePlan plan, List<(Vector2 foot, float height)> palms, HoursOfStorm hours)
    {
        this.hours = hours;
        ruin = HomeVillageRuin.Of(plan, new HomeRuinStorm { way = hours.stormWay, shape = hours.shape, wind = hours.strongest * Ruins }, palms);
        home = new WindOverHome(island, ruin, palms, new SailorInWind());
        float top = hours.strongest * HoursOfStorm.OurTop / HoursOfStorm.OurStrongest;
        palmsGo = home.PalmsGo(home.Felt(hours.stormWay, home.AllUp, _ => true), top, hours.EyeFrom - StormShape.Edge);
        var second = home.PalmsGo(home.Felt(-hours.stormWay, home.AllUp, _ => true), top, hours.shape.second);
        for (int k = 0; k < palmsGo.Length; k++) palmsGo[k] = Mathf.Min(palmsGo[k], hours.EyeTo + second[k]);
        foreach (var p in ruin.palms) palmsGo[palms.FindIndex(q => q.foot == p.foot)] = p.goesAt;
    }

    public HomeLeft Left(int building) => ruin.buildings[building].left;

    public float GoesAt(int building) => ruin.buildings[building].goesAt;

    public bool Stands(int building, float since) => ruin.buildings[building].At(since) != HomeLeft.Down;

    public int Roofed => ruin.Roofed;

    public WindOverHome.Shares Felt(float since, Vector2 way)
    {
        int turn = Mathf.RoundToInt(Mathf.Atan2(way.x, way.y) * Mathf.Rad2Deg / 15f) % 24, epoch = (int)hours.shape.PartAt(since);
        var key = ((turn + 24) % 24, epoch);
        lock (kept)
        {
            if (kept.TryGetValue(key, out var s)) return s;
            var h = hours.shape;
            float at = (StormPart)epoch switch { StormPart.Before => -1f, StormPart.Rise => h.rise * 0.5f, StormPart.Height => h.rise + h.height * 0.5f, StormPart.Eye => h.Middle, StormPart.SecondHeight => h.EyeTo + h.second * 0.5f, StormPart.Tail => h.SecondTo + h.tail * 0.5f, _ => h.Over };
            var up = palmsGo.Select(g => g > at).ToList();
            float a = key.Item1 * 15f * Mathf.Deg2Rad;
            var snapped = Vector2.Dot(way, hours.stormWay) > 0.96f ? hours.stormWay : Vector2.Dot(way, hours.stormWay) < -0.96f ? -hours.stormWay : new Vector2(Mathf.Sin(a), Mathf.Cos(a));
            return kept[key] = home.Felt(snapped, up, b => Stands(ruin.buildings.IndexOf(b), at));
        }
    }

    public float SeaAt(float since) => ruin.SeaAt(since);

    public OnFoot Could(Vector2 p, float since)
    {
        var m = hours.At(since, p);
        return home.Could(p, Felt(since - hours.Later(p), m.way), m, hours.Wet(since - hours.Later(p)), SeaAt(since));
    }
}
