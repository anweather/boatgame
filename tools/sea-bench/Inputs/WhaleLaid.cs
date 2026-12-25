using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine;

// The whales as the sea bench draws them (#1502): a group of the game's own on the game's own road, met by a raft that lies where the eye is, or breathing at a distance, at one moment of her round; her backbone, her water, her breath and her tail's drops as the game's plain code gives them, moved to the eye. whale=<seconds of the round> whale-company=cow|three|old whale-far=<metres>,<bearing> (no meeting) whale-side=1|-1 whale-heading=<degrees> whale-draught=<m> whale-pixels=<the picture's height>.
public sealed class WhaleLaid
{
    public readonly WhaleWater water = new();
    readonly List<string> said = new();
    readonly WhaleGroup group;
    readonly WhaleVisit visit;
    readonly Vector2 moved;
    readonly double at;
    readonly WhalePose pose = new();

    static string F(float v) => v.ToString("G7", CultureInfo.InvariantCulture);

    static string Four(Vector4 v) => $"{F(v.x)}, {F(v.y)}, {F(v.z)}, {F(v.w)}";

    static string All(IEnumerable<Vector4> v) => "[" + string.Join(", ", v.Select(Four)) + "]";

    public WhaleLaid(int seed, Vector2 eye, Func<string, string, string> given)
    {
        float Number(string name, float otherwise) => float.Parse(given(name, otherwise.ToString(CultureInfo.InvariantCulture)), CultureInfo.InvariantCulture);
        var wanted = given("whale-company", "old") switch { "cow" => WhaleCompany.CowAndCalf, "three" => WhaleCompany.Three, _ => WhaleCompany.OldOne };
        var roads = new WhaleRoads(seed, GameDay.Seconds);
        int road = 9, place = (int)Number("whale-which", 0f);
        while (!roads.Filled(road, place) || roads.Group(road, place).company != wanted) place = (place + 1) % roads.PlacesOn(road);
        group = roads.Group(road, place);
        float t = Number("whale", 0f);
        double begins = group.Begins(20.0), meets = begins + WhaleRound.Seconds;
        at = meets + t;
        var far = given("whale-far", "");
        if (far.Length > 0)
        {
            var p = Array.ConvertAll(far.Split(','), v => float.Parse(v, CultureInfo.InvariantCulture));
            pose.Set(group, 0, null, at);
            var blow = new Vector2(pose.Blowhole.x, pose.Blowhole.z);
            moved = eye + new Vector2(Mathf.Sin(p[1] * Mathf.Deg2Rad), Mathf.Cos(p[1] * Mathf.Deg2Rad)) * p[0] - blow;
        }
        else
        {
            float heading = Number("whale-heading", 0f) * Mathf.Deg2Rad;
            var boat = group.LeaderAt(meets + WhaleVisit.UnderAt) + new Vector2(60f, 40f);
            visit = new WhaleVisit(group.Key, begins, new Vector2(Mathf.Sin(heading), Mathf.Cos(heading)), Number("whale-side", 1f), Number("whale-draught", 0.2f), new WhaleSighting(begins, boat, Vector2.zero));
            moved = eye - boat;
        }
    }

