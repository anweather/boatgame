// The light laid into a dark place (LaidLight, RayTree, LaidCorner, DarkBox): a sealed room is black, a mouth lets the sky in and it falls off smoothly within, a wall throws a lamp's shadow, a lamp's group goes with its lid, two bounces reach round a corner, and what the graphics card is handed says the same in sixteen bytes.
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using NUnit.Framework;
using UnityEngine;

public class LaidLightTests
{
    sealed class Room
    {
        public readonly List<Vector3> at = new(), way = new();
        public readonly List<int> tris = new();

        public Room Wall(Vector3 corner, Vector3 across, Vector3 along, int fine = 6)
        {
            var n = Vector3.Cross(across, along).normalized;
            int first = at.Count;
            for (int j = 0; j <= fine; j++)
                for (int i = 0; i <= fine; i++)
                {
                    at.Add(corner + across * (i / (float)fine) + along * (j / (float)fine));
                    way.Add(n);
                }
            for (int j = 0; j < fine; j++)
                for (int i = 0; i < fine; i++)
                {
                    int a = first + j * (fine + 1) + i, b = a + 1, c = a + fine + 1;
                    tris.AddRange(new[] { a, b, c, b, c + 1, c });
                }
            return this;
        }

        public LaidPlace Place() => new() { at = at.ToArray(), way = way.ToArray(), tris = tris.ToArray(), white = at.Select(_ => Vector3.one * 0.5f).ToArray(), rays = 128 };
    }

    static Room Tunnel(float deep, bool shut)
    {
        var x = new Vector3(4f, 0f, 0f);
        var y = new Vector3(0f, 3f, 0f);
        var z = new Vector3(0f, 0f, deep);
        var r = new Room().Wall(Vector3.zero, z, x, 12).Wall(y, x, z, 12).Wall(Vector3.zero, y, z, 12).Wall(x, z, y, 12).Wall(z, y, x);
        return shut ? r.Wall(Vector3.zero, x, y) : r;
    }

    static LaidLamp Lamp(Vector3 at, int group = 0, float much = 1f) => new() { at = at, colour = new Vector3(1f, 0.7f, 0.4f) * much, clear = 0.05f, group = group };

    [Test]
    public void FarFromTheLampsAHardShadowIsEvenedAndNearThemItStays()
    {
        LaidOne[] Lit(int softened, float high)
        {
            var place = new Room().Wall(new Vector3(-10f, 0f, -10f), new Vector3(0f, 0f, 20f), new Vector3(20f, 0f, 0f), 20).Wall(new Vector3(0f, high * 0.5f, -10f), new Vector3(10f, 0f, 0f), new Vector3(0f, 0f, 20f), 1).Place();
            (place.lamps, place.softened) = (new[] { Lamp(new Vector3(0f, high, 0f), 3, 400f) }, softened);
            return new LaidLight(place).OfSolid();
        }
        float Step(LaidOne[] l) => Enumerable.Range(1, 19).Max(i => Mathf.Abs(LaidLight.Bright(l[10 + 21 * i].Lamps) - LaidLight.Bright(l[10 + 21 * (i - 1)].Lamps)));
        Assert.Less(Step(Lit(7, 14f)), Step(Lit(0, 14f)) * 0.5f);
        Assert.AreEqual(Step(Lit(0, 2f)), Step(Lit(7, 2f)), Step(Lit(0, 2f)) * 0.01f);
        Assert.IsTrue(Lit(7, 14f).Where(l => LaidLight.Bright(l.first) > 0f).All(l => l.firstGroup == 3));
    }

    [Test]
    public void AThousandFarLampsBehindAWallLightNothing()
    {
        var place = Tunnel(12f, true).Place();
        place.lamps = Enumerable.Range(0, 1000).Select(i => Lamp(new Vector3(-150f - i % 10, 1f + i / 100, i % 97), 3)).ToArray();
        Assert.AreEqual(0f, LaidLight.Bright(new LaidLight(place).Of(new[] { new Vector3(2f, 1.5f, 6f) })[0].Lamps));
    }

    [Test]
    public void ASealedRoomSeesNoSkyAtAll()
    {
        var laid = new LaidLight(Tunnel(12f, true).Place());
        Assert.AreEqual(0f, laid.Of(new[] { new Vector3(2f, 1.5f, 6f) })[0].sky);
        Assert.AreEqual(0f, laid.OfSolid().Max(l => l.sky));
    }

