// How long a file another program holds is asked for again, as a virus scanner holds one just written: a few times with a short rest between, a fifth of a second in all, so nobody sees it; what is not there at all is not waited for. The saves (FileSaveStore) and the launcher's choices (tools/update/Launcher/Choices.cs) ask by it.
public static class HeldFile
{
    public const int Tries = 5;

    public const int RestMilliseconds = 40;

    public static bool AskedAgain(int tried, bool gone)
    {
        if (gone) return false;
        return tried < Tries;
    }
}
