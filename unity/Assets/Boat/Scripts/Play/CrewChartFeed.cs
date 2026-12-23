using System.Collections.Generic;
using UnityEngine;

// What feeds the crew's chart, as plain sums (out of CrewChart, R47): how far the air lets the eyes see, the slowest kind of boat the crew sails, where and how high each player's eyes look from, whether a player stands ashore and has just stepped off a boat (a landing), whether it walks in the home village (a visit), whose way the arrow on this machine's sheet shows (its own player's, unless only a mate holds the chart), and which boat the crew was last on, for the one track an older save kept (#1665); CrewChart gathers the players and the boats, keeps the clock and writes these into the chart.
public sealed class CrewChartFeed
{
    public const float AshoreOver = 0.3f;

    readonly Dictionary<int, bool> wasAboard = new();

    public static float SeeMetres(bool skyHere, float humidity, float seeHere)
    {
        float see = Air.ReachIn(humidity) * Mathf.Log(5f);
        return skyHere ? Mathf.Min(see, seeHere) : see;
    }

    public static AskBoat KindOf(BoatDesign design) => design.levels ? AskBoat.Ship : design.awash ? AskBoat.Raft : AskBoat.Canoe;

    public static AskBoat? Slower(AskBoat? slowest, AskBoat kind) => slowest.HasValue ? BoatPace.Slower(slowest.Value, kind) : kind;

    public static Vector2 Flat(Vector3 at) => new(at.x, at.z);

    public static float LooksFrom(float eyeY, float level) => Mathf.Max(0.5f, eyeY - level);

    public static bool Ashore(bool aboard, bool inWater, float feetY, float level) => !aboard && !inWater && feetY > level + AshoreOver;

    public bool Landed(int who) => wasAboard.TryGetValue(who, out bool was) && was;

    public void Was(int who, bool ashore) => wasAboard[who] = !ashore;

    public static bool Holds(bool iHold, bool mateHolds) => iHold || !mateHolds;

    public static string LastOn(string aboard, Vector2 end, IEnumerable<(string name, Vector2 at)> afloat)
    {
        if (!string.IsNullOrEmpty(aboard)) return aboard;
        string nearest = null;
        float least = float.MaxValue;
        foreach (var (name, at) in afloat)
        {
            float off = World.Distance(at, end);
            if (off >= least) continue;
            least = off;
            nearest = name;
        }
        return nearest;
    }

    public static bool InVillage(IslandPlan plan, bool villageHere, Vector2 at) => villageHere && plan.villageRound > 0f && (at - plan.village).magnitude < plan.villageRound;

    public const int NewHomeKey = 2;
    public const float NewHomeRound = 60f;

    public static Vector2Int VillageAt(IslandPlan plan) => new(Mathf.RoundToInt(plan.village.x), Mathf.RoundToInt(plan.village.y));
}
