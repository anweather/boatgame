using System;
using NUnit.Framework;
using UnityEngine;

// Where the ears are, by numbers (-ears): the rays, the place and the room they make, distance, land between, the groves in a gust, the surf's line, the rain on things and the call that comes back.
public class EarPlaceTests
{
    const float Drift = 11f;

    static readonly Vector2 North = Vector2.up;

    static EarHit[] Hits(Func<Vector3, EarHit> of) => Array.ConvertAll(EarRays.Ways, w => of(w));

    static EarHit[] Open() => Hits(w => w.y < -0.01f ? new EarHit(1.6f / -w.y, Stuff.Sand) : default);

    static EarHit[] Hall(float half, float high, Stuff stuff, bool roofed = true, float door = 0f) => Hits(w =>
    {
        if (w.y < 0f) return new EarHit(Mathf.Min(1.6f / -w.y, Side(w, half)), stuff);
        if (door > 0f && w.z > 0f && Mathf.Abs(w.x / w.z) * half < door) return default;
        float up = w.y > 1e-4f ? (high - 1.6f) / w.y : float.MaxValue, side = Side(w, half);
        return up < side ? roofed ? new EarHit(up, stuff, true) : default : new EarHit(side, stuff);
    });

    static float Side(Vector3 w, float half) => half / Mathf.Max(Mathf.Max(Mathf.Abs(w.x), Mathf.Abs(w.z)), 1e-4f);

    static EarPlace Place(EarHit[] hits, float leafy = 0f, float lee = 0f, float height = 0f, float sea = 1f) => EarPlace.Of(hits, North, leafy, lee, height, sea);

    [Test]
    public void EveryRayIsCastInOneRoundAndTheySeeAllRound()
    {
        var seen = new bool[EarRays.Count];
        for (int i = 0; i < EarRays.Count; i++) seen[EarRays.Next(i)] = true;
        Assert.That(seen, Has.All.True);
        float sum = 0f;
        foreach (float s in EarRays.Shares) sum += s;
        Assert.That(sum, Is.EqualTo(1f).Within(0.001f));
        foreach (var w in EarRays.Ways) Assert.That(w.magnitude, Is.EqualTo(1f).Within(0.001f));
    }

    [Test]
    public void OpenGroundIsOpenAndAStoneHallIsNot()
    {
        var open = Place(Open());
        Assert.That(open.open, Is.EqualTo(1f).Within(0.01f));
        Assert.That(open.inside, Is.EqualTo(0f));
        Assert.That(open.throughWalls, Is.EqualTo(1f));
        var hall = Place(Hall(6f, 6f, Stuff.Stone));
        Assert.That(hall.inside, Is.GreaterThan(0.95f));
        Assert.That(hall.throughWalls, Is.InRange(0.4f, 0.55f), "eight to eleven decibels, not a tomb");
        Assert.That(hall.throughWallsHz, Is.LessThan(1200f));
    }

    [Test]
    public void ACourtyardIsNotARoomThoughItsWallsAreHigh()
    {
        Assert.That(Place(Hall(5f, 12f, Stuff.Stone, false)).inside, Is.LessThan(0.05f));
    }

    [Test]
    public void AThatchedHutLetsMoreInThanAStoneHallAndTheDoorMoreYet()
    {
        var hut = Place(Hall(3.4f, 4f, Stuff.Thatch));
        Assert.That(hut.throughWalls, Is.GreaterThan(Place(Hall(3.4f, 4f, Stuff.Stone)).throughWalls * 1.25f));
        var door = Place(Hall(3.4f, 4f, Stuff.Thatch, true, 0.9f));
        foreach (var into in new[] { hut, door })
        {
            Assert.That(into.inside, Is.GreaterThan(0.9f), "what tools/measure/land/hut.mjs asks of the ears in a hut");
            Assert.That(into.throughWalls, Is.LessThan(0.9f));
        }
        Assert.That(door.throughDoor, Is.GreaterThan(hut.throughDoor * 1.5f));
        Assert.That(door.door.y, Is.GreaterThan(0.95f));
    }

    [Test]
    public void AWallUpwindShelters()
    {
        EarHit Wall(Vector3 w, float side) => w.y < 0f ? new EarHit(2f, Stuff.Earth) : w.z * side > 0.2f && w.y < 0.8f ? new EarHit(2f, Stuff.Stone) : default;
        float up = Place(Hits(w => Wall(w, 1f))).wind, down = Place(Hits(w => Wall(w, -1f))).wind;
        Assert.That(up, Is.LessThan(0.25f));
        Assert.That(down, Is.GreaterThan(0.95f));
    }

