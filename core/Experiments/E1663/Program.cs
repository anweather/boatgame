using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

// Experiment #1663: from every place on the ship, the raft and the shore, how far a voice is over the weather on a still day, a fair day and in a great storm, as it is and with a voice that carries along a deck; the horn; the raised arm; mates who pass the word on; and the deck drawn by where the wheel and the bow are heard. Run with a folder to write in.
public static class Program
{
    static readonly (string name, Vector3 feet)[] Ship =
    {
        ("wheel", ShipPlan.Helm), ("chart table", ShipPlan.Navigator), ("stern room", new Vector3(0f, ShipPlan.MainDeck, -11f)),
        ("waist", new Vector3(0.6f, ShipPlan.MainDeck, 0.75f)), ("main shrouds, the lead", ShipPlan.Ladders[0].stand),
        ("crow's nest", new Vector3(0f, ShipPlan.NestFloor, 0.75f)), ("oars, below", ShipPlan.RowingPlaces[0]), ("cabin", new Vector3(0f, ShipPlan.MainDeck, 10.6f)),
        ("bow", new Vector3(0f, ShipPlan.ForeDeck, 12.2f)),
    };

    static readonly (string name, float metres)[] Beyond =
    {
        ("raft: tiller to the oar place", 1.9f), ("raft: tiller to the bow", 4.6f), ("two rafts 5 m apart", 5f), ("two rafts 15 m apart", 15f), ("two rafts 30 m apart", 30f), ("two rafts 60 m apart", 60f),
        ("deck to a swimmer 10 m off", 10f), ("deck to a swimmer 25 m off", 25f), ("beach to a boat 20 m off", 20f), ("beach to a boat 40 m off", 40f), ("beach to a boat 100 m off", 100f), ("beach to a boat 200 m off", 200f),
    };

    public static void Main(string[] args)
    {
        string folder = args.Length > 0 ? args[0] : "e1663";
        Directory.CreateDirectory(folder);
        using var file = new StreamWriter(Path.Combine(folder, "measure.txt")) { NewLine = "\n" };
        void Say(string s) { Console.WriteLine(s); file.WriteLine(s); }

        Say("A voice over the weather in dB (under 0 it is lost), still / fair / storm; -- cannot be heard at any wind. The weather: " + string.Join(", ", Hearing.Winds.Select(w => $"{w.name} {w.db:0.0} dB")));
        for (int wind = 0; wind < 3; wind++)
            Say($"  heard to, {Hearing.Winds[wind].name}: a voice {Hearing.Furthest(d => DeckVoice.HeardDb(DeckVoice.Far, d), wind):0.0} m, along a deck {Hearing.Furthest(d => DeckVoice.HeardDb(DeckVoice.AlongADeck, d), wind):0.0} m, the horn {Hearing.Furthest(Hearing.Horn, wind):0} m");
        foreach (bool on in new[] { false, true })
        {
            Say("");
            Say($"On the ship, {(on ? "a voice carrying to 40 m along the open deck" : "as it is")}: every place to every other");
            for (int i = 0; i < Ship.Length; i++)
                for (int k = i + 1; k < Ship.Length; k++)
                {
                    float d = (Ship[i].feet - Ship[k].feet).magnitude;
                    float far = Reach(on, Ship[i].feet, Ship[k].feet);
                    if (on && far == DeckVoice.Far) continue;
                    Say($"  {Ship[i].name,-22} {Ship[k].name,-22} {d,5:0.0} m  {Row(far, d)}");
                }
        }
        Say("");
        Say("Beyond the ship (the same on and off)              voice                 the horn");
        foreach (var (name, d) in Beyond) Say($"  {name,-32} {d,5:0.0} m  {Row(DeckVoice.Far, d)}   {string.Join(" / ", Hearing.Winds.Select(w => Db(Hearing.Horn(d) - w.db)))}");

        var wheel = Ship[0].feet;
        var bow = Ship[^1].feet;
        float whole = (wheel - bow).magnitude;
        Say("");
        Say($"The bow to the wheel, {whole:0.0} m, by how far a voice fades out");
        foreach (float far in new[] { 26f, 30f, 32f, 34f, 36f, 38f, 40f, 45f, 50f, 60f }) Say($"  {far:0} m: {Row(far, whole)}   at 12 m in a storm {Db(Hearing.Over(far, 12f, 2))}, heard in a storm to {Hearing.Furthest(d => DeckVoice.HeardDb(far, d), 2):0.0} m");
        Say($"The horn kept in the bow: {string.Join(" / ", Hearing.Winds.Select(w => Db(Hearing.Horn(whole) - w.db)))}; a speaking tube (a voice as if at its mouth, 1 m): {Row(DeckVoice.Far, 1f)}");
        for (int mates = 1; mates <= 5; mates++) Say($"  {mates} passing it on, {whole / (mates + 1):0.0} m each: {Row(DeckVoice.Far, whole / (mates + 1))}");

        Say("");
        Say("Seen from the wheel, the share of the bow's width (3.2 m) a sailor may stand at and be seen, and the arm on the screen");
        foreach (var (what, sail) in new[] { ("sails furled", 0f), ("half sail", 0.5f), ("full sail", 1f) })
            Say($"  {what,-12}: the head {100f * Hearing.InSightFrom(ShipPlan.HelmEye, bow, ShipPlan.Eye, sail):0}%, a raised hand {100f * Hearing.InSightFrom(ShipPlan.HelmEye, bow, 2.1f, sail):0}%; from the wheel deck's side rail (2.4 m out) the raised hand {100f * Hearing.InSightFrom(ShipPlan.HelmEye + Vector3.right * 2.4f, bow, 2.1f, sail):0}%");
        Say($"  a raised arm at {whole:0} m is {Hearing.Arm / whole / Hearing.Pixel:0} pixels tall of 1080, at 12 m {Hearing.Arm / 12f / Hearing.Pixel:0}");
        Sheet(Path.Combine(folder, "deck.png"));
    }

