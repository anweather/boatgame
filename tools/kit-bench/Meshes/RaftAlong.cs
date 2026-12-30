// Whoever sails along on the crew's raft, laid on her for the bench (-somebody-comes): the game's own bodies doing what they are told (PassengerAlive), and friends sitting by them, each in the raft's own frame; a view says who, what, for how long, where they sit and what they see.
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
            if (a.TryGetProperty("mate", out var mate))
            {
                var row = HomeCast.Rows(FolkLaid.Rows)[mate.GetInt32()];
                var one = new VillageLife(1, new List<LivePerson> { new() { index = 0, name = "a friend", row = row, frame = FolkLaid.Frames[row.model] } });
                var act = PersonActs.Of(a.GetProperty("act").GetString());
                var on = new Vector3(G("x", 0f), PassengerAlive.RaftHigh + G("y", 0f), G("z", 0f));
                laid.Lay(one, 0f, new[] { t }, on, _ => false, (p, at) => new LiveNow { seen = true, share = 1f, act = act, actTime = at + 7f * k, at = on, turn = G("turn", 0f), seat = G("seat", 0.12f) });
            }
            else
            {
                int who = (int)G("who", 0f);
                var told = PassengerTold.Fresh();
                bool swims = a.TryGetProperty("swims", out _);
                (told.all[who].at, told.all[who].since) = (swims ? PassengerIs.InTheWater : PassengerIs.Aboard, 0.0);
                (told.does, told.doesSince, told.holdsHer) = (Enum.Parse<PassengerDoes>(a.GetProperty("does").GetString()), 100.0, swims);
                told.seat = new Vector2(G("x", PassengerSeats.Rather.x), G("z", PassengerSeats.Rather.y));
                (told.sightAt, told.sightHigh) = (new Vector2(G("sightX", 0f), G("sightZ", 700f)), 4f);
                var g = new PassengerScene { raft = new ShipNow { there = true, at = Vector3.zero, turn = Quaternion.identity }, sea = water };
                laid.Lay(new VillageLife(1, new List<LivePerson> { alive.life.people[who] }), 100f, new[] { t }, Vector3.zero, _ => false, (p, at) => alive.Now(who, told, g, at));
            }
            Skins(laid, crew, put, turn, k);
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
