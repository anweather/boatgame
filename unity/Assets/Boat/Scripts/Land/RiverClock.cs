using UnityEngine;

// The clock the water of the rivers and the brooks runs by (_RiverClock, Boat/River Water): set once a frame by whichever of them is raised (#1756, #1819).
public static class RiverClock
{
    static readonly int Id = Shader.PropertyToID("_RiverClock");

    public static void Tick() => Shader.SetGlobalFloat(Id, (float)(GameClock.Now % 3600.0));
}
