// Coins and home's stall drawn from the core for home-board (#1561, #1562): open palms holding a few sums as an eye above them at arm's length sees them, and the stall's face as one standing at it sees it: what is for sale on the counter with its price in coins before it, and three flax on the trading mat with the coins that answer them. The hand, the counter and the things on it are stand-ins; the coins and every number are the game's own.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;

public static class CoinsAndStallSheets
{
    const int Wide = 420, High = 420, Gap = 6;
    const float CounterUp = 0.85f, PlacePitch = 0.62f;

    static readonly int[] Held = { 7, 45, 230, 999 };
    static readonly Color Skin = new(0.36f, 0.4f, 0.42f);

    public static void Palms(string path)
    {
        var sheet = new Picture((Wide + Gap) * Held.Length + Gap, High + Gap * 2);
        for (int k = 0; k < Held.Length; k++)
        {
            var raster = new KitRaster(Wide, High, 3);
            raster.LookWithFocal(new Vector3(0f, 0.46f, -0.36f), new Vector3(0f, 0f, 0.012f), 1080f * 0.5f / Mathf.Tan(30f * Mathf.Deg2Rad) * 1.5f);
            raster.Quad(new Vector3(-2f, -0.4f, -2f), new Vector3(2f, -0.4f, -2f), new Vector3(2f, -0.4f, 2f), new Vector3(-2f, -0.4f, 2f), new Color(0.72f, 0.64f, 0.48f), 1);
            raster.Box(new Vector3(-0.052f, -0.03f, -0.055f), new Vector3(0.052f, 0f, 0.05f), Skin, 2);
            for (int f = 0; f < 4; f++) raster.Box(new Vector3(-0.05f + f * 0.026f, -0.024f, 0.052f), new Vector3(-0.028f + f * 0.026f, -0.004f, 0.118f - 0.012f * Mathf.Abs(f - 1.5f)), Skin, 3 + f);
            raster.Box(new Vector3(-0.083f, -0.024f, -0.03f), new Vector3(-0.054f, -0.004f, 0.03f), Skin, 7);
            Lay(raster, Held[k], Vector3.zero, 8);
            raster.Into(sheet, Gap + k * (Wide + Gap), Gap, 1);
        }
        sheet.Save(path);
    }

    static int Lay(KitRaster raster, int sum, Vector3 at, int id)
    {
        foreach (var d in new CoinsLaid(sum).discs) raster.Draw(new BuiltParts.Part(d.part.kind, d.part.look, d.part.shape, d.part.at + at, d.part.size, d.part.turn, d.part.owner), AskToken.ColourOf(d.metal), id++);
        return id;
    }

    public static void Stall(int seed, HomeSea sea, string folder)
    {
        var text = new StringBuilder($"# Home's stall, seed {seed}\n\n| day | for sale, one of each | 3 flax on the mat | 12 flax | 1 resin |\n|---|---|---|---|---|\n");
        var asks = new CrewAsks(seed, sea);
        for (int day = 0; day < 12; day++)
        {
            double now = (day + 0.05) * asks.pace.DaySeconds;
            asks.Advance(now);
            string Answer(string good, int count)
            {
                for (int k = 0; k < count; k++) asks.stall.Lay(k, good, now);
                var answers = asks.stall.Answers(now);
                for (int k = 0; k < count; k++) asks.stall.TakeBack(k);
                return answers.Count == 0 ? "nothing" : Coins.Say(answers[0].coins);
            }
            text.Append($"| {day} | {string.Join("; ", asks.stall.ForSale().Select(o => $"{o.good}, {Coins.Say(o.coins)}"))} | {Answer(HomePlaces.FlaxGood, 3)} | {Answer(HomePlaces.FlaxGood, 12)} | {Answer(HomePlaces.ResinGood, 1)} |\n");
            if (day == 3) Face(asks, now, Path.Combine(folder, "stall.png"));
        }
        File.WriteAllText(Path.Combine(folder, "stall.md"), text.ToString());
    }

