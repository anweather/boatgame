using System.Collections.Generic;
using UnityEngine;

// The rules the walking page runs on, put through their paces for whoever runs them (.NET, the page): lines turned to beats, a town heard from a hundred places, a room crossed among people who keep their faces, words that find room beside a head, and a street of people who make way for two who walk through them. Every number that comes of it is handed back, to be held against the others to the last bit.
public static class Rules
{
    static readonly string[] lines =
    {
        "Take two. One is an insult.", "Mind the third step, twenty-one of us -- did not! Have you eaten?", "Mm.", "People there are the same as people here; the houses are quieter.", "...", "Three jars, 'and' a rope?",
    };

    static readonly CityMurmur[] voices =
    {
        new() { stress = "last", second = 0.9f, fall = -2f, question = 2f }, new() { lead = 2f, leadGap = 0.8f, pitch = -5f, spread = 0.08f }, new() { stress = "even", afterNumber = 0.5f, spread = 0f },
    };

    public static List<float> Murmured()
    {
        var all = new List<float>();
        for (int n = 0; n < 36; n++)
            foreach (var b in Murmur.Beats(lines[n % 6], voices[n % 3], n * 0.1f, k => Seeded.Unit(n, k)))
                foreach (float v in new[] { b.at, b.seconds, b.pitch, b.loud, b.word, b.sentence, b.vowel, b.onset, b.small ? 1f : 0f, b.ends ? 1f : 0f }) all.Add(v);
        return all;
    }

    static TownSounds Town()
    {
        var t = new TownSounds { town = "a quay", seed = 77 };
        t.clips["sea"] = new TownSounds.Clip { loopFrom = 0.1, loopLong = 9.0 };
        t.clips["adze"] = new TownSounds.Clip { takes = new[] { new[] { 0.0, 0.7 }, new[] { 0.7, 0.9 }, new[] { 1.6, 0.5 }, new[] { 2.1, 0.6 } } };
        t.clips["song"] = new TownSounds.Clip { takes = new[] { new[] { 0.0, 80.0 } } };
        t.sounds.Add(new TownSounds.Sound { name = "the sea", clip = "sea", line = new[] { new[] { -20.0, 0.0, -9.0 }, new[] { 3.0, 0.0, -8.0 }, new[] { 30.0, 0.5, -14.0 } }, near = 4.0, far = 60.0, level = 0.7, wind = true });
        t.sounds.Add(new TownSounds.Sound { name = "adzes", clip = "adze", at = new[] { new[] { 6.0, 1.0, 5.0 }, new[] { -5.0, 1.0, 8.0 } }, near = 2.0, far = 40.0, level = 0.9, every = 1.3, loose = 0.4, bout = new[] { 9.0, 6.0 }, hours = new[] { new[] { 6.0, 0.2 }, new[] { 12.0, 1.0 }, new[] { 20.0, 0.0 } } });
        t.sounds.Add(new TownSounds.Sound { name = "steps", clip = "adze", paths = new[] { new[] { new[] { -9.0, 2.0, 0.0 }, new[] { 9.0, 2.0, 3.0 } } }, pace = 1.2, near = 1.0, far = 30.0, level = 0.8, every = 0.5, loose = 0.1, rests = 4.0, wet = new[] { 1.0, 0.3 }, pitch = new[] { 0.8, 1.2 } });
        t.sounds.Add(new TownSounds.Sound { name = "drops", clip = "adze", place = "rim", near = 1.0, far = 30.0, level = 0.5, every = 0.9, stirred = true });
        t.sounds.Add(new TownSounds.Sound { name = "the gills", clip = "sea", place = "canopy", level = 0.4 });
        t.sounds.Add(new TownSounds.Sound { name = "night", clip = "sea", place = "round", level = 0.3 });
        t.sounds.Add(new TownSounds.Sound { name = "the song", clip = "song", at = new[] { new[] { 0.0, 1.0, 20.0 } }, near = 3.0, far = 90.0, level = 1.0, when = 822.0 });
        return t;
    }

