// The boat workbench's scene part (C179, BoatWorkbenchPlan, ModuleScenes' "BoatWorkbench"): every vessel on its own mooring in a row on the calm sea (the start raft, a raft of one's own, the village canoe with its float lashed on, the motor canoe, the ship with her look, the wreck laid still), a plank dock on piles across the small boats' bows (WorkbenchDock), each boat by BoatsPart.Make with the building kit's looks (the camera that looks at them is WorkbenchEyePart's). No islands, village, player or net.
using UnityEngine;

public class BoatWorkbenchPart : ScenePart
{
    public override int Order => 800;

    public override bool Wanted => false;

    public override void Lay(SceneBuild scene)
    {
        var kit = scene.Get<MaterialLibrary>("materials");
        BoatsPart.PutWater(scene);
        var wood = kit.looks[(int)KitLook.Pole];
        var bark = kit.looks[(int)KitLook.Log];
        new GameObject("Dock").AddComponent<WorkbenchDock>();
        foreach (var v in BoatWorkbenchPlan.All)
        {
            var at = BoatWorkbenchPlan.Berth(v);
            if (v == BoatWorkbenchPlan.Vessel.Wreck)
            {
                var wreck = new GameObject(BoatWorkbenchPlan.NameOf(v)).AddComponent<WreckStill>();
                wreck.transform.position = at + Vector3.down * 0.12f;
                continue;
            }
            var boat = v switch
            {
                BoatWorkbenchPlan.Vessel.StartRaft or BoatWorkbenchPlan.Vessel.OwnRaft => BoatsPart.Make(scene, BoatDesign.Raft, at, bark),
                BoatWorkbenchPlan.Vessel.VillageCanoe => BoatsPart.Make(scene, BoatDesign.Canoe, at, wood),
                BoatWorkbenchPlan.Vessel.MotorCanoe => BoatsPart.Make(scene, BoatDesign.MotorCanoe, at, wood),
                _ => BoatsPart.Make(scene, BoatDesign.Ship, at, kit.looks[(int)KitLook.FreshPlank]),
            };
            boat.name = BoatWorkbenchPlan.NameOf(v);
            boat.ownRaft = v == BoatWorkbenchPlan.Vessel.OwnRaft;
            if (v == BoatWorkbenchPlan.Vessel.Ship) boat.gameObject.AddComponent<ShipLook>().byRole = true;
            var mooring = boat.gameObject.AddComponent<Mooring>();
            mooring.place = at;
            if (v == BoatWorkbenchPlan.Vessel.VillageCanoe)
            {
                var lashing = BoatsPart.Make(scene, BoatDesign.Float, at + LashPlan.OutriggerAt(BoatDesign.Canoe), wood).gameObject.AddComponent<LashedAtStart>();
                lashing.name = "Village canoe's float";
                lashing.to = boat;
                lashing.beams = LashPlan.OutriggerBooms;
            }
        }
    }
}
