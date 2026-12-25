using System.Collections.Generic;
using UnityEngine;

// The raft's dressing from a way off (#1647): past From metres its three dozen looks, each a draw, give way to one mesh in one material with each look's mean colour, the same shapes to the last corner; back again a little nearer. What is out of sight is left enabled and not drawn (forceRenderingOff), as the ship's (ShipMadeShown), so the boat's stand-ins count her the same.
public sealed class RaftMadeAfar : MonoBehaviour
{
    public const float From = 30f, Back = 27f;

    List<MeshRenderer> near;
    MeshRenderer one;
    bool afar;

    public static void Hang(Transform root, List<MeshRenderer> near, MeshRenderer one)
    {
        if (one == null) return;
        var made = root.gameObject.AddComponent<RaftMadeAfar>();
        (made.near, made.one) = (near, one);
    }

    void LateUpdate()
    {
        using var cost = Cost.Of("RaftMadeAfar.LateUpdate");
        var cam = Camera.main;
        if (cam == null || one == null) return;
        bool now = (cam.transform.position - transform.position).sqrMagnitude > (afar ? Back * Back : From * From);
        if (now == afar) return;
        afar = now;
        one.forceRenderingOff = !afar;
        foreach (var r in near) if (r != null) r.forceRenderingOff = afar;
    }
}