    public static List<float> HeardThere()
    {
        var all = new List<float>();
        var town = Town();
        var shape = new TownShape();
        shape.rooms.Add(new TownShape.Room(new[] { 5.0, 0.0, 5.0 }, new[] { 3.0, 2.6, 2.0 }, 0.6, 0.8, new[] { new[] { 3.2, 1.0, 3.9 } }));
        shape.canopies.Add(new[] { 0.0, 7.0, 2.0, 6.0 });
        for (int n = 0; n < 100; n++)
        {
            var ear = new[] { System.Math.Sin(n * 0.7) * 11.0, 1.6, System.Math.Cos(n * 0.43) * 9.0 };
            foreach (var h in TownHearing.Heard(town, shape, ear, new TownNow { clock = 40000.0 + n * 7.31, hour = n * 0.77, wet = n % 5 * 0.25, stirred = n % 3 * 0.5, evening = n % 2 == 0 ? 800.0 + n : null, jumps = n % 4 }))
            {
                foreach (double v in new[] { h.sound, h.spot, h.k, h.loud, h.dull, h.wet, h.start - 40000.0, h.pitch, h.take, h.at[0], h.at[1], h.at[2], TownHearing.Cutoff(h.dull) }) all.Add((float)v);
                foreach (char c in h.Key) all.Add(c);
            }
        }
        return all;
    }

    static List<FaceNear> Faces(List<Vector3> stand, float t)
    {
        var all = new List<FaceNear>();
        for (int i = 0; i < stand.Count; i++) all.Add(new FaceNear { at = stand[i] + new Vector3(0f, 1.5f, 0.05f), turn = i * 40f + t, size = 0.9f + 0.02f * i, who = i });
        return all;
    }

    public static List<float> Kept()
    {
        var all = new List<float>();
        var at = new Vector3(-3f, 0f, 0f);
        SolidFolk.Forget();
        for (int n = 0; n < 700; n++)
        {
            float t = n / 60f;
            var stand = new List<Vector3>();
            for (int k = 0; k < 5; k++) stand.Add(new Vector3(-1.5f + 0.9f * k, 0f, 0.5f * Mathf.Sin(t * 0.4f + k)));
            SolidFolk.Stand(lines, stand, Faces(stand, t));
            bool back = n / 170 % 2 == 1;
            var step = new Vector3((back ? -1f : 1f) * 1.4f / 60f, 0f, 0f);
            var by = SolidFolk.Step(at, step, 1f / 60f, 1.6f, n % 90 < 60 ? null : way => way.x > 0f);
            if (Mathf.Abs(at.z + by.z) < 0.35f) at += by;
            else at.x += by.x;
            all.Add(at.x);
            all.Add(at.z);
        }
        SolidFolk.Forget();
        return all;
    }

    public static List<float> Placed()
    {
        var all = new List<float>();
        for (int n = 0; n < 12; n++)
        {
            var room = new WordsRoom();
            for (int f = 0; f < 6; f++)
            {
                float far = 0.9f + n * 0.35f;
                var view = new WordsView(new Vector3(0f, 1.6f, 0f), Quaternion.Euler(3f, n * 5f - 20f + f, 0f), 60f, n % 3 == 0 ? 0.5f : 1.78f);
                var speaker = new FaceNear { at = new Vector3(0.05f * f, 1.55f, far), turn = 180f, size = 1f };
                var others = new List<WordsBox> { view.Box(new Vector3(0.5f, 1.6f, far + 0.2f), WordsRoom.Face, 1f) };
                if (room.Place(lines[n % 6], c => 0.4f + c % 5 * 0.05f, 0.7f, view, speaker, others, n % 4, 1f / 60f, n % 2 == 0 ? null : b => b.x > 0f ? 0.2f : 0f) is not { } box) continue;
                foreach (float v in new[] { box.x, box.y, box.w, box.h, box.ahead, box.far, room.em, room.side, room.Sides, room.block.lines, room.block.wide }) all.Add(v);
            }
        }
        return all;
    }

    sealed class Street : IWayPeople
    {
        public int Count => 40;

        public WayStood At(int i, float t)
        {
            float turn = i % 2 == 0 ? 0f : 180f, a = turn * Mathf.Deg2Rad, pace = i % 5 == 0 ? 0f : 0.8f + 0.03f * i, gone = (t * pace + i * 0.7f) % 20f;
            var who = pace == 0f ? i % 10 == 0 ? WayWho.Stander : WayWho.Sitter : i % 7 == 1 ? WayWho.Loaded : i % 9 == 1 ? WayWho.Walker | WayWho.Child : WayWho.Walker;
            return new WayStood { at = new Vector3(6f + 0.09f * i + Mathf.Sin(a), 0f, i % 2 == 0 ? 2f + gone : 22f - gone), turn = turn, walks = pace > 0f, who = who };
        }
    }