    [Test]
    public void OutOfDoorsAPlaceSeesTheWholeSky()
    {
        var laid = new LaidLight(new Room().Wall(new Vector3(-50f, 0f, -50f), new Vector3(0f, 0f, 100f), new Vector3(100f, 0f, 0f)).Place());
        Assert.Greater(laid.Of(new[] { new Vector3(0f, 1.6f, 0f) })[0].sky, 0.99f);
        Assert.Greater(laid.Of(new[] { new Vector3(0f, 0.01f, 0f) }, new[] { Vector3.up })[0].sky, 0.99f);
    }

    [Test]
    public void ThroughAMouthTheSkyFallsOffSmoothlyToAlmostBlack()
    {
        var laid = new LaidLight(Tunnel(24f, false).Place());
        var along = laid.Of(Enumerable.Range(0, 47).Select(k => new Vector3(2f, 1.5f, k * 0.5f)).ToArray()).Select(l => l.sky).ToArray();
        Assert.Greater(along[0], 0.35f);
        Assert.Less(along[46], 0.02f);
        for (int k = 1; k < along.Length; k++)
        {
            Assert.Less(along[k], along[k - 1] + 0.02f, $"brighter {k * 0.5f} m in");
            Assert.Less(Mathf.Abs(along[k] - along[k - 1]), 0.12f, $"a step {k * 0.5f} m in");
        }
    }

    [Test]
    public void ANamedHoleGivesWhatTheRaysGive()
    {
        var by = Tunnel(12f, false).Place();
        by.rays = 3000;
        var named = Tunnel(12f, false).Place();
        named.holes = new[] { new LaidHole { at = new Vector3(2f, 1.5f, 0f), across = new Vector3(2f, 0f, 0f), along = new Vector3(0f, 1.5f, 0f) } };
        var at = new[] { new Vector3(2f, 1.5f, 5f), new Vector3(2f, 1.5f, 9f) };
        var a = new LaidLight(by).Of(at);
        var b = new LaidLight(named).Of(at);
        for (int i = 0; i < at.Length; i++) Assert.AreEqual(a[i].sky, b[i].sky, 0.5f * a[i].sky, $"at {at[i].z}");
    }

    [Test]
    public void AWallThrowsALampsShadowAndTheBounceReachesBehindIt()
    {
        var room = Tunnel(12f, true).Wall(new Vector3(0f, 0f, 6f), new Vector3(2.5f, 0f, 0f), new Vector3(0f, 3f, 0f));
        var place = room.Place();
        place.lamps = new[] { Lamp(new Vector3(1f, 1.5f, 3f)) };
        var laid = new LaidLight(place);
        var before = laid.Of(new[] { new Vector3(1f, 1.5f, 5f) })[0];
        var behind = laid.Of(new[] { new Vector3(1f, 1.5f, 8f) })[0];
        Assert.Greater(before.way.z, -1f);
        Assert.Less(before.way.z, -0.5f, "it comes from the lamp");
        Assert.Greater(LaidLight.Bright(behind.Lamps), 0f, "thrown back round the wall");
        Assert.Less(LaidLight.Bright(behind.Lamps), 0.2f * LaidLight.Bright(before.Lamps));
        Assert.Less(behind.way.magnitude, 0.01f, "and from no one way");
    }

    [Test]
    public void ALampFallsByTheSquareOfTheDistance()
    {
        var place = new Room().Wall(new Vector3(-1f, -500f, -1f), new Vector3(2f, 0f, 0f), new Vector3(0f, 0f, 2f)).Place();
        place.lamps = new[] { Lamp(Vector3.zero, 0, 10f) };
        var at = new LaidLight(place).Of(new[] { new Vector3(2f, 0f, 0f), new Vector3(4f, 0f, 0f) });
        Assert.AreEqual(4f, at[0].Lamps.x / at[1].Lamps.x, 0.1f);
    }

    [Test]
    public void AGroupGoesOutAloneInTheBoxAndInTheCorners()
    {
        var place = Tunnel(12f, true).Place();
        place.lamps = new[] { Lamp(new Vector3(1f, 2f, 2f), 3), Lamp(new Vector3(3f, 2f, 9f), 5, 0.5f) };
        var laid = new LaidLight(place);
        var box = new DarkBox(Vector3.zero, new Vector3(4f, 3f, 12f), 0.5f, 10000, laid);
        var near = new Vector3(1.2f, 1.2f, 2.2f);
        var one = box.At(near);
        Assert.AreEqual(3, one.firstGroup);
        Assert.AreEqual(5, one.secondGroup);
        int cell = Enumerable.Range(0, box.Count).OrderBy(i => (box.Middle(i) - near).sqrMagnitude).First();
        int lit = box.light[cell].r;
        var groups = Enumerable.Repeat(1f, LaidCorner.Groups).ToArray();
        groups[3] = 0f;
        box.Sum(groups);
        Assert.Less(box.light[cell].r, lit / 2);
        Assert.Greater(box.light[cell].r, 0, "the other lamp is left");
        groups[5] = 0f;
        box.Sum(groups);
        Assert.AreEqual(0, box.light.Max(c => c.r));
    }

