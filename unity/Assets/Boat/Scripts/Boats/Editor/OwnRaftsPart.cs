// The own rafts' scene part (R02): the rafts of one's own the dock's bell brings, stowed until then, and the ship, stowed until the Debug page or the bell lays it.
using UnityEngine;

public class OwnRaftsPart : ScenePart
{
    public override int Order => 910;

    const int OwnRaftsInScene = 5;

    public override void Lay(SceneBuild scene)
    {
        var kit = scene.Get<MaterialLibrary>("materials");
        var ownRafts = new Boat[OwnRaftsInScene];
        for (int i = 0; i < ownRafts.Length; i++)
        {
            ownRafts[i] = BoatsPart.Make(scene, BoatDesign.Raft, new Vector3(-30f - 8f * i, 0f, -20f), kit.looks[(int)KitLook.Log]);
            ownRafts[i].name = OwnRafts.RaftName + " " + (i + 1);
            ownRafts[i].ownRaft = true;
            ownRafts[i].stowedAtStart = true;
        }
        var berth = new GameObject("Own rafts").AddComponent<OwnRafts>();
        berth.rafts = ownRafts;
        berth.ship = BoatsPart.Make(scene, BoatDesign.Ship, new Vector3(-30f, 0f, -60f), kit.looks[(int)KitLook.FreshPlank]);
        berth.ship.stowedAtStart = true;
        berth.ship.gameObject.AddComponent<ShipLook>();
        scene.Networked.AddRange(ownRafts);
        scene.Networked.Add(berth.ship);
    }
}