    static float Reach(bool on, Vector3 a, Vector3 b) => DeckVoice.Reach(on, true, DeckVoice.InTheOpen(a) && DeckVoice.InTheOpen(b));

    static string Db(float db) => float.IsNegativeInfinity(db) ? "   --" : $"{db,5:+0;-0;0}";

    static string Row(float far, float d) => string.Join(" / ", Enumerable.Range(0, 3).Select(w => Db(Hearing.Over(far, d, w))));

    static void Sheet(string path)
    {
        const float metre = 42f;
        const int high = 330, left = 60, top = 40;
        var png = new Png(left * 2 + (int)(ShipPlan.Length * metre), top + high * 4 + 60);
        for (int y = 0; y < png.height; y++) for (int x = 0; x < png.width; x++) png.Set(x, y, 245, 240, 226);
        var panels = new[] { ("A call from the bow, as it is", Ship[^1].feet, false), ("A call from the bow, carrying along the deck", Ship[^1].feet, true), ("A call from the wheel, as it is", Ship[0].feet, false), ("A call from the wheel, carrying along the deck", Ship[0].feet, true) };
        for (int n = 0; n < panels.Length; n++)
        {
            var (title, from, on) = panels[n];
            int y0 = top + n * high, mid = y0 + 170;
            Font.Write(png, left, y0, title, 4, 40, 35, 30);
            for (int px = 0; px < ShipPlan.Length * metre; px++)
                for (int py = -130; py <= 130; py++)
                {
                    float z = ShipPlan.Stern + px / metre, x = py / metre, half = HullPlan.HalfWidth(ShipPlan.Lines, z);
                    if (Mathf.Abs(x) > half) continue;
                    float deck = z < ShipPlan.Break ? ShipPlan.WheelDeck : z > ShipPlan.Forecastle ? ShipPlan.ForeDeck : ShipPlan.MainDeck;
                    var at = new Vector3(x, deck, z);
                    float d = (at - from).magnitude, far = Reach(on, from, at);
                    var col = Hearing.Over(far, d, 2) > 0f ? new Vector3(70, 120, 90) : Hearing.Over(far, d, 1) > 0f ? new Vector3(150, 190, 130) : Hearing.Over(far, d, 0) > 0f ? new Vector3(226, 206, 130) : new Vector3(200, 120, 100);
                    if (Mathf.Abs(z - ShipPlan.Break) < 0.04f || Mathf.Abs(z - ShipPlan.Forecastle) < 0.04f || Mathf.Abs(x) > half - 0.08f) col = new Vector3(70, 60, 50);
                    foreach (var m in ShipPlan.Masts) if (new Vector2(x, z - m.z).magnitude < m.diameter * 0.5f) col = new Vector3(70, 60, 50);
                    png.Set(left + px, mid + py, (byte)col.x, (byte)col.y, (byte)col.z);
                }
            foreach (var (name, feet) in Ship.Where(p => DeckVoice.InTheOpen(p.feet) && p.name != "crow's nest"))
            {
                int cx = left + (int)((feet.z - ShipPlan.Stern) * metre), cy = mid + (int)(feet.x * metre);
                int r = feet == from ? 9 : 5;
                for (int y = -r; y <= r; y++) for (int x = -r; x <= r; x++) if (x * x + y * y <= r * r) png.Set(cx + x, cy + y, (byte)(feet == from ? 210 : 30), 40, 30);
            }
        }
        int ky = top + high * 4 + 10, kx = left;
        foreach (var (said, r, g, b) in new[] { ("even in a great storm", 70, 120, 90), ("on a fair day", 150, 190, 130), ("on a still day only", 226, 206, 130), ("never", 200, 120, 100) })
        {
            for (int y = 0; y < 20; y++) for (int x = 0; x < 20; x++) png.Set(kx + x, ky + y, (byte)r, (byte)g, (byte)b);
            Font.Write(png, kx + 28, ky + 3, said, 3, 40, 35, 30);
            kx += 60 + said.Length * 12;
        }
        png.Save(path);
    }
}
