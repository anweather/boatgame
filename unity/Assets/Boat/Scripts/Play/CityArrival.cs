using UnityEngine;

// The player brought to the city in its own scene (C38, CityScene.Ready): aboard the raft off the island until its plan is made, then stood at the quay's middle facing the city (again once the quay is laid under them).
public static class CityArrival
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Listen()
    {
        CityScene.Ready -= Arrive;
        CityScene.Ready += Arrive;
    }

    static void Arrive(CityScene city)
    {
        var s = Sailor.Mine;
        if (s == null) return;
        if (city.Plan == null)
        {
            var raft = city.Raft;
            if (raft != null) s.Board(raft);
            Debug.Log("CITY the player aboard the raft off the city's island");
            return;
        }
        s.Strand(city.QuayMiddle(), city.FacingInland);
        Debug.Log("CITY the player on the quay facing the city");
    }
}