    [Test]
    public void SixteenBytesSayWhatWasLaid()
    {
        Assert.AreEqual(LaidCorner.Bytes, Marshal.SizeOf<LaidCorner>());
        var fields = new[] { "first", "second", "way", "thrown" };
        for (int i = 0; i < fields.Length; i++) Assert.AreEqual(i * 4, (int)Marshal.OffsetOf<LaidCorner>(fields[i]), fields[i]);
        foreach (var way in new[] { Vector3.up, Vector3.down, Vector3.left, new Vector3(0.3f, -0.8f, 0.5f).normalized, new Vector3(-0.6f, 0.1f, -0.7f).normalized })
        {
            var laid = new LaidOne { first = new Vector3(0.002f, 0.4f, 5f), second = new Vector3(0.01f, 0f, 0.3f), sky = 0.0031f, way = way * 0.7f, firstGroup = 7, secondGroup = 90, thrown = new Vector4(0f, 0.001f, 0.02f, 0.2f) };
            var corner = LaidCorner.Of(laid);
            Assert.AreNotEqual(0, corner.way.r);
            var back = corner.Read();
            Assert.Less((back.first - laid.first).magnitude, 0.04f);
            Assert.AreEqual(laid.first.x, back.first.x, 0.0005f);
            Assert.AreEqual(laid.sky, back.sky, 0.0003f);
            Assert.Less((back.way - laid.way).magnitude, 0.02f);
            Assert.AreEqual((7, 90), (back.firstGroup, back.secondGroup));
            Assert.AreEqual(laid.thrown.w, back.thrown.w, 0.002f);
        }
    }

    [Test]
    public void ACornerNothingWasLaidOnIsToldFromABlackOne()
    {
        Assert.AreEqual(0, default(LaidCorner).way.r);
        Assert.Greater(LaidCorner.Of(new LaidOne()).way.r, 0);
    }

    [Test]
    public void TheTreeMeetsWhatEveryTriangleTriedInTurnMeets()
    {
        var room = Tunnel(12f, false).Wall(new Vector3(0f, 0f, 6f), new Vector3(2.5f, 0f, 0f), new Vector3(0f, 3f, 0f));
        var at = room.at.ToArray();
        var tris = room.tris.ToArray();
        var tree = new RayTree(at, tris);
        var stack = new int[RayTree.Deepest];
        for (int k = 0; k < 400; k++)
        {
            var from = new Vector3(0.3f + 3.4f * (k * 0.618f % 1f), 0.2f + 2.6f * (k * 0.414f % 1f), 0.3f + 11f * (k * 0.732f % 1f));
            var way = new Vector3(Mathf.Cos(k), Mathf.Sin(k * 1.7f), Mathf.Sin(k)).normalized;
            float least = 100f;
            for (int t = 0; t < tris.Length; t += 3)
            {
                var one = new RayTree(at, new[] { tris[t], tris[t + 1], tris[t + 2] });
                if (one.Met(from, way, least, false, stack, out float far, out _, out _) >= 0) least = far;
            }
            tree.Met(from, way, 100f, false, stack, out float met, out _, out _);
            Assert.AreEqual(least, met, 1e-3f);
            Assert.AreEqual(least >= 100f, tree.Free(from, way, 100f, stack));
        }
    }

    [Test]
    public void TheSpotThrowsBackIntoTheHallAndNotRoundTheWall()
    {
        var y = new Vector3(0f, 8f, 0f);
        var x = new Vector3(10f, 0f, 0f);
        var z = new Vector3(0f, 0f, 10f);
        var room = new Room().Wall(Vector3.zero, z, x, 10).Wall(Vector3.zero, y, z, 10).Wall(x, z, y, 10);
        var place = room.Place();
        var up = new Vector3(0f, 1f, 0f);
        place.beam = new SunBeam(new Vector3(5f, 8f, 5f), 1f, new[] { new Vector3(-0.3f, 1f, 0f).normalized, new Vector3(-0.1f, 1f, 0f).normalized, new Vector3(0.1f, 1f, 0f).normalized, new Vector3(0.3f, 1f, 0f).normalized });
        var laid = new LaidLight(place);
        var wall = laid.Of(new[] { new Vector3(0.01f, 2f, 5f), new Vector3(9.99f, 2f, 5f) }, new[] { Vector3.right, Vector3.left });
        Assert.Greater(wall[0].thrown.w, 0f);
        Assert.Greater(wall[0].thrown.w, wall[0].thrown.x * 0.3f);
        Assert.Greater(wall[1].thrown.x, wall[0].thrown.x, "the spot lies on the far side when the sun stands on the near one");
        Assert.AreEqual(0f, laid.Of(new[] { new Vector3(5f, -1f, 5f) }, new[] { up })[0].thrown.x, 1e-4f, "nothing under the floor");
    }

