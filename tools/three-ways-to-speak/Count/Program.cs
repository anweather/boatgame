// Counts how often the home village speaks by the game's own rules as they are (TalkRound, TalkShown): one player at the fire in the evening for twenty minutes, sitting still and looking round, or walking past again and again; prints the lines a minute that show words, the lines that only murmur, and how many hang in the air at once.
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public static class Program
{
    const int Day = 3;
    const float Step = 0.2f, Minutes = 20f, OverhearsAt = 9f;

    static string People(params string[] parts) => Path.Combine("unity", "Assets", "Boat", "People", Path.Combine(parts));

    static HomeVillageAlive Village(out PersonActing acting)
    {
        var rows = new PeopleRows(File.ReadAllText(People("people.txt")), File.ReadAllText(People("parts.txt")));
        var moves = new PersonMoves();
        foreach (var f in Directory.GetFiles(People("Moves"), "*.bytes")) moves.Add(Path.GetFileNameWithoutExtension(f), File.ReadAllBytes(f));
        acting = new PersonActing(moves);
        return HomeVillageAlive.Of(IslandPlan.Home(1), rows, PersonFrame.Read(File.ReadAllText(People("bodies.txt"))), Day, null, at => "Isle" + (int)Mathf.Abs(at.x));
    }

    static (Vector2 at, Vector2 looks) Sits(Vector2 fire, float t) => (fire + new Vector2(0f, 3.4f), new Vector2(Mathf.Sin(t * 0.35f), -1f).normalized);

    static (Vector2 at, Vector2 looks) Passes(Vector2 fire, float t)
    {
        float along = Mathf.PingPong(t * 1.4f, 30f) - 15f;
        bool back = (int)(t * 1.4f / 30f) % 2 == 1;
        return (fire + new Vector2(along, 4.5f), new Vector2(back ? -1f : 1f, 0f));
    }

    static void Counted(string name, Func<Vector2, float, (Vector2 at, Vector2 looks)> goes)
    {
        var alive = Village(out var acting);
        var folk = alive.Folk;
        var round = new TalkRound(folk) { book = new SpokenBook() };
        var shown = new TalkShown(alive, acting);
        var stands = new TalkStand[alive.life.people.Count];
        float from = 18.6f * alive.secondsAnHour;
        var fire = Vector2.zero;
        int seated = 0, words = 0, murmurs = 0, most = 0;
        foreach (var p in alive.life.people)
            if (alive.life.Now(p, from) is { seen: true } n && n.stay is { Walks: false } && n.stay.post.circle == "fire")
            {
                fire += new Vector2(n.at.x, n.at.z);
                seated++;
            }
        fire /= Mathf.Max(1, seated);
        var kinds = new SortedDictionary<string, int>();
        double hanging = 0.0, any = 0.0, clock = round.settings.TimeOf(Day, 18.6f);
        for (float s = 0f; s < Minutes * 60f; s += Step)
        {
            float t = from + s;
            double now = clock + s;
            var (at, looks) = goes(fire, s);
            for (int i = 0; i < stands.Length; i++)
            {
                var n = shown.Now(i, t, null);
                var p = folk.people[i];
                var parts = folk.Day(p, alive.day).parts;
                float hour = alive.HourAt(t);
                int part = parts.FindIndex(x => hour >= x.from && hour < x.to);
                stands[i] = new TalkStand { at = new Vector2(n.at.x, n.at.z), mood = TalkShown.MoodOf(n, p.age == AgeBand.Child, false), part = part, handsBusy = TalkShown.HandsBusy(n), byFire = n.stay is { Walks: false } && n.stay.post.circle == "fire", reason = part >= 0 ? folk.ReasonOf(p, parts[part], alive.day) : null };
            }
            foreach (var said in round.Step(now, stands, new[] { new Hearer { id = 0, at = at, facing = looks } }))
            {
                shown.Heard(said, t, round.settings);
                if (!said.IsLine) continue;
                var kind = ((TalkKind)said.kind).ToString();
                if (shown.SaidBy(said.person) is not { } line || line.beats.Count == 0) kind += " (nod)";
                else if (said.read) words++;
                else murmurs++;
                kinds[kind] = kinds.TryGetValue(kind, out int k) ? k + 1 : 1;
            }
            int hang = 0;
            foreach (var _ in shown.Words(0, t, who => (stands[who].at - at).magnitude < OverhearsAt)) hang++;
            most = Mathf.Max(most, hang);
            hanging += hang * Step;
            any += hang > 0 ? Step : 0f;
        }
        Console.WriteLine($"{name}: {seated} at the fire; {words / Minutes:0.0} lines a minute with words, {murmurs / Minutes:0.0} murmured only; words in the air {100.0 * any / (Minutes * 60.0):0}% of the time, at most {most} at once; {string.Join(", ", System.Linq.Enumerable.Select(kinds, k => $"{k.Key} {k.Value}"))}");
    }

    public static void Main()
    {
        Counted("sitting by the fire", Sits);
        Counted("walking past again and again", Passes);
    }
}
