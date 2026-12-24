using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using UnityEngine;

// Where the fjord town's homes sound, from its own plan: `fjord-spots <file>` writes each home's fire, the tall clocks and the middle of each home's warm room, each with its height, for tools/sound/town.mjs to lay the town's sounds on.
[PlaceTool("fjord-spots")]
public static class FjordSpotsTool
{
    static float R(float v) => Mathf.Round(v * 100f) / 100f;

    static float[] P(Vector3 v) => new[] { R(v.x), R(v.y), R(v.z) };

    public static int Run(string[] args)
    {
        var heard = FjordFolk.Heard().ToList();
        float[][] Of(string what) => heard.Where(h => h.what == what).Select(h => P(h.at)).ToArray();
        var facts = new { stoves = Of(FjordFolk.Fire), clocks = Of(FjordFolk.Clock), rooms = Of(FjordFolk.Room), ways = Array.Empty<object>() };
        File.WriteAllText(args[1], JsonSerializer.Serialize(facts));
        Console.WriteLine($"{args[1]}: {facts.stoves.Length} fires, {facts.clocks.Length} clocks, {facts.rooms.Length} rooms");
        return 0;
    }
}
