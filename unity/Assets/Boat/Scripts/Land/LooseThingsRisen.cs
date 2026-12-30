using System.Collections.Generic;
using UnityEngine;

// What an older save left lying or standing where the ground has risen since: each is looked at once, when its island stands, and one that is under the ground with no floor of a cave or a cellar right beneath it is let fall onto the ground from just above, or stands on it as it stood.
public partial class LooseThings
{
    const float LooksEvery = 1f, FloorWithin = 1.2f;

    readonly List<Loose> fromOlderLand = new();
    float nextRisen;

    void OutOfTheRisen()
    {
        if (fromOlderLand.Count == 0 || !GameClock.Reached(nextRisen) || Islands.Instance is not { } islands) return;
        nextRisen = GameClock.Next(LooksEvery);
        for (int i = fromOlderLand.Count - 1; i >= 0; i--)
        {
            var x = fromOlderLand[i];
            bool lies = x != null && x.State is LooseState.Free or LooseState.Stood;
            var at = lies ? x.transform.position : Vector3.zero;
            var xz = new Vector2(at.x, at.z);
            if (lies && !islands.SolidAt(xz)) continue;
            fromOlderLand.RemoveAt(i);
            if (!lies || HomeLift.OutOf(at, islands.HeightAt(xz), HomeLift.Buried) is not { } above || Physics.Raycast(at + Vector3.up * 0.2f, Vector3.down, FloorWithin, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)) continue;
            if (x.State == LooseState.Stood) Stand(x, x.Slot, new Vector3(at.x, islands.HeightAt(xz) + StandsOver(x), at.z), x.transform.rotation);
            else DropAt(x, above, x.transform.rotation, Vector3.zero);
            Debug.Log($"LOOSE {x.Kind} {x.Id} lay under the ground as it is now, put {above.y - at.y:0.0} m higher");
        }
    }
}
