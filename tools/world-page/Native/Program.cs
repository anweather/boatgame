// The world page's questions asked without a browser, by the same code: `thin <StreamingAssets> <folder>` writes the grounds the page fetches (the valley isle, the Evening Door), and `ask <seed> <data folder> <question> ...` prints an answer, for the tests that hold the page's world to the game's and for a study over many seeds.
using System;
using System.Globalization;
using System.IO;
using System.Linq;

public static class Native
{
    public static int Main(string[] args)
    {
        if (args.Length == 3 && args[0] == "thin")
        {
            Directory.CreateDirectory(args[2]);
            File.WriteAllBytes(Path.Combine(args[2], "valley.ground"), ThinGround.Of(ValleyIsleDress.Of(IsleFileGround.Read(Path.Combine(args[1], "ValleyIsle"))).Ground, IslandPlan.ValleyHalf).Written());
            File.WriteAllBytes(Path.Combine(args[2], "door.ground"), ThinGround.Of(EveningDoorHanded.Ground(EveningDoorHanded.Read(Path.Combine(args[1], "EveningDoor"))), EveningDoorPlace.Half).Written());
            return 0;
        }
        if (args.Length < 4 || args[0] != "ask") return 2;
        foreach (var f in Directory.GetFiles(args[2])) Asked.File(Path.GetFileName(f), File.ReadAllBytes(f));
        string told = Asked.Begin(int.Parse(args[1]));
        double[] Numbers(int from) => args.Skip(from).Select(a => double.Parse(a, CultureInfo.InvariantCulture)).ToArray();
        switch (args[3])
        {
            case "world": Console.WriteLine(told); return 0;
            case "still": Console.WriteLine(Asked.Still()); return 0;
            case "creatures": Console.WriteLine(Asked.Creatures()); return 0;
            case "winds": Console.WriteLine(Asked.Winds(Numbers(4)[0])); return 0;
            case "day": Console.WriteLine(Asked.Day(Numbers(4)[0])); return 0;
            case "islands":
                foreach (double key in Numbers(4))
                {
                    Console.WriteLine(Asked.Island((int)key, 0, IslePicture.Most));
                    var heights = Asked.Heights();
                    uint sum = 2166136261;
                    foreach (byte b in heights) sum = unchecked((sum ^ b) * 16777619);
                    Console.WriteLine($"{{\"heights\":{sum}}}");
                }
                return 0;
            case "rockfall":
                foreach (double key in Numbers(4)) Console.WriteLine(Asked.Rockfall((int)key));
                return 0;
            case "passage":
                var all = Numbers(4);
                var points = all.Skip(2).ToArray();
                foreach (int key in Asked.Wants(points))
                {
                    Asked.Island(key, 0, IslePicture.Most);
                    var made = Asked.Made;
                    Asked.Ground(key, made.reach, made.n, made.HeightBytes());
                }
                Console.WriteLine(Asked.Passage(points, (int)all[0], all[1]));
                return 0;
        }
        return 2;
    }
}
