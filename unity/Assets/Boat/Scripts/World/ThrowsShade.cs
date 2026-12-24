using System;
using System.Threading.Tasks;
using UnityEngine;

// A drawn thing that throws a shade by lamplight (-shade-by-lamplight, #1739): the plain shapes that stand in for it, found once on a worker and standing in this object's own frame as long as it is there, so they sail, swing and go with it. Off nothing is made.
public sealed class ThrowsShade : MonoBehaviour
{
    Task<ShadeShape[]> found;
    bool stands;

    public static void On(GameObject thing, Func<ShadeShape[]> shapes)
    {
        if (LampShades.Switched) thing.AddComponent<ThrowsShade>().found = LowWork.Run(shapes);
    }

    void Update()
    {
        using var cost = Cost.Of("ThrowsShade.Update");
        if (!found.IsCompleted) return;
        enabled = false;
        if (found.IsFaulted)
        {
            Debug.LogException(found.Exception);
            return;
        }
        LampShades.Stands(this, found.Result, () => (transform.position, transform.rotation), () => gameObject.activeInHierarchy);
        stands = true;
    }

    void OnDestroy()
    {
        if (stands) LampShades.Gone(this);
    }
}
