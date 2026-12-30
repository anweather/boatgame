using System.Collections.Generic;

// The singers of the old song who live at home, the first who came first (by place when two came on one day), and whether anything that is laid from them is another than it was: asked at every frame, so it makes no list and no text once it holds as many as have come.
public sealed class CameHome
{
    readonly List<int> was = new();
    SongStory of;
    int day, other, turns;
    bool kept;

    public readonly List<int> now = new();

    public List<int> Of(SongStory story)
    {
        if (story == of && story.HomeTurns == turns) return now;
        (of, turns) = (story, story.HomeTurns);
        InOrder(story, now);
        return now;
    }

    public static void InOrder(SongStory story, List<int> into)
    {
        into.Clear();
        foreach (int place in story.Came)
        {
            int k = into.Count;
            while (k > 0 && After(story, into[k - 1], place)) k--;
            into.Insert(k, place);
        }
    }

    static bool After(SongStory story, int a, int b) => story.CameOn(a) != story.CameOn(b) ? story.CameOn(a) > story.CameOn(b) : a > b;

    public bool Same(int day, int other)
    {
        if (!kept || this.day != day || this.other != other || was.Count != now.Count) return false;
        for (int k = 0; k < now.Count; k++)
            if (was[k] != now[k]) return false;
        return true;
    }

    public void Keep(int day, int other)
    {
        (this.day, this.other, kept) = (day, other, true);
        was.Clear();
        was.AddRange(now);
    }
}
