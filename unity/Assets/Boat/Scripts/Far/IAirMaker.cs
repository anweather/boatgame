using UnityEngine;

// What makes the air where the camera is each frame, for AirInPlay to write (R15): the sky fills it as it is enabled, so the far view asks this and never the sky itself.
public interface IAirMaker
{
    Air AirHere { get; }
    Material Skybox { get; }
}
