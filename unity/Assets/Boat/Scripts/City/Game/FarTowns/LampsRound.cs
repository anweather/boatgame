using UnityEngine;

// How the people under the sea say that they know one again (D67): once they have a flame of the crew's, one small lamp for each time the crew has come, five at most, swims slowly round the diving bell while it hangs at the town.
public sealed class LampsRound
{
    public const float Off = 2.6f, Round = 26f, Bobs = 0.35f;

    readonly Transform[] lamps = new Transform[CityVisits.LampsMost];

    public LampsRound(Transform root)
    {
        for (int k = 0; k < lamps.Length; k++)
        {
            lamps[k] = RimPoints.Lamp(root, "A lamp that knows one", 0.13f);
            lamps[k].gameObject.SetActive(false);
        }
    }

    public void Step(DeepStand deep, CityBook book, float seconds)
    {
        int many = deep != null && deep.AtTheTown ? CityVisits.Lamps(book) : 0;
        for (int k = 0; k < lamps.Length; k++)
        {
            bool swims = k < many;
            if (lamps[k].gameObject.activeSelf != swims) lamps[k].gameObject.SetActive(swims);
            if (!swims) continue;
            float a = 2f * Mathf.PI * (seconds / Round + (float)k / many);
            lamps[k].position = deep.Foot + new Vector3(Mathf.Sin(a) * Off, 0.5f + Bobs * Mathf.Sin(seconds * 0.7f + k * 1.9f), Mathf.Cos(a) * Off);
        }
    }
}
