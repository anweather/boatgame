using UnityEngine;

// A village's day with its weather in it (-village-weather): what the sky does over it (VillageSky), the showers and the fogs its people live through (VillageRain, VillageFog), and nobody through anybody at the end of it (NoneThrough). Made on a worker with the day; everything here is read by the second afterwards, the same on every machine.
public sealed class VillageDay
{
    public const string Flag = "-village-weather";

    public static readonly bool On = CommandLine.Has(Flag);

    public readonly VillageSky sky;
    public readonly VillageRain rain;
    public readonly VillageFog fog;
    public readonly NoneThrough ways;

    VillageDay(VillageSky sky, VillageRain rain, VillageFog fog, NoneThrough ways)
    {
        this.sky = sky;
        this.rain = rain;
        this.fog = fog;
        this.ways = ways;
    }

    public static DaySky Dry(DaySky sky)
    {
        if (sky == null) return null;
        var dry = new DaySky();
        for (int h = 0; h < dry.signs.Length; h++) dry.signs[h] = sky.signs[h] == TalkSign.Rain ? TalkSign.Calm : sky.signs[h];
        return dry;
    }

    public static VillageDay Lay(LiveVillage village, VillageSky sky, WayGround ground)
    {
        bool Storms(float from, float to) => village.Due is { } due && to > due.comes - HomeStorm.Begins - 30f && from < due.Goes + HomeStorm.BackBy;
        var rain = VillageRain.Lay(village, sky, ground, s => Storms(s.drops, s.to));
        var fog = VillageFog.Lay(village, sky, (from, to) => Storms(from, to) || sky.rain.Exists(s => s.drops < to + 30f && s.to + 60f > from));
        var ways = NoneThrough.Settle(village.life, ground, 24f * village.secondsAnHour, (from, to, by) => !sky.rain.Exists(s => from >= s.to && from + by < s.to || to < s.from + VillageRain.Within && to + by > s.from + VillageRain.Within || from < s.from && from + by > s.from + 20f), sheltered: rain.Under);
        village.WeatherLaid();
        return village.weather = new VillageDay(sky, rain, fog, ways);
    }

    public float Put(string id, float t) => rain.Put(id, t);

    public float Wet(float t) => sky.Wet(t) ? 1f : 0f;
}