    [Test]
    public void ARidgeIsWindierAndBrighterThanTheBeachAndTheLeeQuiet()
    {
        var beach = Place(Open());
        var ridge = Place(Open(), height: 20f);
        var lee = Place(Open(), lee: 1f);
        Assert.That(ridge.WindHeard(9f), Is.GreaterThan(beach.WindHeard(9f) * 1.25f));
        Assert.That(ridge.WindHz(9f), Is.GreaterThan(beach.WindHz(9f) * 1.25f));
        Assert.That(lee.WindHeard(9f), Is.LessThan(beach.WindHeard(9f) * 0.3f));
        Assert.That(lee.WindHz(9f), Is.LessThan(beach.WindHz(9f) * 0.3f));
    }

    [Test]
    public void AHillUpwindMakesALeeAndItsTopSeesTheSeaAllRound()
    {
        float Hill(Vector2 p) => 40f * Mathf.Exp(-p.sqrMagnitude / (2f * 50f * 50f)) - 3f;
        var behind = new Vector2(0f, -70f);
        Assert.That(LandRound.Lee(LandRound.Horizon(behind, Hill(behind) + 1.6f, North, Hill, 0f, out _, out _)), Is.GreaterThan(0.6f));
        Assert.That(LandRound.Lee(LandRound.Horizon(Vector2.zero, Hill(Vector2.zero) + 1.6f, North, Hill, 0f, out float shore, out _)), Is.EqualTo(0f));
        Assert.That(shore, Is.GreaterThan(0f));
        Assert.That(LandRound.Over(Vector2.zero, Hill(Vector2.zero) + 1.6f, Hill, 0f), Is.GreaterThan(8f));
    }

    [Test]
    public void ThePlaceEasesAndNeverJumps()
    {
        var at = Place(Open());
        var to = Place(Hall(3f, 4f, Stuff.Stone));
        float before = at.WindHeard(8f), most = 0f;
        for (int i = 0; i < 240; i++)
        {
            at = EarPlace.Eased(at, to, EarPlace.Share(1f / 60f));
            most = Mathf.Max(most, Mathf.Abs(at.WindHeard(8f) - before));
            before = at.WindHeard(8f);
        }
        Assert.That(most, Is.LessThan(0.03f));
        Assert.That(at.inside, Is.EqualTo(to.inside).Within(0.01f));
    }

    [Test]
    public void StoneRingsThatchSwallowsAndTheOpenHasNoTail()
    {
        var stone = RoomMade.Of(Hall(7f, 6f, Stuff.Stone));
        var thatch = RoomMade.Of(Hall(3.4f, 4f, Stuff.Thatch));
        Assert.That(stone.dies, Is.InRange(0.8f, 4f));
        Assert.That(thatch.dies, Is.LessThan(0.3f));
        Assert.That(RoomMade.Of(Open()).tail, Is.LessThan(0.06f));
        Assert.That(stone.taps, Is.GreaterThan(3));
        Assert.That(stone.late[0], Is.EqualTo(2f * 4.4f / 343f).Within(0.02f));
    }

    [Test]
    public void ABiggerRoomRingsLonger() => Assert.That(RoomMade.Of(Hall(16f, 14f, Stuff.Stone)).dies, Is.GreaterThan(1.6f * RoomMade.Of(Hall(5f, 5f, Stuff.Stone)).dies));

    [Test]
    public void FarSoundsLoseTheirHighsThenTheirEdges()
    {
        Assert.That(Farness.Hz(10f), Is.EqualTo(Farness.OpenHz));
        Assert.That(Farness.Hz(100f), Is.InRange(3000f, 5000f));
        Assert.That(Farness.Hz(400f), Is.InRange(1100f, 2000f));
        Assert.That(Farness.Smear(30f), Is.EqualTo(0f));
        Assert.That(Farness.Smear(500f), Is.GreaterThan(0.6f));
    }

    [Test]
    public void LandBetweenShadowsTheHighsMore()
    {
        float Hill(Vector2 p) => p.magnitude < 20f ? 15f : 0f;
        float longer = Farness.Longer(new Vector3(-60f, 1.6f, 0f), new Vector3(60f, 0.5f, 0f), Hill);
        Assert.That(longer, Is.GreaterThan(1f));
        Assert.That(Farness.ShadowDb(longer, 2000f), Is.GreaterThan(Farness.ShadowDb(longer, 200f)));
        Assert.That(Farness.ShadowHz(longer), Is.LessThan(2000f));
        Assert.That(Farness.Longer(new Vector3(-60f, 1.6f, 0f), new Vector3(60f, 0.5f, 0f), _ => 0f), Is.EqualTo(0f));
    }

