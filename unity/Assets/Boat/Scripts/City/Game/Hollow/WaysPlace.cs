using UnityEngine;

// The two ways' own numbers in play (-hollow-ways): how far each fineness of their rock, their water and what lies in them is drawn, where one begins on foot (in the sea cave, the day behind one) and on the raft (in the cove that drinks), in the ways' own metres, and how little of one's own torch the eye heeds in there, and the black that lies behind all their rock, so that whatever is not drawn is dark and never sky (Beyond toward the city, only while nothing of the city is seen).
public static class WaysBurn
{
    public const int City = 60, Day = 61;
}

public static class WaysPlace
{
    public const float NearTo = 26f, FarTo = 400f, WaterTo = 90f, ThingsTo = 48f;

    public static readonly Vector3 OnFoot = new(4f, 1f, 0f), Aboard = BlackRiver.Begin;
    public const float FootYaw = 88f, RaftYaw = 86f;

    public const float HandShare = 0.04f, HandShareAtTheMouth = 0.8f, StepsMs = 3f;

    public static float HandShareAt(Vector3 inTheHall)
    {
        var p = HollowWays.ToWays(inTheHall);
        return p.y > MouthTop ? HandShare : Mathf.Lerp(HandShare, HandShareAtTheMouth, Mathf.Clamp01((p.x - 288f) / 24f));
    }

    public const float CoveTo = -60f, MouthFrom = 296f, MouthTop = 14f, UnderAWall = 0.35f;

    public static float Mirrored(float x) => Mathf.Clamp01((x - MouthFrom) / 9f) - Mathf.Clamp01((CoveTo - 2f - x) / 8f);

    public static float? Mirror(Vector3 inTheHall, float size)
    {
        var p = HollowWays.ToWays(inTheHall);
        float half = size * 0.5f;
        return p.x - half < CoveTo && p.z < -40f ? BlackRiver.Sea : p.x + half > MouthFrom && p.y - half < MouthTop ? BlackRiver.Lake : null;
    }

    public static readonly (Vector3[] at, int[] tris) Behind = Black(false), Beyond = Black(true);

    static (Vector3[] at, int[] tris) Black(bool end)
    {
        var at = new System.Collections.Generic.List<Vector3>();
        var tris = new System.Collections.Generic.List<int>();
        void Box(Vector3 low, Vector3 high)
        {
            int first = at.Count;
            for (int i = 0; i < 8; i++) at.Add(HollowWays.ToHall(new Vector3((i & 1) == 0 ? low.x : high.x, (i & 2) == 0 ? low.y : high.y, (i & 4) == 0 ? low.z : high.z)));
            var faces = end ? new[] { new[] { 1, 3, 7, 5 } } : new[] { new[] { 0, 1, 5, 4 }, new[] { 2, 3, 7, 6 }, new[] { 0, 1, 3, 2 }, new[] { 4, 5, 7, 6 } };
            foreach (var f in faces)
                foreach (int c in new[] { 0, 1, 2, 0, 2, 3 }) tris.Add(first + f[c]);
        }
        Box(new Vector3(62f, -20f, -175f), new Vector3(300f, 130f, 200f));
        if (!end) Box(new Vector3(-48f, -20f, -175f), new Vector3(62f, 70f, -52f));
        return (at.ToArray(), tris.ToArray());
    }

    public static float YawInTheHall(float yaw) => yaw - 45f;
}
