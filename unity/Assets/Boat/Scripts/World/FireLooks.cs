using UnityEngine;

// The fire's looks as any module may ask for them (I26b): the flame's and the smoke's shaders, which the land keeps (the village's) and hands in as it is enabled, so a module that draws a fire without using the land (the valley isle's chemistry) finds them here; null until then.
public static class FireLooks
{
    public static Shader Flame { get; set; }

    public static Shader Smoke { get; set; }
}