    [Test]
    public void TheGustIsHeardInThePalmsUpwindFirst()
    {
        var groves = new Groves();
        for (int i = 0; i < 8; i++)
        {
            groves.Add(Groves.Kind.Palm, new Vector2(0f, 80f + i), 5f);
            groves.Add(Groves.Kind.Palm, new Vector2(0f, -8f + i), 5f);
        }
        var held = new Groves.Heard[Groves.Most];
        groves.Choose(Vector2.zero, held);
        float[] since = { -1f, -1f };
        for (int f = 0; f < 60 * 20; f++)
        {
            float t = f / 60f;
            Groves.Blow(held, p => p.y > 150f - Drift * t ? 9f : 3f, 1f / 60f);
            foreach (var h in held)
                if (h.stand != null && h.worked > 0.3f)
                {
                    int which = h.stand.at.y > 40f ? 0 : 1;
                    if (since[which] < 0f) since[which] = t;
                }
        }
        Assert.That(since[0], Is.GreaterThan(0f));
        Assert.That(since[1] - since[0], Is.EqualTo(80f / Drift).Within(1.5f));
    }

    [Test]
    public void ACalmWoodIsSilentAndNoMoreThanSixStandsSpeak()
    {
        var groves = new Groves();
        for (int i = 0; i < 400; i++) groves.Add((Groves.Kind)(i % Groves.Kinds), new Vector2(i % 20 * 9f - 90f, i / 20 * 9f - 90f), 3f);
        var held = new Groves.Heard[Groves.Most];
        groves.Choose(Vector2.zero, held);
        for (int f = 0; f < 120; f++) Groves.Blow(held, _ => 0.3f, 1f / 60f);
        foreach (var h in held)
        {
            Assert.That(h.stand, Is.Not.Null);
            Assert.That(h.worked, Is.EqualTo(0f).Within(1e-3f));
        }
    }

    [Test]
    public void WalkingPastWoodsTheStandsChangeWithoutASoundCutOff()
    {
        var groves = new Groves();
        for (int i = 0; i < 60; i++) groves.Add(Groves.Kind.Leaf, new Vector2(i * 20f, 5f), 8f);
        var held = new Groves.Heard[Groves.Most];
        for (int f = 0; f < 60 * 60; f++)
        {
            var before = (Groves.Heard[])held.Clone();
            if (f % 30 == 0) groves.Choose(new Vector2(f * 0.1f, 0f), held);
            Groves.Blow(held, _ => 8f, 1f / 60f);
            for (int i = 0; i < held.Length; i++)
                if (before[i].stand != null && held[i].stand != before[i].stand) Assert.That(before[i].worked, Is.LessThan(0.02f));
        }
    }

    [Test]
    public void TheSurfGlidesRoundAHeadlandAndNeverLeaps()
    {
        bool Breaks(Vector2 p) => p.magnitude > 100f && p.magnitude < 110f && !(p.x > 0f && Mathf.Abs(p.y) < 45f);
        var line = new SurfLine();
        for (int k = 0; k < SurfLine.Parts; k++) line.Look(new Vector2(90f, -80f), 300f, Breaks);
        line.Move(new Vector2(90f, -80f), 400f, 2f);
        var was = new Vector2[SurfLine.Parts];
        for (int f = 0; f < 60 * 60; f++)
        {
            var ear = new Vector2(90f, -80f + f * 160f / 3600f);
            var heard = new float[SurfLine.Parts];
            for (int i = 0; i < SurfLine.Parts; i++) (was[i], heard[i]) = (line.points[i].at, line.points[i].share);
            if (f % 6 == 0) line.Look(ear, 300f, Breaks);
            line.Move(ear, 400f, 1f / 60f);
            for (int i = 0; i < SurfLine.Parts; i++)
                if (line.points[i].share > 0.001f && heard[i] > 0.001f) Assert.That((line.points[i].at - was[i]).magnitude, Is.LessThan(SurfLine.Glide / 60f + 0.01f));
        }
    }

