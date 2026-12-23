// Experiment #1430: would the rain sound different by what it falls on near the ears, so a crew hears where they stand? Heavy rain heard on an open deck, swimming beside the boat and under a thatched roof, as the game plays it now (one rain everywhere, only dulled indoors), behind -sound-2 (the same, with drops) and with RainTrial's near layers over the -sound-2 rain, written as WAVs with their brightness, share over 2 kHz, swing and bands; the drops a second come from tools/sound/picture.py's events_per_s.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

static class Program
{
    const float Seconds = 12f, SeaVolume = 0.7f, Falling = 1f;
    static readonly (string name, string place)[] Places = { ("deck", "on the open deck"), ("water", "swimming beside the boat"), ("roof", "under a thatched roof") };

    static int Main(string[] args)
    {
        string out_ = Path.Combine(args.Length > 0 ? args[0] : "unity/Builds/sound/sounds2", "1430");
        Directory.CreateDirectory(out_);
        var deck = RainTrial.Deck.Looped();
        var cloth = RainTrial.Cloth.Looped();
        var thatch = RainTrial.Thatch.Looped();
        var water = RainTrial.Water.Looped();
        var rows = new List<Row>();
        foreach (var (name, place) in Places)
            foreach (var (label, kind) in new[] { ("Now", 0), ("-sound-2", 1), ("New", 2) })
            {
                var track = Bed(kind > 0, name == "roof");
                float bed = Heard.Rms(Bed(kind > 0, false).data);
                if (kind == 2)
                {
                    if (name == "deck") track.Loop(deck, 1.3f * bed / Heard.Rms(deck), 1f).Loop(cloth, 0.35f * bed / Heard.Rms(cloth), 1f);
                    if (name == "water") track.Loop(water, 1.1f * bed / Heard.Rms(water), 1f);
                    if (name == "roof") track.Loop(thatch, 0.8f * bed / Heard.Rms(thatch), 1f);
                }
                string file = $"rain-{name}-{label.TrimStart('-').ToLowerInvariant()}.wav";
                track.Write(Path.Combine(out_, file));
                var (shares, bright, over2k) = Heard.Bands(track.data);
                var lines = new[]
                {
                    $"middle {Heard.N(bright)} Hz; over 2 kHz {Heard.N(over2k)}%; swings {Heard.N(Heard.Swing(track.data), 1)} dB",
                    Heard.Bands(shares)
                };
                Console.WriteLine($"{file}: {string.Join(" | ", lines)}");
                rows.Add(new Row($"{label}, {place}", file, lines));
            }
        Heard.WriteSection(out_, new Section("1430", "Rain by what it falls on (#1430)", new[]
        {
            "Twelve seconds of heavy rain heard on the open deck, swimming beside the boat and under a thatched roof. Now: the game's one rain everywhere, turned down and dulled indoors. -sound-2: the rain with drops, the same everywhere. New: the -sound-2 rain far off, with what is near the ears laid over it (ticking planks and a little of the sail above; a hiss of splashes on the water; a dull drumming on the thatch overhead).",
            "Listen with eyes shut: can you tell the deck from the water from the roof? The video's rule (Amfivolia, 13:00): near a hard surface single drops stand out; over open water they melt into a hiss."
        }, rows.ToArray()));
        return 0;
    }

    static Track Bed(bool second, bool sheltered)
    {
        NewSounds.On = second;
        var light = SeaRecipes.RainPlayed.Looped();
        var heavy = SeaRecipes.TwoRains ? SeaRecipes.Rain2.Looped() : light;
        float lightLoud = SeaRecipes.RainLightLoud(Falling) * SeaVolume, heavyLoud = SeaRecipes.RainHeavyLoud(Falling) * SeaVolume;
        NewSounds.On = false;
        var track = new Track(Seconds).Loop(light, lightLoud, 1f);
        if (heavyLoud > 0f) track.Loop(heavy, heavyLoud, 1f);
        return sheltered ? track.Dulled(1f) : track;
    }
}
