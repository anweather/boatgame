using UnityEngine;

// The walls of the nearest island cut in two told to the sea's shader in the played world (brief 421), only with -cut-isles and only while one is near: the water between them goes dark and mirrors them (SeaWalls.hlsl). Away from them the shader has it not compiled in.
public sealed class CutWallsInPlay : MonoBehaviour
{
    CutIslesHanded.Isle told;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        if (CutSwitch.On && CutIslesHanded.Current != null) DontDestroyOnLoad(new GameObject("Cut walls").AddComponent<CutWallsInPlay>().gameObject);
    }

    void Update()
    {
        using var cost = Cost.Of("CutWallsInPlay.Update");
        var eye = Camera.main;
        if (eye == null || Islands.Instance == null) return;
        var isle = CutIslesHanded.Current.Near(Islands.Instance.seed, new Vector2(eye.transform.position.x, eye.transform.position.z), CutWallsPacked.Near);
        if (isle == told) return;
        told = isle;
        if (isle == null)
        {
            SeaWalls.None();
            return;
        }
        var walls = new CutWallsPacked(isle.Shape);
        SeaWalls.Stand(walls.At(isle.place.centre), walls.by, walls.high, walls.rock, walls.line);
    }
}
