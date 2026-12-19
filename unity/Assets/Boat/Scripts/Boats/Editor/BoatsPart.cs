// The boats' scene part (R02): the boats at the start, the raft alone for now (the user, 2026-11-14: the water, the weather and the effects got right round one boat before the other designs come back; RaftOnly false brings them back) with the test's motor canoe beside it, and the village's canoe stowed with its outrigger float lashed on. Make lays one boat with the building kit's looks; PutWater the bilge's and the hull mask's materials a scene's boats share.
using UnityEngine;
using static SceneKit;

public class BoatsPart : ScenePart
{
    public override int Order => 800;

    static readonly bool RaftOnly = true;

    static Material NoSkyIn(Material m)
    {
        m.SetFloat("_EnvironmentReflections", 0f);
        m.EnableKeyword("_ENVIRONMENTREFLECTIONS_OFF");
        return m;
    }

    public override void Lay(SceneBuild scene)
    {
        var kit = scene.Get<MaterialLibrary>("materials");
        PutWater(scene);
        var wood = kit.looks[(int)KitLook.Pole];
        var planking = kit.looks[(int)KitLook.FreshPlank];
        var bark = kit.looks[(int)KitLook.Log];
        var boats = RaftOnly ? new[]
        {
            Make(scene, BoatDesign.Raft, new Vector3(0f, 0f, 0f), bark),
            Make(scene, BoatDesign.MotorCanoe, new Vector3(7f, 0f, 0f), wood),
            Make(scene, BoatDesign.Canoe, new Vector3(-14f, 0f, 0f), wood),
        } : new[]
        {
            Make(scene, BoatDesign.Canoe, new Vector3(0f, 0f, 0f), wood),
            Make(scene, BoatDesign.Raft, new Vector3(-22f, 0f, -4f), bark),
            Make(scene, BoatDesign.Longship, new Vector3(28f, 0f, -8f), planking, kit.looks[(int)KitLook.Pole]),
            Make(scene, BoatDesign.Canoe, new Vector3(3.2f, 0f, 0f), wood),
            Make(scene, Named(BoatDesign.Canoe, "Outrigger canoe"), new Vector3(-10f, 0f, 6f), wood),
        };
        if (RaftOnly)
        {
            boats[2].name = CanoeYard.CanoeName;
            boats[2].stowedAtStart = true;
            var floatAt = boats[2].transform.position + LashPlan.OutriggerAt(BoatDesign.Canoe);
            var lashing = Make(scene, BoatDesign.Float, floatAt, wood).gameObject.AddComponent<LashedAtStart>();
            lashing.to = boats[2];
            lashing.beams = LashPlan.OutriggerBooms;
        }
        if (!RaftOnly)
        {
            boats[3].name = "Second canoe";
            var outrigger = Make(scene, BoatDesign.Float, new Vector3(-12.1f, 0f, 6.2f), wood);
            var lash = outrigger.gameObject.AddComponent<LashedAtStart>();
            lash.to = boats[4];
            lash.beams = 2;
        }
        scene.Put("boats", boats);
        scene.Networked.AddRange(boats);
    }

    public static void PutWater(SceneBuild scene)
    {
        scene.Put("bilge", Mat("Bilge water", Kit(), new Color(0.12f, 0.22f, 0.22f), smoothness: 0.9f));
        scene.Put("bilge below", NoSkyIn(Mat("Bilge water below a deck", Kit(), new Color(0.03f, 0.04f, 0.035f), smoothness: 0.45f)));
        scene.Put("mask", Mat("Hull mask", Shader.Find("Boat/Hull Mask"), Color.white));
    }

    public static Boat Make(SceneBuild scene, BoatDesign design, Vector3 at, Material hull, Material trim = null)
    {
        var kit = scene.Get<MaterialLibrary>("materials");
        var go = new GameObject(design.name);
        go.transform.position = at;
        go.AddComponent<Rigidbody>();
        go.AddComponent<Hull>();
        var boat = go.AddComponent<Boat>();
        boat.design = design;
        boat.hullMaterial = hull;
        boat.sailMaterial = kit.looks[(int)KitLook.Sail];
        boat.trimMaterial = trim != null ? trim : kit.looks[(int)KitLook.Sealed];
        boat.ropeMaterial = kit.looks[(int)KitLook.Rope];
        boat.waterMaterial = scene.Get<Material>("bilge");
        boat.belowDeckWaterMaterial = scene.Get<Material>("bilge below");
        boat.maskMaterial = scene.Get<Material>("mask");
        return boat;
    }

    static BoatDesign Named(BoatDesign d, string name)
    {
        d.name = name;
        return d;
    }
}
