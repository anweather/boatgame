using UnityEngine;

// The trodden ground (-trodden-ground, one of the new parts everybody has, D66): a place's one small map handed to the ground's shader and what lies loose laid on it. Wet is the rain's: x how soaked the open ground is, y how full its hollows stand, z how far the ways have dried from their middles; whoever knows the weather sets it, and until then it is dry; the shader's w says the look is on, and keeps the path kit's dark line under the grass's edge off paths that cross bare sand.
public static class TroddenLook
{
    public const string Flag = "-trodden-ground";

    public static bool Shown = CommandLine.Has(Flag);

    public static Vector3 Wet = Vector3.zero;
}
