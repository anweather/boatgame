// The Evening Door's rock held to plain rules (#1660): a flat face becomes a few triangles and stays closed, no ray slips between two finenesses of neighbours, what is kept reads back, the way in stays open and the way up stays where it was.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class DoorInRockTests
{
    static readonly Lazy<DoorField> field = new(() => new DoorField(new DoorBig(), System.IO.Path.Combine(System.IO.Path.GetTempPath(), $"door-field-{Guid.NewGuid():N}.bin")));

    static (Vector3[] at, int[] tris) Sheet(int n, float step, Func<float, float, float> high, float x0 = 0f)
    {
        var at = new Vector3[(n + 1) * (n + 1)];
        var tris = new List<int>();
        for (int j = 0; j <= n; j++)
            for (int i = 0; i <= n; i++) at[j * (n + 1) + i] = new Vector3(x0 + i * step, high(x0 + i * step, j * step), j * step);
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++)
            {
                int k = j * (n + 1) + i;
                tris.AddRange(new[] { k, k + n + 1, k + 1, k + 1, k + n + 1, k + n + 2 });
            }
        return (at, tris.ToArray());
    }

    [Test]
    public void AFoldedSheetKeepsItsFoldAndLittleElse()
    {
        var (at, tris) = Sheet(40, 0.5f, (x, _) => Mathf.Abs(x - 10f));
        var light = new LightSkin(at, tris);
        light.Down(0.02f);
        var (some, own) = light.Now();
        Assert.That(own.Length / 3, Is.LessThan(120));
        foreach (var p in some) Assert.That(p.y, Is.EqualTo(Mathf.Abs(p.x - 10f)).Within(0.02f));
    }

    [Test]
    public void NoRaySlipsBetweenTwoFinenesses()
    {
        float High(float x, float z) => 1.2f * Shaping.Noise(x / 5f, z / 5f, 7) + 0.5f * Shaping.Noise(x / 1.7f, z / 1.7f, 8);
        var (at, tris) = Sheet(192, 0.5f, High);
        var (cut, faces) = LightSkin.Split(at, tris, DoorRock.Cube, DoorRock.Under);
        var light = new LightSkin(cut, faces, null, DoorRock.Cube, DoorRock.Under);
        var shells = new List<DoorRockShell>();
        foreach (float error in new[] { 0.03f, 0.6f })
        {
            light.Down(error);
            var (some, own) = light.Now();
            var side = new List<int>();
            for (int t = 0; t < own.Length; t += 3)
            {
                float middle = (some[own[t]].x + some[own[t + 1]].x + some[own[t + 2]].x) / 3f;
                Assert.That(own.Skip(t).Take(3).All(v => some[v].x < 48.001f) || own.Skip(t).Take(3).All(v => some[v].x > 47.999f));
                if (middle < 48f == error < 0.1f) side.AddRange(own.Skip(t).Take(3));
            }
            shells.Add(DoorRock.Shell(new DoorRockSkin { at = some, tris = side.ToArray(), look = new byte[side.Count / 3] }));
        }
        Rays Of(bool curtains)
        {
            var all = new List<Vector3>();
            var faces = new List<int>();
            foreach (var s in shells)
            {
                int first = all.Count;
                all.AddRange(s.vertices);
                foreach (int t in s.triangles.Concat(curtains ? s.curtain : Array.Empty<int>())) faces.Add(first + t);
            }
            return new Rays(all, faces, new List<int>(new int[faces.Count / 3]));
        }
        int Slips(Rays rays, bool curtains)
        {
            int slips = 0;
            for (int k = 0; k < 40000; k++)
            {
                var to = new Vector3(48f + 0.5f * (Shaping.Unit(k, 1, 9) - 0.5f), -0.3f, 7f + 6f * Shaping.Unit(k, 2, 9));
                var from = to + new Vector3(14f * (Shaping.Unit(k, 3, 9) - 0.5f), 12f, 14f * (Shaping.Unit(k, 4, 9) - 0.5f));
                float far = 60f;
                if (rays.Hit(from, (to - from).normalized, ref far) < 0 && slips++ < 5) TestContext.Out.WriteLine($"{curtains} {from} {to} {High(to.x, to.z)}");
            }
            return slips;
        }
        Assert.That(Slips(Of(false), false), Is.GreaterThan(0));
        Assert.That(Slips(Of(true), true), Is.Zero);
    }

    [Test]
    public void ALumpIsFoundFromItsMiddleAndItsFacesAreSeldomSquare()
    {
        int square = 0, met = 0;
        for (int k = 0; k < 3000; k++)
        {
            var p = new Vector3(Seeded.Unit(k, 1, 2), Seeded.Unit(k, 2, 2), Seeded.Unit(k, 3, 2)) * 300f;
            var own = Lump.At(p, DoorBody.SmallLump);
            Assert.That((own.middle - p).magnitude, Is.LessThan(0.8f * DoorBody.SmallLump));
            Assert.That(Lump.At(own.middle, DoorBody.SmallLump).Same(own));
            var ways = new List<Vector3>();
            for (int d = 0; d < 60; d++)
            {
                float y = 1f - 2f * (d + 0.5f) / 60f, a = d * 2.39996f, r = Mathf.Sqrt(1f - y * y);
                var way = new Vector3(r * Mathf.Cos(a), y, r * Mathf.Sin(a));
                for (float t = 0.2f; t < 3f; t += 0.1f)
                    if (Lump.At(own.middle + way * t, DoorBody.SmallLump) is var o && !o.Same(own))
                    {
                        var face = (o.middle - own.middle).normalized;
                        if (ways.All(w => Vector3.Dot(w, face) < 0.999f)) ways.Add(face);
                        break;
                    }
            }
            foreach (var a in ways)
                foreach (var b in ways)
                {
                    if (Vector3.Dot(a, b) is > 0.9f or < -0.5f) continue;
                    met++;
                    if (Mathf.Abs(Vector3.Dot(a, b)) < 0.0872f) square++;
                }
        }
        TestContext.Out.WriteLine($"{100f * square / met:0} in a hundred of a lump's faces stand square to another within 5 degrees");
        Assert.That(square, Is.LessThan(met / 5));
    }

    [Test]
    public void TheWayInStaysOpenThroughTheColumns()
    {
        var body = new DoorBake(field.Value).Body(-4, -1);
        int stone = 0, asked = 0;
        for (int k = 0; k < 60000; k++)
        {
            var p = new Vector3(-384f + 96f * Shaping.Unit(k, 1, 3), -12f + 107f * Shaping.Unit(k, 2, 3), -57f + 56f * Shaping.Unit(k, 3, 3));
            if (!DoorIsland.Opening(new Vector2(p.x, p.z), out float under, out float aside) || Mathf.Abs(aside) > 0.99f || p.y > under - 0.3f) continue;
            asked++;
            if (body.Solid(p)) stone++;
        }
        Assert.That(asked, Is.GreaterThan(20000));
        Assert.That(stone, Is.Zero);
    }

    [Test]
    public void TheWayUpTheLandingAndTheVillageStandWhereTheyWere()
    {
        var big = field.Value.big;
        var way = EveningDoorIsle.WayUp;
        for (int k = 1; k < way.Length; k++)
            for (float t = 0f; t < 1f; t += 0.1f)
            {
                var p = Vector2.Lerp(way[k - 1], way[k], t);
                Assert.That(big.Height(p.x, p.y), Is.EqualTo(DoorBig.Of(big.was, p.x, p.y)).Within(0.02f), $"{p}");
            }
        foreach (var flat in new[] { EveningDoorIsle.VillageFire, EveningDoorIsle.Growing, EveningDoorIsle.Camp, EveningDoorIsle.Landing })
            for (float a = 0f; a < 6.28f; a += 0.3f)
                for (float r = 0f; r < 40f; r += 8f)
                {
                    var p = flat + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * r;
                    Assert.That(big.Height(p.x, p.y), Is.EqualTo(DoorBig.Of(big.was, p.x, p.y)).Within(0.02f), $"{p}");
                    Assert.That(big.Rocky(p.x, p.y), Is.LessThan(0f), $"{p}");
                }
    }

    [Test]
    public void AStoneThatTouchesNothingIsTakenOut()
    {
        var (at, tris) = Sheet(6, 1f, (_, _) => 20f);
        var points = at.ToList();
        var faces = tris.ToList();
        var piece = RockPiece.Of(ConvexRock.Box(new Vector3(1f, 30f, 1f), new Vector3(3f, 32f, 3f)), 0, 0);
        int first = points.Count;
        points.AddRange(piece.corners.Select(c => c + piece.at));
        for (int f = 0; f < piece.rings.Length; f++)
        {
            var r = piece.rings[f];
            bool out3 = Vector3.Dot(Vector3.Cross(piece.corners[r[1]] - piece.corners[r[0]], piece.corners[r[2]] - piece.corners[r[0]]), piece.normals[f]) > 0f;
            foreach (int k in out3 ? new[] { 0, 1, 2, 0, 2, 3 } : new[] { 0, 2, 1, 0, 3, 2 }) faces.Add(first + r[k]);
        }
        Assert.That(DoorLight.Footed(points, faces, out int hanging, out int shut), Is.EqualTo(tris));
        Assert.That((hanging, shut), Is.EqualTo((1, 0)));
    }

    [Test]
    public void WhatIsKeptReadsBack()
    {
        var (at, tris) = Sheet(60, 1f, (x, z) => 20f + 3f * Shaping.Noise(x / 9f, z / 9f, 5));
        var sheet = new[] { new DoorPiece { at = at, tris = tris, look = Enumerable.Repeat((byte)65, tris.Length / 3).ToArray() } };
        var light = new DoorLight(sheet, sheet, sheet, _ => { });
        var stone = DoorStones.Of(5, 3f);
        stone.at = new Vector3(10f, 25f, 12f);
        var read = DoorRock.Of(light.Packed(field.Value.big, new[] { stone }, new[] { new FreshScar(7, new Vector3(1f, 25f, 2f), new Vector3(3f, 0f, 4f), new Vector3(0f, 0f, 1f), 20f, 18f, 4f) }));
        Assert.That(read.scars, Has.Count.EqualTo(1));
        Assert.That((read.scars[0].key, read.scars[0].foot, read.scars[0].deep), Is.EqualTo((7, new Vector3(3f, 0f, 4f), 4f)));
        Assert.That(read.cubes.Sum(c => c.levels[0].Faces), Is.EqualTo(light.levels[0].look.Length).Within(1).Percent);
        foreach (var c in read.cubes)
            foreach (var p in c.levels[0].at) Assert.That(light.levels[0].at.Min(q => (p - q).magnitude), Is.LessThan(0.02f));
        Assert.That(read.cubes[0].levels[0].look[0], Is.EqualTo(65));
        Assert.That(read.stones, Has.Length.EqualTo(1));
        Assert.That(read.shapes[5].Max(c => c.magnitude) * read.stones[0].size, Is.EqualTo(stone.round).Within(0.02f));
        Assert.That(read.Ground(new Vector2(-330f, 60f), out float high, out bool rocky) && rocky);
        Assert.That(high, Is.EqualTo(field.Value.big.Height(-330f, 60f)).Within(0.05f));
        Assert.That(read.Ground(EveningDoorIsle.VillageFire, out _, out _), Is.False);
    }
}
