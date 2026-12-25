// The boats' scene part (R02): the physics step, finer than Unity's default, for the light canoe on short waves.
using UnityEditor;
using UnityEngine;

public class BoatPhysicsPart : ScenePart
{
    public override int Order => 100;

    public override void Lay(SceneBuild scene)
    {
        GameClock.PhysicsStep = 1f / 80f;
        var timeManager = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TimeManager.asset")[0];
        EditorUtility.SetDirty(timeManager);
    }
}
