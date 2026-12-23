using System.Collections.Generic;
using System.Globalization;
using System.Text;
using UnityEngine;

// The home village by ear (-village-weather, -town-sound), the way the town in the caps is heard (TownHearing): what sounds in it, where, at which hours and how far, laid at its own places on whatever island it stands, written as the town's own plain list; and its houses as rooms, so talk behind a wall is a mutter. The loom, a mallet at the boats, children, the birds at five, crickets, water under the dock, drips off the roofs in the wet. The fire itself is the game's own (WorldSound), hushed under its lid. Level holds all of it under the sea on its own beach. Plain, built in the core.
public static class HomeVillageHeard
{
    public const string Town = "home-village";
    public const float Level = 0.62f, EarHigh = 1.4f;

    static string N(float v) => v.ToString("0.###", CultureInfo.InvariantCulture);

    static string At(HomeVillagePlan plan, float up, params (float u, float v)[] places)
    {
        var said = new List<string>();
        foreach (var (u, v) in places)
        {
            var p = plan.site.At(u, v);
            said.Add($"[{N(p.x)},{N(Mathf.Max(0f, HomeVillageAlive.Ground(plan, p)) + up)},{N(p.y)}]");
        }
        return "[" + string.Join(",", said) + "]";
    }

    static string Hours(params (float hour, float share)[] all) => "[" + string.Join(",", System.Array.ConvertAll(all, h => $"[{N(h.hour)},{N(h.share)}]")) + "]";

