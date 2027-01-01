// What an island's broken cliffs are made from, asked of whoever knows the island (#1660): which rock, its seed, the ground to spare and the colours of its cliffs and turf. The made islands' and the home island's answer is MadeIslands/CliffsAnswered, handed over as the game loads; an island nobody answers for keeps its own cliffs.
using System.Collections.Generic;
using UnityEngine;

public sealed class CliffsAsked
{
    public string rock;
    public LayerPage page;
    public IMadeGround fine;
    public RockAslant aslant;
    public bool wet;
    public int seed;
    public List<KeptRound> kept;
    public Color cliff, turf;
    public float lee;
    public Vector4[] choked;
    public string workedFile;
    public System.Func<Vector2, bool> leaves, closes;
}

public static class CliffsHanded
{
    public delegate CliffsAsked Answer(IslandPlan plan, int worldSeed, float[] heights, int n, float step, List<Vector2> trees, List<Vector2> palms);

    public delegate IRockAfar FromAfar(IslandPlan plan, int worldSeed);

    sealed class Answers
    {
        public Answer asked;
        public FromAfar seen;
    }

    static Answers answers = new();

    public static void AnsweredBy(Answer by) => System.Threading.Volatile.Write(ref answers, new Answers { asked = by, seen = answers.seen });

    public static void SeenBy(FromAfar by) => System.Threading.Volatile.Write(ref answers, new Answers { asked = answers.asked, seen = by });

    public static void LookedAtFromAfar(IslandPlan plan, int worldSeed)
    {
        if (plan.rockAfar is not { } rock) return;
        rock.Look(() => System.Threading.Volatile.Read(ref answers).seen?.Invoke(plan, worldSeed));
        if (!plan.coarse && !plan.outline) rock.Tell(plan, worldSeed);
    }

    public static CliffsAsked Of(IslandPlan plan, int worldSeed, float[] heights, int n, float step, List<Vector2> trees, List<Vector2> palms) => System.Threading.Volatile.Read(ref answers).asked?.Invoke(plan, worldSeed, heights, n, step, trees, palms);
}
