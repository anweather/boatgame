using System.Collections.Generic;
using UnityEngine;

// How the raft becomes a home (#1656, behind -raft-made): her eight steps as data, each with what a crew did to get it, what it is for in play (or that it is for nothing), what it is lashed to, the room it takes on her deck and what it must leave free; the small things the cities and friends give; and which of them she has.
public enum RaftStep { MatAndBox, CargoRack, Shelter, Lamp, FishLine, PaintedSail, CarvedPost, SmallThings }

public enum RaftGift { WhaleRib, SheepBell, BlackMirror, SaltLump, PearlEye, CrabFloat, GlowCap, FeatherVane, ShipBell, ShellString }

public readonly struct RaftRoom
{
    public readonly Vector3 lo, hi;

    public RaftRoom(Vector3 lo, Vector3 hi)
    {
        this.lo = lo;
        this.hi = hi;
    }

    public bool Holds(Vector3 p, float slack = 0f) => p.x >= lo.x - slack && p.x <= hi.x + slack && p.y >= lo.y - slack && p.y <= hi.y + slack && p.z >= lo.z - slack && p.z <= hi.z + slack;

    public bool Meets(RaftRoom o) => lo.x < o.hi.x && o.lo.x < hi.x && lo.y < o.hi.y && o.lo.y < hi.y && lo.z < o.hi.z && o.lo.z < hi.z;
}

public sealed class RaftStepPlan
{
    public RaftStep step;
    public string name, earned, use, lashed, leavesFree;
    public bool playUse;
    public int evening;
    public RaftRoom[] rooms;
}

public static class RaftSteps
{
    public const string Flag = "-raft-made";

    public static bool On = CommandLine.Has(Flag);

    static int? shown;

    public static int Shown
    {
        get => shown ??= CountOf(CommandLine.Given);
        set => shown = value;
    }

    public static int CountOf(string[] args)
    {
        int at = System.Array.IndexOf(args, Flag);
        return at >= 0 && at + 1 < args.Length && int.TryParse(args[at + 1], out int n) ? Mathf.Clamp(n, 0, All.Length) : All.Length;
    }

    public const float SideIn = 0.69f, SideOut = 1.35f, SideAft = -1.92f, SideFore = -0.34f, ShelfHigh = 0.34f, CargoHigh = 0.88f;
    public const float EavesHigh = 1.24f, CrownHigh = 1.62f, HutIn = 0.56f, HutOut = 1.45f, HutAft = -1.98f, HutFore = -0.27f;
    public const float LampX = 1.1f, LampZ = -1.93f, LampPole = 2.2f, LampHangs = 1.86f, LineHigh = 1.62f, LineX = -0.5f;
    public const float PostHigh = 0.42f, PostZ = 1.8f;

    static RaftRoom R(float x0, float y0, float z0, float x1, float y1, float z1) => new(new Vector3(x0, y0, z0), new Vector3(x1, y1, z1));

    public static readonly RaftRoom Box = R(0.49f, 0f, 0.42f, 0.85f, 0.32f, 1f), Cask = R(-0.9f, 0f, 0.4f, -0.52f, 0.38f, 1f), Mat = R(-0.34f, -0.02f, -1.14f, 0.36f, 0.02f, 1.12f);

