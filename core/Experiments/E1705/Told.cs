// Experiment #1705, a crew told nothing: two people, one raft just run up on a strange beach, told only what they see and hear; whoever plays writes a line a moment (seconds, then for A and for B: hands, way, what they look at) and is told what came of it. The whole tale is played again from its lines each time, so it needs no program kept open: told <landing> <any|night|blow> <file of lines>. No rule is ever said; Told says only what the game would show.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public sealed class Told
{
    const float Dt = 2f * CoreBody.PhysicsStep, Walks = 3.2f, Reach = 2.8f, Sees = 90f, Hears = 60f;

    sealed class Person
    {
        public string name;
        public bool aboard = true, holds, spent;
        public Vector2 at;
        public float anchorLine;
        public bool left, right;
        public string way = "stay", look = "raft";
    }

    readonly Isle isle;
    readonly Beach beach;
    readonly ShoreSea sea;
    readonly SandRaft she;
    readonly LeftRaft raft;
    readonly Person[] crew = { new() { name = "A" }, new() { name = "B" } };
    readonly Vector2 edge;
    readonly RaftRound.Shore[] shore;
    double t;
    float clock;

    public static void Play(int landing, string when, string file)
    {
        var told = new Told(landing, when);
        Console.WriteLine(told.Said(null));
        foreach (var line in File.Exists(file) ? File.ReadAllLines(file) : Array.Empty<string>())
            if (line.Trim().Length > 0) Console.WriteLine($"> {line}\n{told.Moment(line)}");
    }

    Told(int landing, string when)
    {
        var spot = Trials.Spots(40)[landing];
        beach = spot.beach;
        isle = beach.isle;
        shore = RaftRound.ShoreOf(isle.plan, 0f);
        double begins = Trials.Begins(spot, when);
        t = begins - 40.0;
        var skies = new Skies(isle.seed, beach.shore, t - 20.0, 5400.0);
        sea = new ShoreSea(skies, isle.bed, beach.shore, false, 0f);
        sea.Advance(t, beach.shore);
        float line = 0f;
        while (line < 30f && isle.Height(beach.shore + beach.out_ * line) > 0f) line += 0.25f;
        edge = beach.shore + beach.out_ * line;
        raft = new LeftRaft(isle, sea, skies) { out_ = beach.out_ };
        raft.Lie(edge + beach.out_ * 14f, -beach.out_);
        raft.Boarded(2f);
        raft.Row(1f);
        raft.bringTo = edge - beach.out_ * 1f;
        for (; t < begins; t += Dt)
        {
            sea.Advance(t, beach.shore);
            raft.Tick(t, Dt);
        }
        raft.Leave(Left.Sand);
        she = new SandRaft(raft, isle, sea) { aboard = true };
    }

    RaftRound.Shore Near(Vector2 p) => shore[(int)Mathf.Repeat(Mathf.Atan2(p.x - isle.plan.centre.x, p.y - isle.plan.centre.y) * Mathf.Rad2Deg / 2f + 0.5f, 180f) % 180];
    float Up(Vector2 p) => (Near(p).edge - isle.plan.centre).magnitude - (p - isle.plan.centre).magnitude;
    float Along(Vector2 p, Vector2 from) => Vector2.SignedAngle(p - isle.plan.centre, from - isle.plan.centre) * Mathf.Deg2Rad * (Near(p).edge - isle.plan.centre).magnitude * -1f;

    Vector2 Way(string way, Vector2 at)
    {
        var sea = (at - isle.plan.centre).normalized;
        return way switch { "inland" => -sea, "sea" => sea, "left" => new Vector2(sea.y, -sea.x), "right" => new Vector2(-sea.y, sea.x), _ => Vector2.zero };
    }

    void Read(Person p, string said)
    {
        var words = said.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        p.left = words.Contains("left-hand") || words.Contains("both-hands");
        p.right = words.Contains("right-hand") || words.Contains("both-hands");
        p.way = words.FirstOrDefault(w => w is "inland" or "sea" or "left" or "right" or "to-raft" or "jump") ?? "stay";
        p.look = words.FirstOrDefault(w => w.StartsWith("look:"))?[5..] ?? "raft";
    }

    string Moment(string line)
    {
        var parts = line.Split(new[] { "A:", "B:" }, StringSplitOptions.None);
        if (parts.Length != 3 || !float.TryParse(parts[0].Trim(), out float seconds)) return "(a line is: seconds A: words B: words)";
        Read(crew[0], parts[1]);
        Read(crew[1], parts[2]);
        var said = new List<string>();
        foreach (var p in crew) Begin(p, said);
        int tugs = she.rules.Tugs, knocks = she.rules.Knocks, thuds = she.rules.Thuds;
        var from = raft.At;
        for (float s = 0f; s < Mathf.Min(seconds, 1800f); s += Dt)
        {
            sea.Advance(t, beach.shore);
            var way = Vector2.zero;
            int people = 0;
            foreach (var p in crew)
            {
                if (p.holds) { people++; way += Way(p.way, raft.At); }
                else if (!p.aboard) Walk(p);
            }
            she.people = people;
            she.way = way;
            she.aboard = crew.Any(p => p.aboard);
            var was = raft.At;
            int dropped = she.rules.Thuds;
            she.Tick(t, Dt);
            foreach (var p in crew)
                if (p.holds) p.at += raft.At - was;
            if (she.rules.Thuds != dropped)
                foreach (var p in crew)
                    if (p.holds) { p.holds = false; p.spent = true; p.way = "stay"; said.Add($"She drops over the ridge of sand under her bow with a thud. {p.name}'s hands come off her."); }
            t += Dt;
            clock += Dt;
        }
        if (raft.step.Anchor.Holding && (from - raft.At).magnitude > 3f && crew.Any(p => p.holds)) said.Add("Her stone bumps along the sand after her on its line.");
        float moved = Up(raft.At) - Up(from);
        if (she.rules.Tugs > tugs) said.Add($"She comes in tugs, {she.rules.Tugs - tugs} of them, the sand hissing under her, {Mathf.Abs(moved):0.0} m {(moved > 0f ? "up the sand" : "toward the water")}; her logs leave a groove.");
        return string.Join("\n", said.Append(Said(she.rules.Knocks - knocks)));
    }

    void Begin(Person p, List<string> said)
    {
        if (!p.left && !p.right) { p.holds = false; p.spent = false; }
        if (p.holds && p.left != p.right)
        {
            p.holds = false;
            p.spent = true;
            p.aboard = raft.body.Touching == 0;
            said.Add(p.aboard ? $"{p.name} climbs aboard." : $"{p.name} lets go of her.");
        }
        if (p.aboard)
        {
            if ((p.left || p.right) && p.look == "anchor-line" && raft.step.Anchor.Holding && p.way == "sea")
            {
                raft.step.Anchor.Stow();
                p.way = "stay";
                said.Add($"{p.name} hauls the line in hand over hand and the stone comes aboard.");
            }
            else if ((p.left || p.right) && p.look == "anchor-line" && !raft.step.Anchor.Holding)
            {
                var post = raft.body.TransformPoint(raft.step.Anchor.cleat);
                raft.OnStone(new Vector2(post.x, post.z), 3f);
                said.Add($"The line runs through {p.name}'s hand and the stone goes over her bow.");
            }
            if (p.way is "jump" or "inland" or "left" or "right" or "sea")
            {
                p.aboard = false;
                p.at = raft.At - beach.out_ * 2.6f + Way("right", raft.At) * (p.name == "A" ? -0.8f : 0.8f);
                said.Add($"{p.name} steps off her bow onto the wet sand.");
                p.way = p.way == "jump" ? "stay" : p.way;
            }
            return;
        }
        if (!p.left && !p.right || p.look != "raft" || p.spent || p.holds) return;
        if ((p.at - raft.At).magnitude > Reach + 1.5f) { said.Add($"{p.name}'s hand closes on air: the raft is out of reach."); return; }
        if (p.left && p.right) { p.holds = true; said.Add($"{p.name} has both hands on her."); }
        else { p.aboard = true; p.spent = true; said.Add($"{p.name} climbs aboard."); }
    }

    bool Swims(Person p) => isle.Height(p.at) - sea.level < -1.25f;

    void Walk(Person p)
    {
        var way = p.way == "to-raft" ? (raft.At - p.at).magnitude > 2.7f ? (raft.At - p.at).normalized : Vector2.zero : Way(p.way, p.at);
        p.at += way * ((Swims(p) ? 1.2f : Walks) * Dt);
    }

    string Said(int? knocks)
    {
        var o = new List<string> { $"[{(int)clock / 60}:{(int)clock % 60:00} since you landed]" };
        foreach (var p in crew)
        {
            if (p.aboard) { o.Add($"{p.name} stands on the raft. {She(raft.At, 0f, knocks)}"); continue; }
            float far = (p.at - raft.At).magnitude;
            string where = Swims(p) ? "swims" : Up(p.at) < 0f ? "stands in the shallows" : Up(p.at) < 12f ? "stands on the beach" : $"is {Up(p.at):0} m inland among the trees";
            o.Add($"{p.name} {where}{(p.holds ? ", both hands on the raft" : "")}, {far:0} m from the raft. {She(p.at, far, knocks)}");
        }
        return string.Join("\n", o);
    }

    string She(Vector2 at, float far, int? knocks)
    {
        string heard = knocks is > 0 && far < Hears ? $" Her logs knocked {(knocks == 1 ? "once" : knocks + " times")}, and with each wave she slipped a hand's breadth back toward the water." : "";
        if (far > Sees)
        {
            string empty = Up(at) < 12f && (at - edge).magnitude < 25f ? "The sand where the raft was is empty, a smooth furrow running into the water. " : "";
            if (!Seen.InSight(isle, at, raft.At)) return empty + "The raft is not in sight.";
            string side = Along(raft.At, at) > 0f ? "right" : "left";
            return empty + (she.found ? $"Along the shore to the {side}, some {far:0} m off, a mast stands over the beach with a loose sail flapping." : $"Out along the shore to the {side}, some {far:0} m off, a raft's bare mast moves over the water.");
        }
        string lies;
        float along = Along(raft.At, at);
        if (she.found && she.rules.Now == PulledUp.Lies.Up) lies = $"The raft lies up on the sand {(far < 8f ? "beside you" : Mathf.Abs(along).ToString("0") + " m along the shore to the " + (along > 0f ? "right" : "left"))}, her sail loose and flapping.";
        else if (she.round != null) lies = $"The raft floats {Mathf.Max(0f, -Up(raft.At)):0} m off with nobody aboard, going along the shore to the {(along > 0f ? "right" : "left")}, {Mathf.Abs(along):0} m along.";
        else if (she.rules.Now == PulledUp.Lies.Up) lies = "The raft lies quite still up the sand, a groove leading down from her to the water; the waves end below her.";
        else if (she.rules.Now == PulledUp.Lies.Taken) lies = $"The raft has slid off the sand and floats, {Mathf.Max(0f, -Up(raft.At)):0} m off the beach.";
        else if (raft.body.Touching == 0) lies = "The raft floats free, lifting to each wave.";
        else lies = raft.water.Submerged > 0.05f ? "The raft's bow is on the sand, her stern in the water, rocking as waves come in." : "The raft's logs lie on wet sand, small waves running up beside her.";
        return lies + (raft.step.Anchor.Holding ? " Her stone lies on the sand at her bow, on its line." : "") + heard;
    }
}
