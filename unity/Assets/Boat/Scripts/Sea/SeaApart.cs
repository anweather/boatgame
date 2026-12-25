// The sea asked at many places that may lie far from each other (the bows and decks of every hull in sight): those within Together of one another go as one asking, for an asking takes the lee and the shore of its first place for all of them.
using UnityEngine;

public sealed class SeaApart
{
    public const float Together = 60f;

    Vector3[] near = new Vector3[0], nearFlow = new Vector3[0];
    float[] nearHeight = new float[0];
    int[] of = new int[0];
    bool[] answered = new bool[0];

    public void Ask(IWaterSurface sea, Vector3[] places, int n, float[] height, Vector3[] velocity)
    {
        if (near.Length < n)
        {
            near = new Vector3[n];
            nearFlow = new Vector3[n];
            nearHeight = new float[n];
            of = new int[n];
            answered = new bool[n];
        }
        for (int i = 0; i < n; i++) answered[i] = false;
        for (int first = 0; first < n; first++)
        {
            if (answered[first]) continue;
            int some = 0;
            for (int i = first; i < n; i++)
            {
                if (answered[i] || (places[i] - places[first]).sqrMagnitude > Together * Together) continue;
                answered[i] = true;
                near[some] = places[i];
                of[some] = i;
                some++;
            }
            sea.SampleMany(near, some, nearHeight, nearFlow);
            for (int k = 0; k < some; k++)
            {
                height[of[k]] = nearHeight[k];
                velocity[of[k]] = nearFlow[k];
            }
        }
    }
}
