// The reading book of what people say (#1567): `spoken-book [folder]` writes book.html, one page with nothing outside it: each of home's twenty-four with a picture drawn here from the game's own body, face and cloth at the evening fire, looking at whoever reads; the few lines of who they are and their own lines under small headings, from docs/design/cities/home/says/; then the first landfall's twelve and the nine cities' voices.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using UnityEngine;

public static class SpokenBookTool
{
    const int Wide = 300, High = 340;
    const float Hour = 18.75f, WarmUp = 6f, Step = 1f / 30f, Off = 1.75f, Aside = 0.42f, Fov = 19f;
    const string Says = "docs/design/cities/";

    sealed class Page
    {
        public string name;
        public readonly List<(string tag, string words)> said = new();
        public readonly List<(string of, string words)> who = new();
    }

    static readonly (string of, string word)[] About = { ("who", ""), ("proud", "Proud of"), ("afraid", "Afraid of"), ("wrong", "Wrong about"), ("cannot", "Cannot stand"), ("never", "Never says") };

    static readonly Dictionary<string, string> Deeds = new()
    {
        ["catch"] = "a first fish sold", ["hut"] = "the raft's hut", ["lamp"] = "a lamp on her", ["back"] = "back after two days", ["nosail"] = "home without a sail", ["swam"] = "home without a boat",
        ["rode"] = "a storm sat out", ["lastboat"] = "the old man lit home", ["ship"] = "the ship begun", ["afloat"] = "the ship afloat", ["guest"] = "somebody new brought home", ["near"] = "the first landfall made", ["door"] = "the Door found", ["noarrow"] = "a ship, and no arrow on the chart out of sight of land",
    };

    static readonly (string title, Func<SpokenLine, bool> of)[] Groups =
    {
        ("Everybody knows they say", l => l.often),
        ("When a hand goes up", l => l.hello),
        ("At the end", l => l.bye),
        ("What the crew has done", l => l.done.Count > 0 && Deeds.ContainsKey(l.done[0])),
        ("A word carried over", l => l.done.Count > 0),
        ("Said once", l => l.once),
        ("In the weather", l => l.after || l.signs.Count == 1),
        ("Half asleep", l => l.parts.Count == 1 && l.parts.Contains(SpokenPart.Night)),
        ("At the fire", l => l.parts.Contains(SpokenPart.Evening)),
        ("By day", l => l.parts.Count > 0),
        ("Of each other, and the rest", l => true),
    };

    static readonly string[] Order = { "Everybody knows they say", "When a hand goes up", "By day", "At the fire", "Half asleep", "In the weather", "Of each other, and the rest", "What the crew has done", "A word carried over", "Said once", "At the end" };

    static List<Page> Pages(params string[] files)
    {
        var all = new List<Page>();
        foreach (var l in files.SelectMany(f => File.ReadAllLines(Says + f)))
            if (l.StartsWith("== ")) all.Add(new Page { name = l.Substring(3).Split(' ')[1] });
            else if (l.StartsWith("@")) all[^1].who.Add((l.Substring(1, l.IndexOf(':') - 1), l.Substring(l.IndexOf(':') + 1).Trim()));
        return all;
    }

    static string H(string s) => WebUtility.HtmlEncode(s);

    static string When(SpokenLine l)
    {
        var words = new List<string>();
        if (l.done.Count > 0 && Deeds.TryGetValue(l.done[0], out var deed)) words.Add(deed);
        if (l.after) words.Add("after a storm");
        else if (l.signs.Count == 1)
            words.Add(l.signs.First() switch { TalkSign.WindRising => "wind rising", TalkSign.Storm => "storm", TalkSign.Fog => "fog", TalkSign.Calm => "calm", _ => "rain" });
        if (l.parts.Count == 1 && l.parts.First() is SpokenPart.Dawn or SpokenPart.Noon) words.Add(l.parts.First() == SpokenPart.Dawn ? "dawn" : "noon");
        if (l.old) words.Add("the old");
        if (l.child) words.Add("a child");
        if (l.job != null) words.Add("a " + l.job.ToString().ToLowerInvariant());
        return string.Join(", ", words);
    }

