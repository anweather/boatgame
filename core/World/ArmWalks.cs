// Ways of coming up to people and talks with them, for the tests (D50, SolidFolk, PeopleMakeWay, WordsRoom): a player walking or running straight at somebody, backing into them or standing in the way of one who walks, moved as the sailor's feet move them against a place's own walls, and what came of it: how near a face came to the eye, how large it stood in the picture, how long the player stood stuck, and whether anybody who made way stepped into a wall or another; and somebody spoken to from 1 to 5 metres, all round, while everybody moves, and how the words lay over faces and the picture's edge.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public sealed class ArmJudged
{
    public int ways, stuck, walls, through, under75, under35;
    public float largest;
    public readonly List<float> nearest = new();

    public float Least => nearest.Count > 0 ? nearest.Min() : 9f;

    public void Add(ArmJudged o)
    {
        ways += o.ways;
        stuck += o.stuck;
        walls += o.walls;
        through += o.through;
        under75 += o.under75;
        under35 += o.under35;
        largest = Mathf.Max(largest, o.largest);
        nearest.AddRange(o.nearest);
    }

    public override string ToString() => $"{ways} ways, the nearest face {Least:0.00} m, under 75 cm {under75}, under 35 cm {under35}, the largest face {largest * 100f:0} in a hundred of the picture, stuck {stuck}, people into a wall {walls}, into another {through}";
}

public static class ArmWalks
{
    const float Dt = 1f / 30f, EyeUp = 1.6f, Tall = 0.5774f, Shoulder = 0.18f, FaceHigh = 0.25f;

    public delegate Vector3 ArmStep(Vector3 at, Vector3 step, Func<Vector3, bool> beyond);

    static Vector2 Flat(Vector3 v) => new(v.x, v.z);

    static bool Open(WayGround g, Vector2 p) => g.Clear(p) >= Shoulder;

    static Vector2 Moved(WayGround g, Vector2 at, Vector2 by)
    {
        if (Open(g, at + by)) return at + by;
        if (Open(g, at + new Vector2(by.x, 0f))) return at + new Vector2(by.x, 0f);
        return Open(g, at + new Vector2(0f, by.y)) ? at + new Vector2(0f, by.y) : at;
    }

    static bool Beyond(WayGround g, Vector2 at, Vector2 way)
    {
        for (float d = 0.35f; d < 1.45f; d += 0.35f)
            if (!Open(g, at + way * d)) return false;
        return true;
    }

