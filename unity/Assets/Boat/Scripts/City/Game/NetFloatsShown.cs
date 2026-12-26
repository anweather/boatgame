using System.Collections.Generic;
using UnityEngine;

// The floats of the net set by the home village's dock (HomeVillageWorks.NetFloatsApart), drawn each on its own so that they ride the sea (NetFloatsRide): they were part of the village's still mesh and stood level in a great wave's face (459). Taken in, as its net is, while a storm is on the village. Moved only while somebody is near.
public sealed class NetFloatsShown : MonoBehaviour
{
    public const float Near = 150f, EveryFrameTo = 30f, Tall = 4f;
    public const int Turns = 4;

    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

    readonly List<(Transform drawn, Vector2 rest, float ground)> floats = new();
    System.Func<Vector2, float> sea;
    public System.Func<bool> takenIn;
    bool inNow;
    readonly Plane[] planes = new Plane[6];
    Bounds all;

    public static NetFloatsShown Begin(Transform root, HomeVillagePlan plan)
    {
        var go = new GameObject("The net's floats");
        go.transform.SetParent(root, false);
        var shown = go.AddComponent<NetFloatsShown>();
        shown.sea = p => shown.theSea.HeightAt(new Vector3(p.x, 0f, p.y));
        foreach (var (recipe, rest) in HomeVillageWorks.NetFloatsApart(plan))
        {
            var mesh = KitMesh.Made();
            mesh.Add(recipe, Vector3.zero, Quaternion.identity);
            var drawn = KitDrawn.Draw(go.transform, "Float", mesh, false);
            drawn.localPosition = rest;
            if (shown.floats.Count == 0) shown.all = new Bounds(drawn.position, Vector3.one * Tall);
            shown.all.Encapsulate(new Bounds(drawn.position, Vector3.one * Tall));
            shown.floats.Add((drawn, new Vector2(drawn.position.x, drawn.position.z), plan.Ground(new Vector2(rest.x, rest.z)) + root.position.y));
        }
        return shown;
    }

    void LateUpdate()
    {
        using var cost = Cost.Of("NetFloatsShown.LateUpdate");
        var cam = Camera.main;
        if (cam == null || floats.Count == 0 || !theSea.Here) return;
        var eye = cam.transform.position;
        if ((new Vector2(eye.x, eye.z) - floats[0].rest).sqrMagnitude > Near * Near) return;
        bool now = takenIn != null && takenIn();
        if (now != inNow)
            foreach (var f in floats) f.drawn.gameObject.SetActive(!now);
        inNow = now;
        if (now) return;
        GeometryUtility.CalculateFrustumPlanes(cam, planes);
        if (!GeometryUtility.TestPlanesAABB(planes, all)) return;
        bool each = GameClock.Scripted || all.SqrDistance(eye) < EveryFrameTo * EveryFrameTo;
        for (int k = each ? 0 : GameClock.Frame % Turns; k < floats.Count; k += each ? 1 : Turns)
        {
            var (drawn, rest, ground) = floats[k];
            var (at, turn) = NetFloatsRide.Lies(rest, sea, ground);
            drawn.SetPositionAndRotation(at, turn);
        }
    }
}