    static void Lines(StringBuilder sb, SpokenLine[] lines, Func<SpokenLine, string> words)
    {
        var by = lines.GroupBy(l => Groups.First(g => g.of(l)).title).ToDictionary(g => g.Key, g => g.ToList());
        foreach (var title in Order)
        {
            if (!by.TryGetValue(title, out var some)) continue;
            sb.Append("<h4>").Append(H(title)).Append("</h4><ul>\n");
            foreach (var l in some)
            {
                string when = When(l);
                sb.Append("<li>").Append(H(words(l))).Append(when.Length > 0 ? $" <i>{H(when)}</i>" : "").Append("</li>\n");
            }
            sb.Append("</ul>\n");
        }
    }

    static byte[] Portrait(LivePerson who, VillageLife life, PersonActing acting, PeopleRows rows, float t)
    {
        var body = new LiveBody(who, acting, life.seed);
        var fwd = Quaternion.Euler(0f, life.Now(who, t).turn, 0f) * new Vector3(Aside, 0f, 1f).normalized;
        for (float x = t - WarmUp; x < t; x += Step) body.Step(life, x, Step, life.Now(who, x).at + fwd * Off + Vector3.up * 1.0f);
        string file = Path.Combine("unity/Assets/Boat/People/Whole", who.row.model + ".bytes");
        var shape = new PersonShape(who.row.model, File.ReadAllBytes(file));
        var moved = (Vector3[])shape.points.Clone();
        for (int i = 0; i < body.face.Length; i++) shape.Moved(moved, PersonFace.Names[i], body.face[i]);
        for (int i = 0; i < PeopleRows.FaceNumbers.Length; i++) shape.Moved(moved, PeopleRows.FaceNumbers[i], rows.FaceMoved(who.row, i));
        shape.Moved(moved, PersonShape.Seated, PersonShape.SeatedShare(body.pose));
        var laid = shape.Laid(body.pose, moved);
        var turn = Quaternion.Euler(0f, 180f, 0f);
        for (int i = 0; i < laid.Length; i++) laid[i] = turn * laid[i];
        var head = new List<Vector3>();
        for (int f = 0; f < shape.Triangles; f++)
            if (shape.parts[f] is PersonPiece.Hair or PersonPiece.Iris) head.Add(laid[shape.corners[f * 3]]);
        var eyes = new Vector3(head.Average(p => p.x), head.Average(p => p.y), head.Average(p => p.z));
        var raster = new KitRaster(Wide, High, 3);
        var at = eyes + Vector3.down * 0.1f;
        raster.Look(at + new Vector3(Aside, 0.06f, -1f).normalized * Off, at, Fov);
        for (int f = 0; f < shape.Triangles; f++)
        {
            if (shape.parts[f] is PersonPiece.Hat or PersonPiece.Band) continue;
            var c = rows.Recoloured(who.row, shape.parts[f], shape.colours[f]);
            Vector3 P(int k) => laid[shape.corners[f * 3 + k]];
            raster.Quad(P(0), P(1), P(2), P(2), new Color(c.r / 255f, c.g / 255f, c.b / 255f), 1);
        }
        string temp = Path.GetTempFileName();
        raster.Picture(false).Save(temp);
        var png = File.ReadAllBytes(temp);
        File.Delete(temp);
        return png;
    }

