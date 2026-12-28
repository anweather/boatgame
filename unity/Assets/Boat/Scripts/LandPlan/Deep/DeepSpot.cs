// Where on the sea the city under the sea lies while it is looked at (-the-deep, brief 361): open water with no isle near, the first such place of a few beyond the ordinary islands' nearest rings; nothing on the voyage's map says so, for where the cities stand is not decided.
using System.Collections.Generic;
using UnityEngine;

public static class DeepSpot
{
    public const float Clear = 700f, Apart = 900f;
    static readonly Vector2 First = new(-4200f, 5200f);

    public static Vector3 Of(int seed)
    {
        var near = new List<IslandPlan>();
        for (int i = 0; i < 64; i++)
        {
            var at = First + new Vector2(i % 8 * Apart, i / 8 * Apart);
            near.Clear();
            IslandPlan.NearInWorld(seed, at, Clear, near);
            if (near.Count == 0) return new Vector3(at.x, 0f, at.y);
        }
        return new Vector3(First.x, 0f, First.y);
    }
}