    public void Lay(Vector3 eye, Vector3 wind, float pixels, float fov, Func<Vector2, float> sea)
    {
        water.Begin(-moved);
        for (int m = 0; m < group.Count; m++)
        {
            pose.Set(group, m, visit, at);
            water.Add(pose);
        }
        for (int m = 0; m < group.Count; m++) water.Prints(group, m, visit, at, double.PositiveInfinity);
        for (int m = 0; m < group.Count; m++)
        {
            pose.Set(group, m, visit, at);
            var middle = pose.middle + moved;
            float level = (sea(middle) + sea(middle + pose.heading * 4f) + sea(middle - pose.heading * 4f)) / 3f * Mathf.Clamp01(1.2f + pose.at[5].y / 8f);
            Vector4 Put(Vector3 p) => new Vector4(p.x + moved.x, p.y + level, p.z + moved.y, 1f);
            Vector4 Way(Vector3 v) => new Vector4(v.x, v.y, v.z, 0f);
            var blow = Put(pose.Blowhole);
            var toEye = (eye - new Vector3(blow.x, blow.y, blow.z)).normalized;
            var globals = new List<string>
            {
                $"\"_WhaleAt\": {All(pose.at.Select(Put))}", $"\"_WhaleAlong\": {All(pose.along.Select(Way))}", $"\"_WhaleUp\": {All(pose.up.Select(Way))}",
                $"\"_WhaleBody\": [{Four(new Vector4(pose.scale, pose.breath, pose.flipperLeft, pose.flipperRight))}]",
                $"\"_WhaleMore\": [{Four(new Vector4(pose.fluke, Seeded.Unit(group.SeedOf(m), 11) * 97f, 0f, level))}]",
                $"\"_WhaleSees\": [{Four(new Vector4(toEye.x, toEye.y, toEye.z, Mathf.Clamp01(2f - (eye - new Vector3(blow.x, blow.y, blow.z)).magnitude / 25f)))}]",
            };
            var spouts = new List<string>();
            string Spout(Vector4 from, Vector4 way, float kind, Vector4[] was) =>
                $"{{ \"kind\": {F(kind)}, \"globals\": {{ \"_SpoutAt\": [{Four(from)}], \"_SpoutWay\": [{Four(way)}], \"_SpoutWind\": [{Four(new Vector4(wind.x, wind.y, wind.z, 0f))}], \"_SpoutKind\": [{Four(new Vector4(kind, WhaleDrops.PixelShare(fov, pixels), 0f, 0f))}], \"_TailWas\": {All(was)} }} }}";
            var none = new Vector4[WhaleDrops.TailWas * 2];
            if (pose.sinceBreath < WhaleDrops.SpoutLasts)
            {
                var then = new WhalePose();
                then.Set(group, m, visit, at - pose.sinceBreath);
                var hole = Put(then.Blowhole);
                spouts.Add(Spout(new Vector4(hole.x, hole.y, hole.z, pose.sinceBreath), new Vector4(then.along[2].x, 0f, then.along[2].z, pose.scale), 0f, none));
            }
            if (WhaleDrops.TailSheds(pose.into))
            {
                var was = new Vector4[WhaleDrops.TailWas * 2];
                WhaleDrops.TailEdge(group, m, visit, at, level, was);
                for (int i = 0; i < WhaleDrops.TailWas; i++) was[i * 2] = new Vector4(was[i * 2].x + moved.x, was[i * 2].y, was[i * 2].z + moved.y, was[i * 2].w);
                spouts.Add(Spout(new Vector4(0f, level, 0f, 0f), new Vector4(0f, 0f, 0f, pose.scale), 1f, was));
            }
            said.Add($"{{ \"into\": {F(pose.into)}, \"level\": {F(level)}, \"notch\": {F(pose.Notch.y)}, \"near\": {F((eye - new Vector3(blow.x, blow.y, blow.z)).magnitude)}, \"globals\": {{ {string.Join(", ", globals)} }}, \"spouts\": [{string.Join(", ", spouts)}] }}");
        }
    }

    public string Said => string.Join(",\n", said);

    public static (float[] corners, int[] triangles) Body(bool near)
    {
        var shape = WhaleShape.Build(near);
        var corners = new float[shape.points.Count * 8];
        for (int i = 0; i < shape.points.Count; i++)
        {
            var (p, n, u) = (shape.points[i], shape.normals[i], shape.parts[i]);
            new[] { p.x, p.y, p.z, n.x, n.y, n.z, u.x, u.y }.CopyTo(corners, i * 8);
        }
        return (corners, shape.tris.ToArray());
    }

    public static (float[] corners, int[] triangles) Cards(int count, float heavy)
    {
        var (own, more, corner, tris) = WhaleDrops.Cards(count, heavy);
        var corners = new float[own.Count * 8];
        for (int i = 0; i < own.Count; i++) new[] { own[i].x, own[i].y, own[i].z, more[i].x, more[i].y, more[i].z, corner[i].x, corner[i].y }.CopyTo(corners, i * 8);
        return (corners, tris.ToArray());
    }
}