    public static ArmJudged Of(WayPlace place, int seed, int many, Action<List<Vector3>, List<FaceNear>> stand, ArmStep steps)
    {
        var j = new ArmJudged();
        int n = place.folk.Count;
        var bodies = new List<Vector3>();
        var faces = new List<FaceNear>();
        var ids = new List<int>();
        for (int k = 0; k < many; k++)
        {
            float U(int i) => Seeded.Unit(seed + k, i, 5033);
            int how = k % 4;
            float start = Mathf.Lerp(place.from, place.until - 20f, U(1)), pace = how == 0 ? 1.4f : how == 1 ? 4f : how == 2 ? 1.1f : 0f;
            int who = -1;
            for (int tries = 0; tries < 40 && who < 0; tries++)
            {
                int i = (int)(U(10 + tries) * n) % n;
                if (place.life.people[i].StayAt(start) == null || how == 3 && !place.folk.At(i, start + 4f).walks) continue;
                who = i;
            }
            if (who < 0) continue;
            var target = Flat(place.folk.At(who, start + 2.5f).at);
            Vector2? from = null;
            for (int tries = 0; tries < 16 && from == null; tries++)
            {
                float a = U(60 + tries) * Mathf.PI * 2f, far = how == 1 ? 6f : 3.4f;
                var p = how == 3 ? Flat(place.folk.At(who, start + 5f).at) : target + new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * far;
                if (Open(place.ground, p) && (how == 3 || Beyond(place.ground, p, (target - p).normalized))) from = p;
            }
            if (from == null) continue;
            j.ways++;
            var at = from.Value;
            var way = new PeopleMakeWay(9, n, place.ground);
            var clock = new Vector3[n];
            var players = new WayPlayer[1];
            var shut = Enumerable.Repeat(-1000f, n).ToArray();
            bool Lately(int i, float t) => Enumerable.Range(1, 8).Any(q => place.ground.Clear(Flat(place.folk.At(i, t - 0.5f * q).at)) < 0.08f);
            SolidFolk.Forget();
            Vector2 heads = (target - at).normalized, was = at;
            float least = 9f, stood = 0f, seconds = how == 3 ? 9f : how == 1 ? 3f : 5.5f;
            bool aims = how != 3, stuck = false, wall = false, into = false;
            float level = place.folk.At(who, start).at.y;
            for (float s = 0f; s < seconds; s += Dt)
            {
                float t = start + s;
                for (int i = 0; i < n; i++) clock[i] = place.life.people[i].StayAt(t) == null ? new Vector3(0f, -1e5f, 0f) : place.folk.At(i, t).at;
                var me = new Vector3(at.x, place.ground.Floor(at, level), at.y);
                players[0] = new WayPlayer { at = me, going = (at - was) / Dt };
                way.Step(place.folk, clock, t, Dt, players, 1);
                bodies.Clear();
                faces.Clear();
                ids.Clear();
                for (int i = 0; i < n; i++)
                {
                    if (clock[i].y < -1e4f || (Flat(clock[i]) - at).sqrMagnitude > 36f) continue;
                    ref readonly var a = ref way.Of(i);
                    var person = place.life.people[i];
                    var now = place.life.Now(person, a.on ? t - a.behind : t);
                    if (a.on) (now.at, now.turn) = (a.at, a.turn);
                    var face = place.life.Middle(person, now) + Quaternion.Euler(0f, now.turn, 0f) * Vector3.forward * 0.04f;
                    if (Mathf.Abs(now.at.y - me.y) > 1.5f) continue;
                    ids.Add(i);
                    bodies.Add(now.at);
                    faces.Add(new FaceNear { at = face, turn = now.turn, size = LiveWay.Child(person) ? 0.86f : 1f, who = i });
                    if (i == who && aims && s < 2.2f)
                    {
                        var to = Flat(now.at) - at;
                        if (to.magnitude > 0.9f) heads = to.normalized;
                        else aims = false;
                    }
                    var own = Flat(place.folk.At(i, t - a.behind).at);
                    if (place.ground.Clear(own) < 0.08f) shut[i] = t;
                    wall |= a.on && (Flat(a.at) - own).magnitude > 0.05f && place.ground.Clear(Flat(a.at)) < 0.06f && place.ground.Clear(own) > 0.12f && t - shut[i] > 4f && s > 0.5f && !Lately(i, t - a.behind);
                }
                stand(bodies, faces);
                was = at;
                var wish = new Vector3(heads.x, 0f, heads.y) * (pace * Dt);
                var step = pace > 0f ? steps(me, wish, w => Beyond(place.ground, at, Flat(w))) : Vector3.zero;
                at = Moved(place.ground, at, Flat(step));
                var eye = new Vector3(at.x, me.y + EyeUp, at.y);
                for (int i = 0; i < faces.Count; i++)
                {
                    if (s < 0.4f) break;
                    var f = faces[i];
                    var front = f.at + Quaternion.Euler(0f, f.turn, 0f) * Vector3.forward * 0.07f;
                    float d = (front - eye).magnitude;
                    least = Mathf.Min(least, d);
                    if (d > 0.35f) j.largest = Mathf.Max(j.largest, FaceHigh * f.size / (2f * Tall * d));
                    for (int o = 0; o < i; o++)
                        if ((Flat(bodies[i]) - Flat(bodies[o])).magnitude < 0.2f && (Flat(clock[ids[i]]) - Flat(clock[ids[o]])).magnitude > 0.35f && (way.Of(ids[i]).on || way.Of(ids[o]).on)) into = true;
                }
                bool stops = pace > 0f && s > 0.3f && (at - was).magnitude < pace * Dt * 0.15f && least < 1.4f && Open(place.ground, at + heads * (pace * Dt)) && Beyond(place.ground, at, heads);
                stood = stops ? stood + Dt : 0f;
                stuck |= stood > 0.5f;
            }
            j.nearest.Add(least);
            if (stuck) j.stuck++;
            if (wall) j.walls++;
            if (into) j.through++;
            if (least < 0.75f) j.under75++;
            if (least < 0.35f) j.under35++;
        }
        SolidFolk.Forget();
        return j;
    }
}

public sealed class WordsJudged
{
    public int talks, moments, faces, sides, outside, noRoom;
    public float covered, mostOfOne, leastCapital = 1f, mostCapital;

    public override string ToString() => $"{talks} talks, {moments} moments: faces covered {covered / Math.Max(1, faces) * 100f:0.00} in a hundred, the most of one {mostOfOne * 100f:0}, moments with no room beside a face {noRoom}, moments with a letter outside {outside}, changes of side {sides}, a capital {leastCapital * 100f:0.0} to {mostCapital * 100f:0.0} in a hundred";

