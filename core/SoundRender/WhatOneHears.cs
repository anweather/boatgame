using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

// The voices of what was new and silent, to listen to (HereRecipes, HeardHere), and how far each is heard by day and by night against the place's own sounds (HeardLevels, HearingPlaces). Run by soundrender heard <folder>; with levels, only the table (levels.tsv), else the page's sounds and scenes (HeardScenes).
public static class WhatOneHears
{
    public readonly struct Wanted
    {
        public readonly string name;
        public readonly HearingPlace day, night;
        public readonly float least, most;

        public Wanted(string name, HearingPlace day, HearingPlace night, float least, float most)
        {
            this.name = name;
            this.day = day;
            this.night = night;
            this.least = least;
            this.most = most;
        }
    }

    public static readonly Wanted[] All =
    {
        new(HeardHere.Tread, HearingPlace.JungleDay, HearingPlace.JungleDusk, 190f, 330f),
        new(HeardHere.Pool, HearingPlace.JungleDay, HearingPlace.JungleDusk, 4f, 16f),
        new(HeardHere.Ferns, HearingPlace.JungleDay, HearingPlace.JungleDusk, 18f, 60f),
        new(HeardHere.SealBreath, HearingPlace.SeaDay, HearingPlace.SeaNight, 25f, 90f),
        new(HeardHere.SealMoan, HearingPlace.SeaDay, HearingPlace.SeaNight, 180f, 420f),
        new(HeardHere.SeaLionBark, HearingPlace.SeaDay, HearingPlace.SeaNight, 200f, 560f),
        new(HeardHere.Canoe, HearingPlace.SeaDay, HearingPlace.SeaNight, 60f, 230f),
        new(HeardHere.CaskBumps, HearingPlace.SeaDay, HearingPlace.SeaNight, 10f, 45f),
        new(HeardHere.CaskRolls, HearingPlace.SeaDay, HearingPlace.SeaNight, 8f, 40f),
        new(HeardHere.Mast, HearingPlace.SeaDay, HearingPlace.SeaNight, 130f, 420f),
        new(HeardHere.RockSurf, HearingPlace.SeaDay, HearingPlace.SeaNight, 220f, 900f),
        new(HeardHere.RockBird, HearingPlace.SeaDay, HearingPlace.SeaNight, 250f, 640f),
        new(HeardHere.FisherCalls, HearingPlace.SeaDay, HearingPlace.SeaNight, 120f, 420f),
        new(HeardHere.RoofLifts, HearingPlace.HillLull, HearingPlace.Hill, 130f, 520f),
        new(HeardHere.RoofTears, HearingPlace.HillLull, HearingPlace.Hill, 200f, 640f),
        new(HeardHere.HouseFalls, HearingPlace.HillLull, HearingPlace.Hill, 250f, 760f),
        new(HeardHere.Drips, HearingPlace.MorningLater, HearingPlace.Morning, 6f, 26f),
        new(HeardHere.Settles, HearingPlace.MorningLater, HearingPlace.Morning, 25f, 90f),
        new(HeardHere.Plank, HearingPlace.BeachDay, HearingPlace.BeachNight, 15f, 70f),
        new(HeardHere.Shallows, HearingPlace.HomeDay, HearingPlace.HomeNight, 12f, 60f),
        new(HeardHere.Asleep, HearingPlace.DeckDay, HearingPlace.DeckNight, 1.2f, 7f),
        new(HeardHere.Cable, HearingPlace.DeckDay, HearingPlace.DeckNight, 12f, 80f),
        new(HeardHere.Mallet, HearingPlace.HomeDay, HearingPlace.HomeNight, 110f, 360f),
        new(HeardHere.OneCoin, HearingPlace.SquareDay, HearingPlace.SquareNight, 2.5f, 14f),
        new(HeardHere.FewCoins, HearingPlace.SquareDay, HearingPlace.SquareNight, 3f, 16f),
        new(HeardHere.Frog, HearingPlace.BankDay, HearingPlace.BankNight, 25f, 120f),
    };

    public static int Render(string folder, bool levels, bool second)
    {
        NewSounds.On = second;
        Directory.CreateDirectory(folder);
        if (levels) Levels(folder);
        else HeardScenes.Write(folder);
        return 0;
    }

    static string Say(float v, string how = "0.0") => v.ToString(how, CultureInfo.InvariantCulture);

    static void Levels(string folder)
    {
        var places = All.SelectMany(w => new[] { w.day, w.night }).Append(HearingPlace.BirdsDay).Append(HearingPlace.BirdsNight).Distinct().ToArray();
        var beds = places.AsParallel().ToDictionary(p => p, p => HeardLevels.Usual(p.Bed(18f).data));
        var rows = All.AsParallel().AsOrdered().Select(w =>
        {
            var takes = HereRecipes.TakesOf(w.name).Select(t => HeardLevels.Loudest(t.Once())).ToArray();
            var way = HeardHere.Of(w.name);
            var sound = new float[HeardLevels.Bands.Length];
            for (int b = 0; b < sound.Length; b++) sound[b] = takes.Average(t => t[b]);
            float Gain(float d) => HeardHere.Heard(w.name, d);
            float day = HeardLevels.HeardTo(sound, Gain, beds[w.day]), night = HeardLevels.HeardTo(sound, Gain, beds[w.night]);
            var near = HeardLevels.Over(sound, Gain(way.near), beds[w.day]);
            string says = day < w.least && night < w.least ? "TOO SOFT" : day < w.least ? "soft by day" : night > w.most ? "too far" : "as wanted";
            return string.Join("\t", w.name, Say(way.near), Say(day, "0"), Say(night, "0"), Say(w.least, "0"), Say(w.most, "0"), Say(near.over), Say(near.hz, "0"), says);
        }).ToList();
        rows.Insert(0, "sound\tfull within, m\theard to by day, m\theard to by night, m\twanted from\twanted to\tover the rest close by, dB\tat, Hz\t");
        foreach (var (bed, hour) in new[] { (HearingPlace.BirdsDay, 12f), (HearingPlace.BirdsNight, 0f) })
        {
            var bands = HeardLevels.Usual(HereRecipes.Rookery.Looped());
            float Gain(float d) => BirdsMurmur.Now(hour, null, 0.0, 0f) * WhaleHeard.Fall(d, BirdsMurmur.Near, BirdsMurmur.Far);
            var on = HeardLevels.Over(bands, Gain(100f), beds[bed]);
            rows.Add(string.Join("\t", "the murmur of the birds, " + bed.name, Say(BirdsMurmur.Near), Say(HeardLevels.HeardTo(bands, Gain, beds[bed]), "0"), "", "600", "1500", Say(on.over), Say(on.hz, "0"), ""));
        }
        File.WriteAllLines(Path.Combine(folder, NewSounds.On ? "levels-second.tsv" : "levels.tsv"), rows);
        Console.WriteLine(string.Join("\n", rows));
    }
}