    [Test]
    public void TheSurfSoughtAFewProbesAFrameIsTheSameSurf()
    {
        int asked = 0, most = 0;
        bool Breaks(Vector2 p)
        {
            asked++;
            return p.y < -310f && p.y > -330f || (p - new Vector2(40f, 90f)).magnitude < 12f;
        }
        SurfLine whole = new(), sought = new();
        for (int k = 0; k < SurfLine.Parts; k++)
        {
            whole.Look(Vector2.zero, 700f, Breaks);
            do
            {
                asked = 0;
                sought.Search(Vector2.zero, 700f, Breaks);
                most = Mathf.Max(most, asked);
            }
            while (sought.Searching);
        }
        Assert.That(most, Is.EqualTo(SurfLine.ProbesAFrame));
        for (int i = 0; i < SurfLine.Parts; i++)
        {
            Assert.That(sought.points[i].breaks, Is.EqualTo(whole.points[i].breaks));
            Assert.That(sought.points[i].wanted, Is.EqualTo(whole.points[i].wanted));
        }
    }

    [Test]
    public void TheWholeSurfIsAsLoudAsItsNearestPoint()
    {
        var line = new SurfLine();
        for (int k = 0; k < SurfLine.Parts; k++) line.Look(Vector2.zero, 300f, p => p.y < -20f && p.y > -26f);
        line.Move(Vector2.zero, 400f, 10f);
        float power = 0f, nearest = float.MaxValue;
        foreach (var p in line.points)
        {
            power += p.share * p.share;
            if (p.breaks) nearest = Mathf.Min(nearest, p.at.magnitude);
        }
        Assert.That(nearest, Is.LessThan(27f));
        Assert.That(Mathf.Sqrt(power), Is.EqualTo(Farness.Fall(SurfLine.Near, 400f, nearest, SurfHeard.Steep)).Within(0.02f));
    }

    [Test]
    public void TheRainFallsOnWhatIsThereAndDripsAfter()
    {
        var rain = new RainOn();
        var hut = Hall(3.4f, 4f, Stuff.Thatch);
        for (int i = 0; i < 60 * 60; i++) rain.Hear(hut, Place(hut), 0.7f, 1f / 60f);
        Assert.That(rain.loud[(int)RainOn.On.Thatch], Is.GreaterThan(0.3f));
        Assert.That(rain.loud[(int)RainOn.On.Hat], Is.LessThan(0.01f));
        Assert.That(rain.loud[(int)RainOn.On.Sand], Is.EqualTo(0f));
        rain.Hear(hut, Place(hut), 0f, 1f / 60f);
        Assert.That(rain.loud[(int)RainOn.On.Thatch], Is.EqualTo(0f));
        Assert.That(rain.loud[(int)RainOn.On.Drip], Is.GreaterThan(0.2f));
        rain.Hear(Open(), Place(Open()), 0.7f, 1f / 60f);
        Assert.That(rain.loud[(int)RainOn.On.Hat], Is.GreaterThan(0.2f));
        Assert.That(rain.loud[(int)RainOn.On.Sand], Is.GreaterThan(0.1f));
        for (int i = 0; i < 60 * 130; i++) rain.Hear(hut, Place(hut), 0f, 1f / 60f);
        Assert.That(rain.loud[(int)RainOn.On.Drip], Is.EqualTo(0f));
    }

    static float Cliff(Vector2 p) => p.y > 300f ? 30f : -20f;

    [Test]
    public void ACliffAnswersACallOnceAndABeachDoesNot()
    {
        var from = new Vector3(0f, 2f, 0f);
        var back = EchoBack.Of(from, from, (p, way) => EchoBack.Look(p, way, Cliff));
        Assert.That(back.Count, Is.EqualTo(1));
        Assert.That(back[0].late, Is.EqualTo(600f / 343f).Within(0.05f));
        Assert.That(back[0].from.z, Is.EqualTo(305f).Within(6f));
        Assert.That(EchoBack.Of(from, from, (p, way) => EchoBack.Look(p, way, q => (q.y - 300f) * 0.1f)), Is.Empty);
        Assert.That(EchoBack.Of(from, from, (p, way) => EchoBack.Look(p, way, _ => -20f)), Is.Empty);
    }

    [Test]
    public void ANearerCliffAnswersSoonerLouderAndBrighter()
    {
        EchoHeardBack Off(float away)
        {
            var from = new Vector3(0f, 2f, 300f - away);
            return EchoBack.Of(from, from, (p, way) => EchoBack.Look(p, way, Cliff))[0];
        }
        var (near, far) = (Off(100f), Off(280f));
        Assert.That(near.late, Is.LessThan(far.late));
        Assert.That(EchoBack.Loud(near, 1f), Is.GreaterThan(1.35f * EchoBack.Loud(far, 1f)));
        Assert.That(near.hz, Is.GreaterThan(far.hz));
    }
}
