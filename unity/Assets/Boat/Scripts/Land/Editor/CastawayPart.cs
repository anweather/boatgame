// The start's scene part (R02, Land/Castaway): how a played game begins, wrecked on the island east of the village with a raft to build, and washing up.
using UnityEngine;

public class CastawayPart : ScenePart
{
    public override int Order => 1310;

    public override void Lay(SceneBuild scene)
    {
        var looks = scene.Get<MaterialLibrary>("materials").looks;
        var castaway = new GameObject("Castaway").AddComponent<Castaway>();
        castaway.bark = looks[(int)KitLook.Log];
        castaway.cloth = looks[(int)KitLook.Cloth];
        castaway.wood = looks[(int)KitLook.FreshPlank];
        castaway.gameObject.AddComponent<WashUp>();
    }
}
