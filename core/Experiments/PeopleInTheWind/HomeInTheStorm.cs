using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// One great storm over the home island for the study of people on foot: its hours (StormHours), the village's ruin under it, the palms and buildings that still stand at each moment, and so what a person could do at any place then. A storm with an eye blows from both sides: a building's worse fate of the two counts.
public sealed class HomeInTheStorm
{
    const float Ruins = RuiningStorm.WindSpeed / StormHours.OurStrongest;
    const int Epochs = 4;

    public readonly StormHours hours;
    public readonly WindOverHome home;
    public readonly HomeVillageRuin ruin, back;
    public readonly float[] palmsGo;
    readonly Dictionary<(int turn, int epoch), WindOverHome.Shares> kept = new();

    public static HomeVillagePlan Village(IslandPlan p, int seed) => HomeVillage.Lay(HomeVillageSite.Of(seed, p.village, p.villageWay, p.villageLevel, p.villageRound, p.dockFrom, p.dockLength, (x, z) => p.Height(new Vector2(x, z))));

    public HomeInTheStorm(IslandPlan island, HomeVillagePlan plan, List<(Vector2 foot, float height)> palms, StormHours hours)
    {
        this.hours = hours;
        ruin = HomeVillageRuin.Of(plan, new HomeRuinStorm { way = hours.stormWay, over = hours.Over, wind = hours.strongest * Ruins }, palms);
        home = new WindOverHome(island, ruin, palms, new SailorInWind());
        if (hours.eye > 0f) back = HomeVillageRuin.Of(plan, new HomeRuinStorm { way = -hours.stormWay, over = hours.Over, wind = hours.strongest * Ruins }, palms);
        float top = hours.At(hours.Over * 0.25f).speed;
        palmsGo = home.PalmsGo(home.Felt(hours.stormWay, home.AllUp, _ => true), top, hours.Over);
        if (back == null) return;
        var second = home.PalmsGo(home.Felt(-hours.stormWay, home.AllUp, _ => true), top, hours.Over);
        for (int k = 0; k < palmsGo.Length; k++) palmsGo[k] = Mathf.Min(palmsGo[k], float.IsInfinity(second[k]) ? second[k] : hours.EyeTo + second[k] * 0.5f);
    }

    public HomeLeft Left(int building) => back == null || ruin.buildings[building].left > back.buildings[building].left ? ruin.buildings[building].left : back.buildings[building].left;

    public float GoesAt(int building)
    {
        float first = ruin.buildings[building].goesAt;
        if (back == null || back.buildings[building].left <= ruin.buildings[building].left) return first;
        return Mathf.Min(first, hours.EyeTo + back.buildings[building].goesAt * 0.5f);
    }

    public bool Stands(int building, float since) => Left(building) != HomeLeft.Down || since < GoesAt(building);

    public int Roofed => Enumerable.Range(0, ruin.buildings.Count).Count(k => Left(k) == HomeLeft.Whole);

    int Epoch(float since) => since < 0f ? 0 : 1 + Mathf.Min(Epochs - 1, (int)(since / hours.Over * Epochs));

    public WindOverHome.Shares Felt(float since, Vector2 way)
    {
        int turn = Mathf.RoundToInt(Mathf.Atan2(way.x, way.y) * Mathf.Rad2Deg / 15f) % 24, epoch = Epoch(since);
        var key = ((turn + 24) % 24, epoch);
        lock (kept)
        {
            if (kept.TryGetValue(key, out var s)) return s;
            float at = epoch == 0 ? -1f : (epoch - 0.5f) * hours.Over / Epochs;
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