    public static WordsJudged Of(WayPlace place, IReadOnlyList<string> lines, int seed, int many, WordsJudged j = null)
    {
        j ??= new WordsJudged();
        const float dt = 0.1f, high = 0.7f;
        int n = place.life.people.Count;
        for (int k = 0; k < many; k++)
        {
            float U(int i) => Seeded.Unit(seed + k, i, 5051);
            float start = Mathf.Lerp(place.from, place.until - 20f, U(1)), far = 1f + 4f * U(2);
            int who = -1;
            for (int tries = 0; tries < 40 && who < 0; tries++)
            {
                int i = (int)(U(10 + tries) * n) % n;
                var at = place.life.Now(place.life.people[i], start);
                bool sits = at.act != null && at.act.Seated;
                if (at.seen && (tries > 25 || (k % 3 == 0 ? !at.walks && !sits : k % 3 == 1 ? sits : at.walks))) who = i;
            }
            if (who < 0) continue;
            j.talks++;
            var person = place.life.people[who];
            var first = place.life.Now(person, start);
            float round = U(3) * Mathf.PI * 2f, aside = (U(4) - 0.5f) * 0.9f;
            var eye = first.at + new Vector3(Mathf.Sin(round) * far, 1.6f, Mathf.Cos(round) * far);
            bool phone = k % 4 == 3;
            string words = lines[(int)(U(5) * lines.Count) % lines.Count];
            var room = new WordsRoom();
            int size = k % 5 == 4 ? k / 5 % 4 : 0, side = int.MinValue;
            for (float s = 0f; s < WordsLaid.Lasts(words, words.Length * 0.06f) && s < 7f; s += dt)
            {
                if (!place.life.Now(person, start + s).seen) break;
                var speaker = Face(person, place.life, start + s);
                if ((speaker.at - eye).magnitude < SolidFolk.Arm) break;
                var look = Quaternion.LookRotation(speaker.at + Vector3.Cross(Vector3.up, (speaker.at - eye).normalized) * aside - eye);
                var view = new WordsView(eye, look, phone ? 76f : 60f, phone ? 390f / 844f : 16f / 9f);
                var faces = new List<WordsBox>();
                var exact = new List<WordsBox>();
                foreach (var o in place.life.people)
                {
                    if (o == person) continue;
                    var now = place.life.Now(o, start + s);
                    if (!now.seen || (now.at - eye).sqrMagnitude > FacesNear.Within * FacesNear.Within) continue;
                    var f = Face(o, place.life, start + s);
                    if ((f.at - eye).magnitude < SolidFolk.Arm) continue;
                    var b = view.Box(f.at, WordsRoom.Face, f.size * WordsRoom.FaceMore);
                    if (b.ahead <= 0.1f || !b.In(view.aspect)) continue;
                    faces.Add(b);
                    exact.Add(view.Box(f.at, WordsRoom.Face, f.size));
                }
                var own = view.Box(speaker.at, WordsRoom.Face, speaker.size);
                if (own.In(view.aspect)) exact.Add(own);
                if (room.Place(words, Advance, high, view, speaker, faces, size, dt) is not { } box) continue;
                j.moments++;
                if (Mathf.Abs(box.x) + box.w > view.aspect * 0.5f - WordsLaid.Edge + 1e-3f || Mathf.Abs(box.y) + box.h > 0.5f - WordsLaid.Edge + 1e-3f) j.outside++;
                j.leastCapital = Mathf.Min(j.leastCapital, room.em * high);
                j.mostCapital = Mathf.Max(j.mostCapital, room.em * high);
                if (side != int.MinValue && side != room.Sides) j.sides++;
                side = room.Sides;
                foreach (var e in exact)
                {
                    float part = box.Over(e) / Mathf.Max(1e-6f, 4f * e.w * e.h);
                    j.faces++;
                    j.covered += part;
                    j.mostOfOne = Mathf.Max(j.mostOfOne, part);
                    if (part > 0.03f) j.noRoom++;
                }
            }
        }
        return j;
    }

    public static float Advance(char c) => c is 'i' or 'l' or '.' or ',' or ' ' or '\'' or 'j' ? 0.28f : c is 'm' or 'w' or 'M' or 'W' ? 0.84f : 0.55f;

    static FaceNear Face(LivePerson p, VillageLife life, float t)
    {
        var now = life.Now(p, t);
        return new FaceNear { at = life.Middle(p, now), turn = now.turn, size = LiveWay.Child(p) ? 0.86f : 1f, who = p.index };
    }
}