    static DarkBox House(params DarkOpening[] openings) => DarkRoom.Box(new Vector4(10f, 2f, -4f, Mathf.Cos(0.4f)), new Vector4(3f, 2.4f, 4f, Mathf.Sin(0.4f)), openings);

    static Vector3 Doorstep(float along) => new Vector3(10f, 3.2f, -4f) + new Vector3(-Mathf.Sin(0.4f), 0f, Mathf.Cos(0.4f)) * along;

    [Test]
    public void AHouseWithItsDoorShutIsBlackAndOutsideItNothingChanges()
    {
        var shut = House();
        Assert.AreEqual(0f, shut.At(Doorstep(0f)).sky, 1e-4f);
        Assert.AreEqual(1f, shut.At(Doorstep(4.6f)).sky, "out of doors it is lit as it was");
    }

    [Test]
    public void ThroughItsDoorTheDayComesInAndFallsOffTowardTheBack()
    {
        var house = House(new DarkOpening { at = Doorstep(4f), wide = 1f, high = 1.9f });
        var along = new[] { 3.5f, 2f, 0f, -2f, -3.6f }.Select(a => house.At(Doorstep(a)).sky).ToArray();
        for (int k = 1; k < along.Length; k++) Assert.Less(along[k], along[k - 1]);
        Assert.Greater(along[0], 0.1f);
        Assert.Less(along[4], 0.03f);
        Assert.Greater(along[4], 0f);
    }

    [Test]
    public void AWindowLetsInLessThanADoor()
    {
        var door = House(new DarkOpening { at = Doorstep(4f), wide = 1f, high = 1.9f });
        var window = House(new DarkOpening { at = Doorstep(4f), wide = 0.6f, low = 1.1f, high = 1.7f });
        Assert.Less(window.At(Doorstep(1f)).sky, 0.5f * door.At(Doorstep(1f)).sky);
        Assert.Greater(window.At(Doorstep(1f)).sky, 0f);
    }

    [Test]
    public void WhereManyMixTheLightIsEverybodysAndDimsAsTheyDoTogether()
    {
        var sum = new LaidSum();
        sum.Clear();
        for (int g = 1; g <= 5; g++) sum.Add(g, Vector3.one * (1f + 0.01f * g));
        var mixed = sum.Two();
        Assert.AreEqual(LaidSum.Everybodys, mixed.firstGroup);
        Assert.AreEqual(5.15f, mixed.first.x, 1e-3f);
        sum.Clear();
        sum.Add(3, Vector3.one * 8f);
        for (int g = 4; g <= 6; g++) sum.Add(g, Vector3.one);
        var led = sum.Two();
        Assert.AreEqual((3, LaidSum.Everybodys), (led.firstGroup, led.secondGroup));
        Assert.AreEqual(3f, led.second.x, 1e-3f);
        var weights = new float[LaidCorner.Groups];
        var groups = Enumerable.Repeat(1f, LaidCorner.Groups).ToArray();
        (weights[1], weights[2], groups[2]) = (1f, 3f, 0f);
        Assert.AreEqual(0.25f, DarkBox.Together(weights, groups), 1e-4f);
    }

    [Test]
    public void ADarkPlaceWhoseLightCouldNotBeLaidSaysSoOnceAndIsLaidLater()
    {
        int tried = 0;
        System.Func<DarkBox> lay = () => ++tried < 3 ? throw new System.InvalidOperationException("no light") : null;
        var place = new DarkPlace { lay = lay, laying = LowWork.OutOfSight(lay) };
        int said = 0;
        for (double t = 0.0; t < 40.0; t += 1.0)
        {
            System.Threading.SpinWait.SpinUntil(() => place.laying.IsCompleted, 5000);
            if (place.LaysAgain(t) != null) said++;
        }
        Assert.AreEqual(3, tried);
        Assert.AreEqual(1, said);
        Assert.IsTrue(place.laying.IsCompletedSuccessfully);
    }
}