    public static int Run(string folder)
    {
        const string People = "unity/Assets/Boat/People/";
        var rows = new PeopleRows(File.ReadAllText(People + "people.txt"), File.ReadAllText(People + "parts.txt"));
        var moves = new PersonMoves();
        foreach (var f in Directory.GetFiles(People + "Moves", "*.bytes")) moves.Add(Path.GetFileNameWithoutExtension(f), File.ReadAllBytes(f));
        var alive = HomeVillageAlive.Of(IslandPlan.Home(1), rows, PersonFrame.Read(File.ReadAllText(People + "bodies.txt")), 3, null, _ => null);
        var pictures = new byte[HomeCast.Count][];
        var acting = new PersonActing(moves);
        for (int i = 0; i < pictures.Length; i++) pictures[i] = Portrait(alive.life.people[i], alive.life, acting, rows, Hour * alive.secondsAnHour);
        var home = Pages("home/says/people-1.txt", "home/says/people-2.txt");
        var near = Pages("home/says/near.txt");
        var folk = alive.Folk.people;
        var sb = new StringBuilder();
        sb.Append(File.ReadAllText("core/Islands/spoken-book.css.html"));
        sb.Append("<main><h1>In their own words</h1><p class=lead>What the people of home say when you raise a hand to them. Small words after a line tell when it is said. The names are one world's: in another, the same people have other names.</p>\n<nav>");
        for (int i = 0; i < home.Count; i++) sb.Append($"<a href=#p{i}><img alt=\"\" src=\"data:image/png;base64,{Convert.ToBase64String(pictures[i])}\"><span>{H(folk[i].name)}</span></a>");
        sb.Append("</nav>\n");
        int hut = -1;
        for (int i = 0; i < home.Count; i++)
        {
            if (folk[i].household != hut)
            {
                hut = folk[i].household;
                sb.Append($"<h2>{H(folk[i].home.quarter[..1].ToUpperInvariant() + folk[i].home.quarter[1..])}</h2>\n");
            }
            sb.Append($"<article id=p{i}><header><div class=face data-of={i}></div><div><h3>{H(folk[i].name)}</h3>");
            Who(sb, home[i], folk);
            sb.Append("</div></header>\n");
            Lines(sb, OwnWords.Of(folk[i]), l => OwnWords.Words(folk[i], l));
            sb.Append("</article>\n");
        }
        sb.Append("<h2>The first landfall</h2><p class=lead>Twelve people a day's sail off, most with somebody at home. They give you a word to carry, and there is an answer to carry back.</p>\n");
        for (int i = 0; i < near.Count; i++)
        {
            sb.Append($"<article><h3>{H(near[i].name)}</h3>");
            Who(sb, near[i], null);
            Lines(sb, OwnWords.Read(PeopleLines.Of(PeopleLines.Near, i)), l => Named(l.words, near));
            sb.Append("</article>\n");
        }
        sb.Append("<h2>The nine cities</h2>\n");
        foreach (var v in CityVoices.All)
        {
            sb.Append($"<article><details><summary>{H(v.name[..1].ToUpperInvariant() + v.name[1..])}</summary>");
            Lines(sb, OwnWords.Read(v.says), l => l.words);
            sb.Append("</details></article>\n");
        }
        sb.Append("</main><script>document.querySelectorAll('.face').forEach(f=>{const i=document.querySelectorAll('nav img')[f.dataset.of].cloneNode();f.append(i)})</script></body></html>\n");
        Directory.CreateDirectory(folder);
        File.WriteAllText(Path.Combine(folder, "book.html"), sb.ToString());
        Console.WriteLine($"{Path.Combine(folder, "book.html")}: {sb.Length / 1024} KB, {home.Count} of home, {near.Count} of the landfall, {CityVoices.All.Length} cities");
        return 0;
    }

    static string Named(string words, List<Page> all)
    {
        for (int k = 0; k < all.Count; k++) words = words.Replace("{" + k + "}", all[k].name);
        return words;
    }

    static void Who(StringBuilder sb, Page page, List<Person> folk)
    {
        foreach (var (of, word) in About)
            foreach (var (_, words) in page.who.Where(w => w.of == of))
                sb.Append($"<p>{(word.Length > 0 ? $"<b>{word}:</b> " : "")}{H(words)}</p>");
    }
}
