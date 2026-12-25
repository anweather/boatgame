using UnityEngine;

// A boat that starts lashed to another (D9): an outrigger's float on its canoe, set up by a scene
// builder. It's the same lashing a crew makes with spars at sea (Boat.Lash), done once at the start, before the boats' own
// Start (a canoe stowed at the start stows its float with it).
[RequireComponent(typeof(Boat))]
[DefaultExecutionOrder(-10)]
public class LashedAtStart : MonoBehaviour
{
    public Boat to;
    [Min(1)] public int beams = 2;

    void Start()
    {
        if (to == null) return;
        var me = GetComponent<Boat>();
        for (int i = 0; i < beams; i++)
        {
            var (done, said) = BoatLashing.Lash(to, me);
            if (!done) Debug.LogWarning($"{name} didn't lash to {to.name}: {said}");
        }
    }
}
