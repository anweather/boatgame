using UnityEngine;

// The scripted player (ScriptedPlayer) in the town in the caps (-cap-town-try <file>): once the town is laid it does what the file says in the town's own metres. tools/measure/city/cap-town-try.mjs writes such files and reads the answers.
public sealed class CapTownTried : ScriptedPlayer
{
    public const string Flag = "-cap-town-try";

    protected override Vector3 Corner => CapTownInWorld.Corner;

    protected override bool Ready => CapTownInWorld.Instance != null && CapTownInWorld.Instance.Laid && !CapTownInWorld.Instance.Arriving;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        if (!(SwitchValue.After(Flag) is { } file) || !CapTownInWorld.On) return;
        new GameObject("The town in the caps tried").AddComponent<CapTownTried>().file = file;
    }
}