    public static List<float> MadeWay()
    {
        var all = new List<float>();
        var stood = new Dictionary<(int x, int z), float>();
        for (int x = 10; x < 60; x++)
            for (int z = 5; z < 125; z++)
                if ((x - 35) * (x - 35) + (z - 60) * (z - 60) > 30) stood[(x, z)] = x * 0.004f;
        var folk = new Street();
        var way = new PeopleMakeWay(9, folk.Count, WayGround.Of(stood));
        var players = new WayPlayer[2];
        var clock = new Vector3[folk.Count];
        for (int f = 0; f < 600; f++)
        {
            float t = 40f + f / 30f;
            for (int i = 0; i < clock.Length; i++) clock[i] = folk.At(i, t).at;
            players[0] = new WayPlayer { at = new Vector3(7.5f, 0f, 2f + f * 0.045f), going = new Vector2(0f, 1.35f) };
            players[1] = new WayPlayer { at = new Vector3(8.5f, 0f, 16f), going = Vector2.zero };
            way.Step(folk, clock, t, 1f / 30f, players, f < 400 ? 2 : 1, f > 300);
            if (f % 3 != 0) continue;
            for (int i = f / 3 % 4; i < folk.Count; i += 4)
            {
                var a = way.Of(i);
                foreach (float v in new[] { a.on ? 1f : 0f, a.waits ? 1f : 0f, a.at.x, a.at.y, a.at.z, a.turn, a.behind, a.steps, a.stride, a.feetIn, (int)a.sign, way.Met(i) }) all.Add(v);
            }
        }
        return all;
    }

    static VillageLife Quay()
    {
        var all = new List<LivePerson>();
        for (int i = 0; i < 9; i++)
        {
            var p = new LivePerson { index = i, name = "n" + i, row = new PersonRow { age = i == 4 ? -1f : 0.4f } };
            var at = new Vector3(i * 0.8f, 0f, i % 3);
            p.stays.Add(new LiveStay { from = 0f, to = 90f + i, post = new LivePost { at = at, heading = new Vector2(1f, i - 4f), place = i < 6 ? "quay" : "inn", circle = i % 4 == 3 ? null : i < 5 ? "b" : "a", posture = i % 3 == 0 ? Posture.Seat : Posture.Stand, steady = i % 2 * 0.6f, teller = i == 2, acts = new[] { "talking", "listening", "drinking" } } });
            all.Add(p);
        }
        return new VillageLife(31, all);
    }

    public static List<float> Lived()
    {
        var all = new List<float>();
        var life = Quay();
        var way = new LiveWay(life);
        for (int f = 0; f < 90; f++)
            foreach (var p in life.people)
            {
                var n = life.Where(p, f * 1.07f);
                if (!n.seen) continue;
                foreach (float v in new[] { n.at.x, n.at.z, n.turn, n.actTime, n.wasTime, n.share, n.act.name.Length, n.speaks ? 1f : 0f, (int)way.At(p.index, f * 1.07f).who }) all.Add(v);
            }
        return all;
    }

    public static List<float> All()
    {
        var all = Murmured();
        all.AddRange(HeardThere());
        all.AddRange(Kept());
        all.AddRange(Placed());
        all.AddRange(MadeWay());
        all.AddRange(Lived());
        OwnBodyRun.Go(all);
        all.AddRange(RopeHeld());
        SittingRun.Go(all);
        ThreeRun.Go(all);
        return all;
    }

    public static List<float> RopeHeld()
    {
        var all = new List<float>();
        for (int n = 0; n < 3; n++)
        {
            var r = new RopeRound();
            RopeHolder h = null;
            for (int k = 0; k < 4200; k++)
            {
                if (r.stage == RopeStage.Offers && h == null) h = r.Takes(1);
                if (h != null)
                {
                    bool falls = r.stage == RopeStage.Slips && r.drop > 0f;
                    h.left = n != 2 || !falls;
                    h.right = h.left && !(r.stage == RopeStage.Goes && r.Slack < 0.7f);
                    h.leans = n == 0;
                    h.back = Mathf.Max(0.35f, h.back - h.slides / 30f);
                    h.aside = n == 1 ? 1.2f + 0.9f * Mathf.Sin(k * 0.01f) : 0f;
                }
                r.Step(1f / 30f);
                if (k % 60 == 0) all.AddRange(r.Told());
            }
        }
        return all;
    }
}