    public static string Written(HomeVillagePlan plan)
    {
        var s = new StringBuilder();
        s.Append("{\"town\":\"").Append(Town).Append("\",\"seed\":").Append(plan.site.seed * 31 + 149).Append(",\"clips\":{");
        s.Append("\"crickets\":{\"file\":\"crickets.mp3\",\"loop\":[0.15,16]},\"dawn\":{\"file\":\"dawn.mp3\",\"loop\":[0.15,24]},");
        s.Append("\"quay\":{\"file\":\"quay.mp3\",\"loop\":[0.15,24]},\"brook\":{\"file\":\"brook.mp3\",\"loop\":[0.15,20]},\"loom\":{\"file\":\"loom.mp3\",\"takes\":").Append(Takes(10, 0.7f, 0.62f)).Append("},");
        s.Append("\"adze\":{\"file\":\"adze.mp3\",\"takes\":").Append(Takes(12, 0.52f, 0.36f)).Append("},\"drops\":{\"file\":\"drops.mp3\",\"takes\":").Append(Takes(10, 0.5f, 0.34f)).Append("},");
        s.Append("\"voices\":{\"file\":\"voices.mp3\",\"takes\":[[0.08,1.4807],[1.7207,0.6268],[2.5075,1.5219],[4.1894,1.366],[5.7154,1.0178],[6.8932,2.0454],[9.0986,1.6745],[10.9332,1.0578],[12.1509,1.3227],[13.6336,2.062],[15.8556,0.8053],[16.8209,1.6296]]},");
        s.Append("\"children\":{\"file\":\"children.mp3\",\"takes\":[[0.08,0.2564],[0.4964,0.7792],[1.4356,1.0161],[2.6117,0.5148],[3.2865,0.6896],[4.1361,0.7345],[5.0306,0.8111],[6.0017,0.5966],[6.7583,0.6896],[7.6079,0.8443]]}},\"sounds\":[");
        var all = new List<string>();
        void Sound(string name, string clip, string at, float near, float far, float level, string hours, string more = "") =>
            all.Add($"{{\"name\":\"{name}\",\"clip\":\"{clip}\",\"at\":{at},\"near\":{N(near)},\"far\":{N(far)},\"level\":{N(level * Level)}{(hours == null ? "" : ",\"hours\":" + hours)}{more}}}");
        Sound("talk round the fire", "voices", At(plan, 0.9f, (2.2f, 2.2f), (-2.2f, 2.2f), (1.6f, -1.6f), (-2.1f, -2f), (5.2f, 0f)), 1.8f, 40f, 0.55f, Hours((11.8f, 0f), (12.3f, 0.35f), (13.4f, 0f), (17.8f, 0f), (18.4f, 0.8f), (19.6f, 0.7f), (20.6f, 0f)), ",\"every\":5.5,\"loose\":0.7,\"pitch\":[0.9,1.12],\"wet\":[1,0]");
        var inside = new List<(float, float)>();
        foreach (var h in plan.huts)
            if (h.household.People > 0)
            {
                var l = plan.site.Local(h.at);
                inside.Add((l.x, l.y));
            }
        Sound("talk behind a wall", "voices", At(plan, 0.9f, inside.ToArray()), 1.4f, 20f, 0.6f, Hours((5f, 0f), (5.7f, 0.45f), (7f, 0f), (19.6f, 0f), (20.4f, 0.8f), (22f, 0.3f), (23f, 0f)), ",\"every\":7,\"loose\":0.8,\"pitch\":[0.88,1.1]");
        Sound("talk under the roofs in the rain", "voices", At(plan, 0.9f, inside.ToArray()), 1.4f, 20f, 0.6f, null, ",\"every\":6,\"loose\":0.8,\"pitch\":[0.88,1.14],\"wet\":[0,0.6]");
        Sound("the loom", "loom", At(plan, 1f, (0.1f, -6.6f)), 1.6f, 34f, 0.5f, Hours((7f, 0f), (7.6f, 1f), (11.2f, 1f), (11.6f, 0f), (13f, 0f), (13.5f, 1f), (16.8f, 1f), (17.2f, 0f)), ",\"every\":1.7,\"loose\":0.12,\"bout\":[21,8],\"pitch\":[0.97,1.04]");
        Sound("a mallet at the boats", "adze", At(plan, 0.8f, (12.7f, 45.2f), (22.8f, 33.6f)), 2.5f, 95f, 0.42f, Hours((7f, 0f), (7.4f, 1f), (11.4f, 1f), (11.8f, 0f), (13f, 0f), (13.4f, 1f), (16.9f, 1f), (17.3f, 0f)), ",\"every\":0.85,\"loose\":0.25,\"bout\":[8,15],\"wet\":[1,0.3]");
        Sound("children at the swing", "children", At(plan, 0.8f, (-13f, -12.3f), (17.6f, 7.4f), (-26.5f, 14f)), 2.5f, 60f, 0.4f, Hours((7.8f, 0f), (8.3f, 0.5f), (11.5f, 0.4f), (12f, 0f), (13f, 0.4f), (16.6f, 0.5f), (17.4f, 0f)), ",\"every\":6,\"loose\":0.9,\"pitch\":[0.95,1.1]");
        Sound("the birds at five", "dawn", At(plan, 6f, (-14f, -18f), (17f, -14f), (2f, -31f)), 9f, 120f, 0.55f, Hours((4.3f, 0f), (4.9f, 0.7f), (5.3f, 1f), (5.9f, 0.6f), (6.9f, 0f)));
        Sound("crickets", "crickets", At(plan, 0.2f, (-20f, -14f), (13f, -27f), (27f, 4f), (-29f, 5f)), 5f, 70f, 0.5f, Hours((18.2f, 0f), (19.1f, 0.8f), (21f, 1f), (3.6f, 0.7f), (4.6f, 0f)), ",\"wet\":[1,0]");
        Sound("the spring", "brook", At(plan, 0.1f, (0.5f, -15.2f)), 1.5f, 22f, 0.3f, null);
        Sound("water under the dock", "quay", At(plan, 0f, (0f, 45f)), 5f, 30f, 0.3f, null);
        var eaves = new List<(float, float)>();
        foreach (var h in plan.huts)
        {
            var l = plan.site.Local(h.DoorOut);
            eaves.Add((l.x, l.y));
        }
        Sound("drips off the roofs", "drops", At(plan, 0.05f, eaves.ToArray()), 1f, 15f, 0.55f, null, ",\"every\":1.4,\"loose\":0.9,\"pitch\":[0.8,1.3],\"wet\":[0,1]");
        return s.Append(string.Join(",", all)).Append("]}").ToString();
    }

    static string Takes(int many, float every, float lasts)
    {
        var all = new List<string>();
        for (int k = 0; k < many; k++) all.Add($"[{N(0.08f + every * k)},{N(lasts)}]");
        return "[" + string.Join(",", all) + "]";
    }

    public static TownHeard Of(HomeVillagePlan plan)
    {
        var heard = new TownHeard { town = Town, corner = Vector3.zero, list = Written(plan) };
        foreach (var h in plan.huts)
        {
            if (h.form == HomeForm.Shed) continue;
            var room = new TownHeard.Room { at = new Vector3(h.at.x, h.floor, h.at.y), size = h.Round ? new Vector3(h.Radius * 0.89f, h.wall, h.Radius * 0.89f) : new Vector3(h.wide * 0.5f, h.wall, h.deep * 0.5f), turn = h.doorTo };
            room.doors.Add(new Vector3(h.Door.x, h.floor + 1f, h.Door.y));
            heard.rooms.Add(room);
        }
        foreach (var r in HomeVillageRoofs.Of(plan)) heard.canopies.Add(new Vector4(r.at.x, r.at.y, r.at.z, r.reach));
        return heard;
    }
}
