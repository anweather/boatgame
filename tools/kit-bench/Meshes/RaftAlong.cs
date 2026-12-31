// Whoever sails along on the crew's raft, laid on her for the bench (-somebody-comes): the game's own bodies doing what they are told (PassengerAlive), friends sitting by them or hauling them in, and whoever is met on the beach held or swung round (PassengerMeets), each in the raft's own frame, and that beach (Sand); a view says who, what, for how long, where they sit and what they see.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using UnityEngine;

public static class RaftAlong
{
    public static void Lay(JsonElement along, PersonSkins crew, Func<Vector3, Vector3> put, Quaternion turn, float water)
    {
        var alive = new PassengerAlive(FolkLaid.Rows, FolkLaid.Frames, 1);
        int k = 0;
        foreach (var a in along.EnumerateArray())
        {
            float G(string name, float o) => a.TryGetProperty(name, out var v) ? v.GetSingle() : o;
            var laid = new FolkLaid();
            float t = G("since", 4f);
            k++;
            if (a.TryGetProperty("meets", out var meets))
            {
                int who = meets.GetInt32();
                bool brings = a.TryGetProperty("brings", out _), sat = a.TryGetProperty("sat", out _);
                var kin = who == PassengerWords.Weaver ? HomeCast.Rows(FolkLaid.Rows)[HomeCast.Riramu] : who == PassengerWords.Keo ? HomeCast.Rows(FolkLaid.Rows)[HomeCast.Rar] : NearCast.Rows(FolkLaid.Rows)[NearVillageFolk.Isako];
                var both = new VillageLife(1, new List<LivePerson> { new() { index = 0, name = "waits", row = kin, frame = FolkLaid.Frames[kin.model] }, new() { index = 1, name = "came", row = alive.life.people[who].row, frame = alive.life.people[who].frame } });
                var stood = new LiveNow { seen = true, share = 1f, act = PersonActs.Of(sat ? "plaiting a basket, on the ground" : "listening, standing"), at = new Vector3(G("x", 0f), SandAt(G("x", 0f), G("z", 0f)), G("z", 0f)), turn = G("turn", 0f) };
                var from = stood.at + Quaternion.Euler(0f, stood.turn, 0f) * Vector3.forward * PassengerAlive.Beside;
                from.y = SandAt(from.x, from.z);
                laid.Lay(both, 0f, new[] { t }, stood.at, _ => false, (p, at) =>
                {
                    var (kinNow, came) = PassengerMeets.At(who, stood, from, both.people[0].frame.height, both.people[1].frame.height, at, brings);
                    return p.index == 0 ? kinNow : came;
                });
            }
            else if (a.TryGetProperty("mate", out var mate))
            {
                var row = HomeCast.Rows(FolkLaid.Rows)[mate.GetInt32()];
                var one = new VillageLife(1, new List<LivePerson> { new() { index = 0, name = "a friend", row = row, frame = FolkLaid.Frames[row.model] } });
                var act = PersonActs.Of(a.GetProperty("act").GetString());
                var on = new Vector3(G("x", 0f), a.TryGetProperty("ashore", out _) ? SandAt(G("x", 0f), G("z", 0f)) : PassengerAlive.RaftHigh + G("y", 0f), G("z", 0f));
                laid.Lay(one, 0f, new[] { t }, on, _ => false, (p, at) => new LiveNow { seen = true, share = 1f, act = act, actTime = a.TryGetProperty("time", out _) ? G("time", 0f) : at + 7f * k, at = on, turn = G("turn", 0f), seat = G("seat", 0.12f) });
            }
            else
            {
                int who = (int)G("who", 0f);
                var told = PassengerTold.Fresh();
                bool swims = a.TryGetProperty("swims", out _);
                (told.all[who].at, told.all[who].since) = (swims ? PassengerIs.InTheWater : PassengerIs.Aboard, 0.0);
                bool free = a.TryGetProperty("free", out _), hauled = a.TryGetProperty("hauled", out _);
                (told.does, told.doesSince, told.holdsHer) = (Enum.Parse<PassengerDoes>(a.GetProperty("does").GetString()), 100.0, swims && !free);
                (told.from, told.all[who].since) = (new Vector2(G("fromX", -5f), G("fromZ", -2f)), free ? 100.0 : 0.0);
                if (hauled) (told.hauledBy, told.hauledSince, told.hauledTo) = (1, 100.0 + t - G("hauled", 1f), new Vector2(0f, G("haulerZ", -0.7f)));
                told.atTheMast = a.TryGetProperty("mast", out _);
                told.seat = new Vector2(G("x", PassengerSeats.Rather.x), G("z", PassengerSeats.Rather.y));
                (told.sightAt, told.sightHigh) = (new Vector2(G("sightX", 0f), G("sightZ", 700f)), 4f);
                var g = new PassengerScene { raft = new ShipNow { there = true, at = Vector3.zero, turn = Quaternion.identity }, sea = water };
                laid.Lay(new VillageLife(1, new List<LivePerson> { alive.life.people[who] }), 100f, new[] { t }, Vector3.zero, _ => false, (p, at) => alive.Now(who, told, g, at));
            }
            Skins(laid, crew, put, turn, k);
        }
    }

