// One evening's log told plainly, minute by minute: the played minute, the world's day and hour, and what happened.
using System.Text;

public static class EveningLog
{
    public static string Of(Evening e)
    {
        var sb = new StringBuilder($"# Seed {e.seed}: a {e.crew} crew, {(e.players == 1 ? "one player alone" : "two players")}\n\n");
        foreach (var (played, world, text) in e.log)
        {
            double hours = world / GameDay.Seconds * 24.0 + PaceSettings.NewWorldHour;
            int m = (int)(played / 60.0);
            sb.Append($"- **{m / 60}:{m % 60:00}** (day {(int)(hours / 24.0) + 1}, {(int)(hours % 24.0):00}:{(int)(hours * 60.0 % 60.0):00}) {text}\n");
        }
        return sb.ToString();
    }
}
