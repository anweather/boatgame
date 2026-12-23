using System.Collections.Generic;
using UnityEngine;

// A resin tree of the forest island (B150, B152) where an empty hand can gather a lump of its resin from the scored bark: on the tree's trunk, as Islands raises it with the forest, with the lumps it has left by the world's clock (counted on the flax's list of pulls, Haul.ResinStand).
public interface IGathered
{
    long Island { get; }
    int Index { get; }
}

public class ResinTree : MonoBehaviour, IGathered
{
    public static readonly List<ResinTree> All = new();

    public long Island { get; set; }
    public int Index { get; set; }
    public float Radius { get; set; }
    public int Left => Flax.Left(Island, Haul.ResinStand(Index));

    public Vector3 Look(Vector3 eye)
    {
        var foot = transform.position;
        var to = new Vector3(eye.x - foot.x, 0f, eye.z - foot.z);
        to = to.sqrMagnitude > 1e-4f ? to.normalized : Vector3.forward;
        return foot + Vector3.up * Haul.ResinHeight + to * Radius;
    }

    void OnEnable() => All.Add(this);

    void OnDisable() => All.Remove(this);
}