    public const float SandFrom = -2.3f;

    public static float SandAt(float x, float z) => Mathf.Max(-1.2f, (SandFrom - x) * 0.085f + 0.02f * Mathf.Sin(x * 1.3f + z * 0.7f) + 0.015f * Mathf.Sin(z * 1.9f - x * 0.4f));

    public static void Sand(RaftSkins into, Func<Vector3, Vector3> put)
    {
        var p = into.Of("isle sand");
        const float step = 0.25f;
        const int wide = 240, deep = 140;
        int first = p.vertices.Count;
        for (int i = 0; i <= deep; i++)
            for (int j = 0; j <= wide; j++)
            {
                float x = 4f - i * step, z = (j - wide / 2) * step;
                RaftSkins.Vertex(p, put(new Vector3(x, SandAt(x, z), z)), new Vector3(SandAt(x - step, z) - SandAt(x + step, z), 2f * step, SandAt(x, z - step) - SandAt(x, z + step)).normalized, Vector2.zero);
            }
        for (int i = 0; i < deep; i++)
            for (int j = 0; j < wide; j++)
            {
                int a = first + i * (wide + 1) + j, b = a + wide + 1;
                p.triangles.AddRange(new[] { a, b, b + 1, a, b + 1, a + 1 });
            }
    }

    public static void Fetched(RaftSkins into, Func<Vector3, Vector3> put, Quaternion turn, Vector3 from)
    {
        int k = 0;
        foreach (var want in PassengerWants.All.Where(w => FetchedThings.Has(w.name)))
        {
            var at = from + new Vector3(-(k / 6) * 0.85f, 0f, -(k % 6) * 0.42f);
            at.y = SandAt(at.x, at.z);
            var lies = Quaternion.Euler(0f, 78f + 9f * (k % 3), 0f);
            k++;
            foreach (var skin in FetchedThings.Of(want.name).grown)
            {
                var p = into.Of(RaftSkins.Drawn(skin.look));
                int first = p.vertices.Count;
                for (int i = 0; i < skin.vertices.Count; i++) RaftSkins.Vertex(p, put(at + lies * skin.vertices[i]), turn * lies * skin.normals[i], skin.UvOf(i));
                foreach (int t in skin.triangles) p.triangles.Add(first + t);
            }
        }
    }

    static void Skins(FolkLaid laid, PersonSkins crew, Func<Vector3, Vector3> put, Quaternion turn, int k)
    {
        foreach (var f in laid.frames)
            for (int i = 0; i < f.triangles.Count; i++)
            {
                int v = f.triangles[i];
                var uv = f.own[f.triangles[i - i % 3]];
                var colour = laid.colours[(int)(uv.y * FolkLaid.Side) * FolkLaid.Side + (int)(uv.x * FolkLaid.Side)];
                var into = crew.Of($"along {k} {colour.r:0.000} {colour.g:0.000} {colour.b:0.000}", colour);
                into.vertices.Add(put(f.vertices[v]));
                into.normals.Add(turn * f.normals[v]);
                into.triangles.Add(into.vertices.Count - 1);
            }
    }
}
