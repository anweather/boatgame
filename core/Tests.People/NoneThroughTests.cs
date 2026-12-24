// Nobody through anybody (NoneThrough) on small made-up days: a seat somebody still sits on is come to once they have left it; one who only stands where another sets out gives way; a walk past somebody who cannot move bends a little round them.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class NoneThroughTests
{
    static LivePost Post(Vector2 at, Posture posture, string place) => new() { at = new Vector3(at.x, 0f, at.y), posture = posture, place = place, acts = new[] { "listening" } };

    static LiveStay Stays(LivePost post, float from, float to) => new() { from = from, to = to, post = post };

    static LiveStay Walks(float from, float to, params Vector2[] line)
    {
        var s = new LiveStay { from = from, to = to, path = new Vector3[line.Length], along = new float[line.Length] };
        for (int i = 0; i < line.Length; i++)
        {
            s.path[i] = new Vector3(line[i].x, 0f, line[i].y);
            if (i > 0) s.along[i] = s.along[i - 1] + (line[i] - line[i - 1]).magnitude;
        }
        return s;
    }

    static VillageLife Life(params LiveStay[][] days)
    {
        var people = new List<LivePerson>();
        foreach (var day in days)
        {
            var p = new LivePerson { index = people.Count, name = $"{people.Count}" };
            p.stays.AddRange(day);
            people.Add(p);
        }
        return new VillageLife(1, people);
    }

    static float Nearest(VillageLife life, float until)
    {
        float least = float.MaxValue;
        for (float t = 0f; t < until; t += 0.05f)
            if (life.PlaceAt(life.people[0], t) is { } p && life.PlaceAt(life.people[1], t) is { } q) least = Mathf.Min(least, new Vector2(p.x - q.x, p.z - q.z).magnitude);
        return least;
    }

    [Test]
    public void ASeatIsComeToOnceWhoSatThereHasGone()
    {
        Vector2 seat = new(0f, 0f), before = seat + Vector2.up * 0.5f;
        var life = Life(
            new[] { Stays(Post(seat, Posture.Seat, "the bench"), 0f, 80f), Walks(80f, 90f, before, new Vector2(8f, 6f)), Stays(Post(new Vector2(8f, 6f), Posture.Stand, "there"), 90f, 200f) },
            new[] { Stays(Post(new Vector2(-8f, 6f), Posture.Stand, "here"), 0f, 50f), Walks(50f, 60f, new Vector2(-8f, 6f), before), Stays(Post(seat, Posture.Seat, "the bench"), 60f, 200f) });
        var none = NoneThrough.Settle(life, null, 200f);
        Assert.AreEqual(1, none.Found);
        Assert.AreEqual(0, none.Left, string.Join("; ", none.left));
        Assert.Greater(Nearest(life, 200f), 0.48f);
    }

    [Test]
    public void OneWhoStandsWhereAnotherSetsOutGivesWayAndNeverLeaps()
    {
        Vector2 stands = new(0.35f, 0.62f), from = new(0f, 0f);
        var life = Life(
            new[] { Stays(Post(stands, Posture.Stand, "there"), 0f, 200f) },
            new[] { Stays(Post(from, Posture.Stand, "here"), 0f, 100f), Walks(100f, 101f, from, new Vector2(0f, 1.1f)) });
        var none = NoneThrough.Settle(life, null, 200f);
        Assert.AreEqual(0, none.Left, string.Join("; ", none.left));
        Assert.Greater(Nearest(life, 200f), 0.48f);
        var p = life.people[0];
        for (float t = 0.05f; t < 199.9f; t += 0.05f) Assert.Less((life.PlaceAt(p, t).Value - life.PlaceAt(p, t - 0.05f).Value).magnitude, 0.12f, $"no leap at {t:0.0}");
    }

    [Test]
    public void AWalkBendsRoundOneWhoCannotMove()
    {
        var life = Life(
            new[] { Stays(Post(new Vector2(0.3f, 5f), Posture.Seat, "the bench"), 0f, 200f) },
            new[] { Walks(100f, 109f, Vector2.zero, new Vector2(0f, 10f)) });
        var none = NoneThrough.Settle(life, null, 200f);
        Assert.AreEqual(1, none.Found);
        Assert.AreEqual(0, none.Left, string.Join("; ", none.left));
        Assert.Greater(Nearest(life, 200f), 0.48f);
    }
}
