using UnityEngine;

// What the log says as the game starts of what this run was asked for: which of the new parts are on and which are off (AllNew.Said; nothing when none is on), and which looks of the sky and the sea are left out (AllLooks.Said; nothing when none is).
public static class AllNewSaid
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Say()
    {
        string said = AllNew.Said(CommandLine.Given);
        if (said != null) Debug.Log(said);
        string looks = AllLooks.Said(CommandLine.Given);
        if (looks != null) Debug.Log(looks);
    }
}
