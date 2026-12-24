using UnityEngine;

// The old song on the crossing (#1631): the lore keeper sings the one line she has at dusk, over and over with rests between; the first evening she is alone in it, and from the second the others hum it with her, a few and then more. When a singer who had a piece of it lives with them, the one who came first sings, the piece they brought, and she hums with the others from the first evening. Nothing said, no music but hers. Worked out from the hour and how many evenings they have been at sea, so every machine has the same mouths moving.
public static class CrossingSong
{
    public const float From = 19f, To = 20.4f, Rests = 3.5f, HumsSoft = 0.45f;

    static readonly int[] hums = { HomeCast.Nel, HomeCast.Zer, HomeCast.Kas, HomeCast.Vikir, HomeCast.Nek, HomeCast.Neth, HomeCast.Pogok, HomeCast.Loth, HomeCast.Viri, HomeCast.Famer };

    public static float Round(int line) => FireSong.Breath + FireSong.LineSeconds(line) + Rests;

    public static int Humming(int evening) => evening <= 0 ? 0 : Mathf.Min(hums.Length, 2 + 3 * evening);

    public static bool Hums(int who, int evening)
    {
        int k = System.Array.IndexOf(hums, who);
        return k >= 0 && k < Humming(evening);
    }

    public static bool At(float hour, float secondsAnHour, int line, out int round, out float since)
    {
        float t = (hour - From) * secondsAnHour;
        round = Mathf.FloorToInt(t / Round(line));
        since = t - round * Round(line);
        return hour >= From && hour < To && (round + 1) * Round(line) <= (To - From) * secondsAnHour;
    }

    public static int Leads(int singers) => singers > 0 ? CarryPlan.People : CarryPlan.Sings;

    public static bool HumsIn(int who, int evening, int singers) => singers > 0 ? CarryPlan.Guest(who) ? who > CarryPlan.People : who == CarryPlan.Sings || Hums(who, evening) : Hums(who, evening);

    public static float? Mouth(int who, float hour, float secondsAnHour, int line, int evening, int singers = 0)
    {
        int leads = Leads(singers);
        if (who != leads && !HumsIn(who, evening, singers) || !At(hour, secondsAnHour, line, out int round, out float since)) return null;
        if (who != leads && round == 0) return null;
        float open = FireSong.Mouth(line, since - FireSong.Breath);
        return who == leads ? open : open * HumsSoft * 0.4f;
    }
}
