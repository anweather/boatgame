// Whether the made islands' gorges stand worn, with their pools, cave, way and rope bridge (#203): off unless the game is started with -worn-gorges; and what such a gorge is made from, asked of whoever knows the island (MadeIslands/GorgesAnswered). An island nobody answers for keeps its own ground.
public static class GorgeSwitch
{
    public const string Asked = "-worn-gorges";

    public static bool On;

    public static bool Worn(bool gorge) => On && gorge;

    public static bool OnIn(string[] args) => args != null && System.Array.IndexOf(args, Asked) >= 0;
}

public static class GorgeHanded
{
    public delegate GorgeGiven Answer(IslandPlan plan, int worldSeed);

    static Answer answer;

    public static void AnsweredBy(Answer by) => System.Threading.Volatile.Write(ref answer, by);

    public static GorgeGiven Of(IslandPlan plan, int worldSeed) => System.Threading.Volatile.Read(ref answer)?.Invoke(plan, worldSeed);
}
