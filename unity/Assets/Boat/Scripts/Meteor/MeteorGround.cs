using UnityEngine;

// Where a cast's look and its ring meet the world (Meteors, SpellCharm, Lightnings): the sea's height at a place or along a line of places, asked of the sea a batch at a time, the ground over it where there is land, and how far along a look the first solid thing stands that is neither a boat nor the player.
public static class MeteorGround
{
    public const int AlongAtOnce = 64;
    public static readonly System.Func<double, double, double> SeaHeight = (x, z) => SeaAt(x, z);
    public static readonly MeteorAim.SeaAlong SeasAlong = SeaAlong;
    static readonly Vector3[] alongAt = new Vector3[AlongAtOnce];
    static readonly float[] alongHeight = new float[AlongAtOnce];
    static readonly Vector3[] alongFlow = new Vector3[AlongAtOnce];

    public static float SeaAt(double x, double z) => SeaInScene.Handed.Here ? SeaInScene.Handed.HeightAt(new Vector3((float)x, 0f, (float)z)) : 0f;

    public static double YAt(double x, double z) => MeteorTargets.OverLand(x, z, out float ground) ? ground : SeaAt(x, z);

    public static void SeaAlong(double[] x, double[] z, int n, double[] heights)
    {
        if (!SeaInScene.Handed.Here)
        {
            System.Array.Clear(heights, 0, n);
            return;
        }
        for (int from = 0; from < n; from += AlongAtOnce)
        {
            int m = Mathf.Min(AlongAtOnce, n - from);
            for (int i = 0; i < m; i++) alongAt[i] = new Vector3((float)x[from + i], 0f, (float)z[from + i]);
            SeaInScene.Handed.SampleMany(alongAt, m, alongHeight, alongFlow);
            for (int i = 0; i < m; i++) heights[from + i] = alongHeight[i];
        }
    }

    public static void YsAt(Vector3[] places, int n)
    {
        for (int from = 0; from < n; from += AlongAtOnce)
        {
            int m = Mathf.Min(AlongAtOnce, n - from);
            if (SeaInScene.Handed.Here)
            {
                for (int i = 0; i < m; i++) alongAt[i] = new Vector3(places[from + i].x, 0f, places[from + i].z);
                SeaInScene.Handed.SampleMany(alongAt, m, alongHeight, alongFlow);
            }
            else System.Array.Clear(alongHeight, 0, m);
            for (int i = 0; i < m; i++)
            {
                var p = places[from + i];
                places[from + i].y = MeteorTargets.OverLand(p.x, p.z, out float ground) ? ground : alongHeight[i];
            }
        }
    }

    public static double Along(Vector3 from, Vector3 look)
    {
        double along = double.NaN;
        foreach (var hit in Physics.RaycastAll(from, look, (float)MeteorAim.Farthest, ~0, QueryTriggerInteraction.Ignore))
            if (hit.distance > 0.6f && (double.IsNaN(along) || hit.distance < along) && hit.collider.GetComponentInParent<Boat>() == null && (Crews.Here == null || !hit.transform.IsChildOf(Crews.Here.transform))) along = hit.distance;
        return along;
    }
}
