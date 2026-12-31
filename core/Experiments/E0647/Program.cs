using System;
using System.Diagnostics;
using System.Linq;
using UnityEngine;

// The light in the home village's rooms and in the ship's hold (brief 647): how long it takes to work out, and whether two worlds have the same rooms. dotnet run --project core/Experiments/E0647 -c Release -- time <world> ...; -- light unity/Assets/Resources/ShipLight lays the light of the ship as she is new, which every game has the same
static class Program
{
    static int Main(string[] args)
    {
        if (args[0] == "light")
        {
            byte[] light = ShipMadeDark.Write();
            System.IO.Directory.CreateDirectory(args[1]);
            System.IO.File.WriteAllBytes(System.IO.Path.Combine(args[1], ShipMadeDark.File + ".bytes"), light);
            Console.WriteLine($"{light.Length} bytes");
            return 0;
        }
        HomeVillageLaid.Made = true;
        HomeVillageLaid.Fill();
        var again = new System.Collections.Generic.List<DarkAsk>();
        foreach (int seed in args.Skip(1).Select(int.Parse).DefaultIfEmpty(1))
        {
            var plan = HomeVillageLaid.PlanOf(IslandPlan.Home(seed));
            var huts = HomeVillageRooms.Huts(plan);
            var rooms = HomeVillageRooms.Rooms(plan);
            var (at, size, door, fire) = (new Vector4[16], new Vector4[16], new Vector4[16], new Vector4[16]);
            int n = VillageLights.Rooms(huts, rooms, at, size, door, fire);
            Console.WriteLine($"world {seed}: {huts.Count} huts, {rooms.Count} long houses, {n} rooms");
            for (int i = 0; i < n; i++)
            {
                Vector3 to = (Vector3)door[i] - (Vector3)at[i];
                double turn = Math.Atan2(size[i].w, at[i].w) * Mathf.Rad2Deg;
                string said = $"  {i}: half {size[i].x:0.000} by {size[i].z:0.000}, high {size[i].y:0.000}, turned {turn:0.00}, door {to.x:0.000} {to.z:0.000}";
                if (args[0] == "time")
                {
                    double clock = Now;
                    double cpu = Process.GetCurrentProcess().TotalProcessorTime.TotalMilliseconds;
                    var box = DarkRoom.Box(at[i], size[i], new[] { new DarkOpening { at = door[i], wide = HutPlan.DoorWide, high = HutPlan.DoorHigh } });
                    said += $": {Since(clock)} ms, {Process.GetCurrentProcess().TotalProcessorTime.TotalMilliseconds - cpu:0} ms of work, {box.Count} cells, {LaidKept.Packed(box.Cells()).Length / 1024} KB";
                }
                Console.WriteLine(said);
                if (args[0] == "time") again.Add(VillageLights.Dark(at[i], size[i], door[i]));
            }
        }
        if (args[0] != "time") return 0;
        again.Add(ShipMadeDark.Asked(ShipStory.Asked(new[] { ShipMade.Flag, ShipStory.LivedIn }).Dress()));
        string folder = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "e0647-" + Guid.NewGuid().ToString("N"));
        RockKept.Folder = folder;
        WorkKept.CodeFrom(() => "e0647");
        foreach (bool first in new[] { true, false })
        {
            double clock = Now;
            double cpu = Process.GetCurrentProcess().TotalProcessorTime.TotalMilliseconds;
            foreach (var ask in again) LightKept.Of(ask);
            var files = new System.IO.DirectoryInfo(folder).GetFiles();
            Console.WriteLine($"{(first ? "the first time" : "from the disk")}: {again.Count} places, {Since(clock)} ms, {Process.GetCurrentProcess().TotalProcessorTime.TotalMilliseconds - cpu:0} ms of work, {files.Length} files, {files.Sum(f => f.Length)} bytes");
        }
        byte[] shipped = ShipMadeDark.Write();
        double read = Now;
        ShipMadeDark.Box(ShipMadeDark.New, shipped);
        Console.WriteLine($"the ship as new, from the game's own files: {Since(read)} ms, {shipped.Length} bytes");
        System.IO.Directory.Delete(folder, true);
        foreach (var story in new[] { new ShipStory(), ShipStory.Asked(new[] { ShipMade.Flag, ShipStory.LivedIn }), ShipStory.Asked(new[] { ShipMade.Flag, ShipStory.TheLastNight }) })
        {
            double clock = Now;
            double cpu = Process.GetCurrentProcess().TotalProcessorTime.TotalMilliseconds;
            var place = ShipMadeDark.Place(story.Dress());
            long shapes = Since(clock);
            var box = ShipMadeDark.Laid(story.Dress());
            Console.WriteLine($"ship {story.Age}: shapes {shapes} ms, {place.tris.Length / 3} triangles, light {Since(clock) - shapes} ms, {Process.GetCurrentProcess().TotalProcessorTime.TotalMilliseconds - cpu:0} ms of work, {box.Count} cells, {LaidKept.Packed(box.Cells()).Length / 1024} KB");
        }
        return 0;
    }

    static double Now => Stopwatch.GetTimestamp() / (double)Stopwatch.Frequency;

    static long Since(double from) => (long)((Now - from) * 1000.0);
}