    static void Face(CrewAsks asks, double now, string path)
    {
        var raster = new KitRaster(1280, 720, 2);
        raster.LookWithFocal(new Vector3(0.05f, 1.62f, -2.1f), new Vector3(0.05f, 0.47f, -0.3f), 1000f);
        raster.Quad(new Vector3(-6f, 0f, -3f), new Vector3(6f, 0f, -3f), new Vector3(6f, 0f, 6f), new Vector3(-6f, 0f, 6f), new Color(0.76f, 0.69f, 0.53f), 1);
        raster.Box(new Vector3(-1.05f, CounterUp - 0.05f, -0.32f), new Vector3(1.05f, CounterUp, 0.36f), KitPalette.SwatchOf(KitLook.WornPlank).colour, 2);
        foreach (float x in new[] { -0.98f, 0.92f }) raster.Box(new Vector3(x, 0f, -0.05f), new Vector3(x + 0.08f, CounterUp - 0.05f, 0.05f), KitPalette.SwatchOf(KitLook.Log).colour, 3);
        int id = 4;
        var sale = asks.stall.ForSale();
        for (int k = 0; k < sale.Count; k++)
        {
            var at = new Vector3(-0.6f + k * PlacePitch, CounterUp, 0.1f);
            id = Thing(raster, sale[k].good, at, id);
            id = Lay(raster, sale[k].coins, at + new Vector3(0f, 0f, -0.3f), id);
        }
        const float MatUp = 0.02f, MatOut = -0.7f;
        raster.Box(new Vector3(0.0f, 0f, MatOut - 0.25f), new Vector3(1.15f, MatUp, MatOut + 0.25f), KitPalette.SwatchOf(KitLook.Mat).colour, id++);
        for (int k = 0; k < 3; k++)
        {
            asks.stall.Lay(k, HomePlaces.FlaxGood, now);
            id = Thing(raster, HomePlaces.FlaxGood, new Vector3(0.18f + k * 0.17f, MatUp, MatOut), id);
        }
        Lay(raster, asks.stall.Answers(now)[0].coins, new Vector3(0.88f, MatUp, MatOut - 0.05f), id);
        for (int k = 0; k < 3; k++) asks.stall.TakeBack(k);
        raster.Picture().Save(path);
    }

    static int Thing(KitRaster raster, string good, Vector3 at, int id)
    {
        void Part(KitLook look, BuiltParts.Shape shape, Vector3 off, Vector3 size, Quaternion turn) => raster.Draw(new BuiltParts.Part(BuiltParts.Kind.Collar, look, shape, at + off, size, turn, "stall"), KitPalette.SwatchOf(look).colour, id++);
        var across = Quaternion.Euler(0f, 90f, 0f);
        switch (good)
        {
            case HomeStall.Sail:
                Part(KitLook.Cloth, BuiltParts.Shape.Round, new Vector3(0f, 0.08f, 0f), new Vector3(0.16f, 0.16f, 0.56f), across);
                foreach (float x in new[] { -0.17f, 0.17f }) Part(KitLook.Rope, BuiltParts.Shape.Round, new Vector3(x, 0.08f, 0f), new Vector3(0.175f, 0.175f, 0.025f), across);
                break;
            case HomePlaces.CoconutGood:
                Part(KitLook.Log, BuiltParts.Shape.Cask, new Vector3(0f, 0.08f, 0f), new Vector3(0.15f, 0.15f, 0.17f), Quaternion.Euler(0f, 60f, 0f));
                break;
            case HomePlaces.FishGood:
                Part(KitLook.Fish, BuiltParts.Shape.Blade, new Vector3(0f, 0.035f, 0f), new Vector3(0.12f, 0.06f, 0.4f), across);
                break;
            default:
                for (int k = -1; k <= 1; k++) Part(KitLook.Flax, BuiltParts.Shape.Blade, new Vector3(k * 0.02f, 0.03f, 0f), new Vector3(0.05f, 0.04f, 0.42f), Quaternion.Euler(0f, k * 9f, 0f));
                Part(KitLook.Rope, BuiltParts.Shape.Round, new Vector3(0f, 0.03f, 0f), new Vector3(0.1f, 0.06f, 0.03f), Quaternion.identity);
                break;
        }
        return id;
    }
}
