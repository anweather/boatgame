using UnityEngine;

// One line in the log as the game starts, saying which of the new parts are on and which are off (AllNew.Said); none when none is on.
public static class AllNewSaid
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Say()
    {
        string said = AllNew.Said(CommandLine.Given);
        if (said != null) Debug.Log(said);
    }
}
