using UnityEngine;

// The air written into the drawing each frame (B166, R15, unity/docs/sky-and-light.md "The air"): late in each frame, after the air's maker (the sky, IAirMaker) has made the air where the camera is and the water has said whether the eye is under it (Underwater), the air and the world's shape (_WorldShape, the pace's radius dial, B175) go to AirShown, the one writer of the air into the drawing, and the camera culls by the bent world (BentCulling, F27). Sky adds it to its own object and makes itself the maker.
[ExecuteAlways]
[DefaultExecutionOrder(1000)]
public class AirInPlay : MonoBehaviour
{
    public static IAirMaker Maker { get; set; }

    public static Air Written { get; private set; }

    void LateUpdate()
    {
        using var cost = Cost.Of("AirInPlay.LateUpdate");
        var maker = Maker;
        if (maker == null) return;
        var air = maker.AirHere;
        var water = FarFaces.Water;
        if (water != null && water.Showing) air = air.Under(water.Level, water.Density);
        Written = air;
        AirShown.Write(air, WorldShapes.Now.ForShaders, maker.Skybox);
        BentCulling.Cull(Camera.main, WorldShapes.Now);
    }

    void OnDisable() => AirShown.Off();
}