    public static readonly RaftStepPlan[] All =
    {
        new()
        {
            step = RaftStep.MatAndBox, evening = 1, name = "a woven mat and a first box", playUse = true,
            earned = "The village gives the mat for the crew's first job; the box is the wreck's own, found on the beach where she broke.",
            use = "What is laid in the box stays through a storm without a lashing. The mat is for nothing but bare feet.",
            lashed = "The mat to both cross beams at its ends; the box to the fourth and fifth logs, forward of the starboard oar.",
            leavesFree = "Both oars' looms, the spare spar beside it and the starboard sheet, which passes outside the box.",
            rooms = new[] { Mat, Box },
        },
        new()
        {
            step = RaftStep.CargoRack, evening = 1, name = "the cargo rack", playUse = true,
            earned = "Bought at the village's stall after two jobs: 60 bronze.",
            use = "She carries 420 kg and not 150: seven logs and not two.",
            lashed = "Its six feet to the two starboard logs, its shelf a hand and a half over the deck, so a sea runs under it.",
            leavesFree = "The starboard sheet, which runs under the shelf; the oar ahead of it; the helm's sight, for no cargo stands as high as an eye.",
            rooms = new[] { R(SideIn - 0.03f, -0.2f, SideAft, SideOut + 0.05f, CargoHigh, SideFore) },
        },
        new()
        {
            step = RaftStep.Shelter, evening = 2, name = "the shelter with its water cask", playUse = true,
            earned = "Bought at the village's stall: 90 bronze, and six bundles of flax the crew cut.",
            use = "Water for hops of 14 km and not 8, and rain kept off who sits in it.",
            lashed = "Its six posts to the two port logs, across from the rack; the cask to the second and third logs, forward of the port oar.",
            leavesFree = "The way down her middle; the peg, reached under its open side; the other sheet, which runs under its floor; the helm's sight to port, under its eaves.",
            rooms = new[] { R(-SideOut - 0.05f, -0.2f, SideAft, -SideIn + 0.03f, EavesHigh, SideFore), R(-HutOut - 0.06f, EavesHigh - 0.14f, HutAft - 0.06f, -HutIn + 0.05f, CrownHigh + 0.14f, HutFore + 0.05f), Cask },
        },
        new()
        {
            step = RaftStep.Lamp, evening = 2, name = "a lamp on a pole", playUse = true,
            earned = "Given by the first people the crew reached land with after dark, so that the next time they are seen coming.",
            use = "Her deck is lit, and a friend's raft or a shore sees her a long way off at night.",
            lashed = "Its pole to the outer starboard log at her stern.",
            leavesFree = "It stands behind and above whoever steers, so it never shines in their eyes.",
            rooms = new[] { R(LampX - 0.32f, 0f, LampZ - 0.14f, LampX + 0.14f, LampPole + 0.35f, LampZ + 0.14f) },
        },
        new()
        {
            step = RaftStep.FishLine, evening = 3, name = "a line of drying fish", playUse = true,
            earned = "The crew's own work: fish they caught, split and hung on a line from the lamp's pole to a short one.",
            use = "A split fish hung a dry day keeps for a week, where a fresh one is bad in 90 minutes.",
            lashed = "Its short pole to the third log at her stern, the other end to the lamp's pole.",
            leavesFree = "The steering oar swings under it, and astern is seen under it: no fish hangs as low as an eye.",
            rooms = new[] { R(LineX - 0.05f, 0f, LampZ - 0.05f, LineX + 0.05f, LineHigh + 0.1f, LampZ + 0.05f), R(LineX, 1.13f, LampZ - 0.1f, LampX, LineHigh + 0.1f, LampZ + 0.1f) },
        },
        new()
        {
            step = RaftStep.PaintedSail, evening = 3, name = "the painted sail", playUse = true,
            earned = "Two pots of dye brought from a city that makes it, and the sail laid on a beach for the crew to paint.",
            use = "Friends know her by her mark from as far as her sail is seen.",
            lashed = "Nothing: it is in the cloth.",
            leavesFree = "The sail is as it was, to the thread.",
            rooms = new RaftRoom[0],
        },
        new()
        {
            step = RaftStep.CarvedPost, evening = 4, name = "the carved post at her bow", playUse = false,
            earned = "Cut by a carver for a crew that came back: the third time they sail in to the same place.",
            use = "Honestly none. It is the anchor's own post, made worth looking at.",
            lashed = "It takes the place of the anchor's post, between her two middle logs; the anchor's line is still made fast at its waist.",
            leavesFree = "The anchor's line; the foot of the sail, which sweeps the whole bow as it fills: so the post is cut low, a bird with its neck stretched out ahead.",
            rooms = new[] { R(-0.14f, 0f, PostZ - 0.14f, 0.14f, PostHigh, PostZ + 0.5f) },
        },
        new()
        {
            step = RaftStep.SmallThings, evening = 2, name = "the small things people gave", playUse = false,
            earned = "One from each city or friend, for the thing done there that they tell about.",
            use = "None but one: the feathers show the wind at the helm's back. The rest are to be asked about.",
            lashed = "Each to something she already has: a roof, a pole, a rail, the post.",
            leavesFree = "Nothing hangs between an eye and the sea.",
            rooms = new RaftRoom[0],
        },
    };

    public static RaftStepPlan Of(RaftStep step) => System.Array.Find(All, p => p.step == step);

    public static readonly (RaftGift gift, string from, string where)[] Gifts =
    {
        (RaftGift.WhaleRib, "the city built of a whale's bones", "bent over the shelter's fore end, its ridge's first rafter"),
        (RaftGift.SheepBell, "the city on the chalk hills", "under the rack's inner rail"),
        (RaftGift.BlackMirror, "the city under the smoking cone", "on the shelter's back wall, a round of black glass"),
        (RaftGift.SaltLump, "the white city of salt", "in a net at the shelter's fore corner"),
        (RaftGift.PearlEye, "the city on the giant's back", "in the carved post's head, its two eyes"),
        (RaftGift.CrabFloat, "the city on stilts", "on the rack's aft corner, a crab pot's three floats"),
        (RaftGift.GlowCap, "the town in the caps", "over the lamp, its shade"),
        (RaftGift.FeatherVane, "the city of the birds' mountain", "at the head of the lamp's pole; it shows the wind"),
        (RaftGift.ShipBell, "the city of lashed hulks", "on the lamp's pole, a small ship's bell"),
        (RaftGift.ShellString, "a friend at home", "along the shelter's inner eave"),
    };
}

public sealed class RaftDressed
{
    public readonly HashSet<RaftStep> steps = new();
    public readonly HashSet<RaftGift> gifts = new();
    public float daysAfloat, matDays;
    public float cargo = 1f;
    public bool blindDown;
    public float boom = 75f, fill = 0.75f, helm = 0f;
    public int mark, fish = 9;
    public float seaOverDeck, waterline = RaftSea.Waterline(0f);

    public bool Has(RaftStep s) => steps.Contains(s);

    public bool Has(RaftGift g) => Has(RaftStep.SmallThings) && gifts.Contains(g);

    public static RaftDressed After(int steps, float days = 0f)
    {
        var d = new RaftDressed { daysAfloat = days, matDays = days };
        for (int i = 0; i < steps && i < RaftSteps.All.Length; i++) d.steps.Add(RaftSteps.All[i].step);
        if (d.Has(RaftStep.SmallThings))
            foreach (var g in RaftSteps.Gifts) d.gifts.Add(g.gift);
        return d;
    }
}
