// What hands did with the animals ashore, kept for islands that come to stand here later and for a friend who joins (AshoreKept): heard from everybody, told whole to who comes late, forgotten when another world is opened, and each player's own when the host is gone and one's number changes.
public partial class AshoreAnimals
{
    static readonly AshoreKept kept = new();

    public static string Kept => kept.Text;

    public static void AsTold(string text)
    {
        kept.Takes(text);
        if (Instance == null) return;
        foreach (var isle in Instance.isles.Values) isle.anew = true;
    }

    public static void AnotherSave()
    {
        AsTold("");
        if (Shared.Together && Shared.Keeper) Shared.Send.AshoreText("");
    }

    public static void Becomes(int was, int now) => kept.Becomes(was, now);

    public static void Heard(AshoreTold told)
    {
        kept.Hears(told);
        if (Instance != null && Instance.isles.TryGetValue(told.island, out var isle)) isle.told.Add(told);
    }

    static void IsTold(Isle isle)
    {
        if (isle.anew) isle.life.Anew(kept.Of(isle.key));
        else
            foreach (var told in isle.told) isle.life.Told(told);
        isle.anew = false;
        isle.told.Clear();
    }

    static void IAmAnother(Isle isle)
    {
        if (isle.me == Shared.Me) return;
        if (!Shared.Crew) isle.life.Becomes(isle.me, Shared.Me, isle.crew);
        isle.me = Shared.Me;
    }
}
