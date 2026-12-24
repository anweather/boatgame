using UnityEngine;
using static RaftMade;

// The posts down each side of the raft the crew has made (RaftMade): three pairs with a shelf's bearers between them, lashed to her logs, which her cargo rack stands on to starboard and her shelter to port.
public static class RaftMadeSides
{
    public static void Lay(RaftSkins s, int side, float[] feet, float railHigh, float middleHigh)
    {
        float inner = side * (RaftSteps.SideIn + 0.02f), outer = side * 1.17f, reach = side * RaftSteps.SideOut, shelf = RaftSteps.ShelfHigh;
        foreach (float z in feet)
        {
            float lean = Off(Mathf.RoundToInt(z * 40f), side + 5) * 0.012f;
            float foot = z == feet[2] ? side * 0.655f : inner;
            s.Rod(CityLooks.Pole, new Vector3(foot, DeckAt(foot) - 0.05f, z), new Vector3(inner + lean, z == feet[1] ? middleHigh : railHigh, z), 0.046f);
            s.Rod(CityLooks.Pole, new Vector3(outer, DeckAt(outer) - 0.05f, z), new Vector3(outer - lean, railHigh, z), 0.046f);
            s.Rod(CityLooks.Pole, new Vector3(inner - side * 0.05f, shelf - 0.05f, z + 0.045f), new Vector3(reach, shelf - 0.05f, z + 0.045f), 0.046f);
            foreach (float x in new[] { inner, outer })
            {
                s.Lashed(CityLooks.Rope, new Vector3(x, shelf - 0.045f, z + 0.02f), new Vector3(0.6f * side, 0.8f, 0f), 0.085f, 2);
                float low = x == inner ? foot : x;
                s.Lashed(CityLooks.Rope, new Vector3(low, DeckAt(low) + 0.02f, z), Vector3.up, 0.05f, 2, 0.022f);
            }
        }
    }

    public static readonly float[] Feet = { -1.84f, -1.12f, -0.42f };
}
