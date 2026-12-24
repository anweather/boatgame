using UnityEngine;

// The rim of the ring with one gap told to the sea's shader in the played world (brief 440), only with -ring-isles and only while one is within it or near: the lagoon mirrors it (SeaWalls.hlsl). Away from it the shader has it not compiled in. An island cut in two that is near has the first word (CutWallsInPlay).
public sealed class RingWallsInPlay : MonoBehaviour
{
    RingIslesHanded.Isle told;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        if (RingSwitch.On && RingIslesHanded.Current != null) DontDestroyOnLoad(new GameObject("Ring walls").AddComponent<RingWallsInPlay>().gameObject);
    }

    void Update()
    {
        using var cost = Cost.Of("RingWallsInPlay.Update");
        var eye = Camera.main;
        if (eye == null || Islands.Instance == null) return;
        var isle = RingIslesHanded.Current.Near(Islands.Instance.seed, new Vector2(eye.transform.position.x, eye.transform.position.z), RingWallsPacked.Near);
        if (isle == told) return;
        told = isle;
        if (isle == null)
        {
            SeaWalls.None();
            return;
        }
        var walls = new RingWallsPacked(isle.Shape, 0f);
        SeaWalls.Stand(walls.At(isle.place.centre), walls.by, walls.high, walls.rock, walls.line);
    }
}
