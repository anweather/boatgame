using System;

// How many of the machine's cores the work beside the game may take (LowWork.AtWork): all its threads while a player is held and waits for it, and once one plays only so many as leave a core each to the game's own thread, the one that draws, the driver's and the engine's; -low-threads gives another number, to measure one against another.
public static class CoresLeft
{
    public const string Switch = "-low-threads";
    public const int Fewest = 3, ToThePicture = 4;

    public static int WhilePlayed(int cores) => Math.Max(Fewest, cores - ToThePicture);

    public static void PlayBegins() => LowWork.Threads.AtWork = Math.Clamp((int)CommandLine.Strength(CommandLine.Given, Switch, WhilePlayed(Environment.ProcessorCount)), 1, LowWork.Threads.Count);

    public static void PlayIsAwaited() => LowWork.Threads.AtWork = LowWork.Threads.Count;
}
