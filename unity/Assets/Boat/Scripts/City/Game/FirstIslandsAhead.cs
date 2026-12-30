using System.Linq;
using UnityEngine;

// The build's own run that makes the first islands' files (FirstIslandsKept): begun once the scene is there, on the workers, and said in the log when all are written, which is what tools/make/island-files.mjs waits for.
public static class FirstIslandsAhead
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        if (!int.TryParse(CommandLine.After(FirstIslandsKept.Flag), out int many) || IslandPlan.Source is not MadeIslands source) return;
        double from = GameClock.WorkerSeconds;
        LowWork.Run(() =>
        {
            try
            {
                var which = FirstIslandsKept.Nearest(source, Islands.FirstSeed, many);
                FirstIslandsKept.Keep(source, Islands.FirstSeed, which);
                Debug.Log($"ISLANDS kept ahead: {string.Join(", ", which.Select(p => p.key))}, in {GameClock.WorkerSeconds - from:0.0} s");
            }
            catch (System.Exception e) { Debug.LogException(e); }
        });
    }
}
