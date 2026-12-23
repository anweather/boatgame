// When the great storm that ruins the village is due (docs/design/studies/ship-to-the-door.md, behind -song-in-pieces), from what the crew has done and heard and never from a clock: once it knows the two lines that say where to sail and has stood at the Evening Door, in whichever order, and has come home to tell of it. A crew that has the whole song and has come home twice since without having gone is given it too. SongKeeping gives it that same evening, after the song, with somebody of the crew ashore at home; so nobody loses a village they have not found another for, and everybody sees it come.
public static class RuinBegins
{
    public const int CallsWithTheSongWhole = 3;

    public static bool Now(SongStory story) => story.Heard.SaysWhereToSail && story.SeenTheDoor || story.Heard.Whole && story.CallsWithItWhole >= CallsWithTheSongWhole;
}
