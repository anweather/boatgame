using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using UnityEngine;

// What a game started in a great city's own scene is asked to measure there once it has arrived (CityScene.Ready): -city-walk walks its route (CityWalk), -city-stand stands at its places (CityStandMeasured), -city-above pictures it from above (CityAbove), -city-sail sails round its island (CitySailRound), and -city-walk-street walks the route's first StreetMetres and then says every SaysEvery where it stands and where it sees each other player (CITY STREET; tools/make/net.mjs's citywalk, two players walking to the same street).
public static class CityWalkAsked
{
    const string WalkFlag = "-city-walk", StreetFlag = "-city-walk-street", SailFlag = "-city-sail";
    const float StreetMetres = 300f, SaysEvery = 2f, DressedWithin = 60f;

    static readonly string[] Flags = { WalkFlag, CityStandMeasured.Flag, SailFlag, StreetFlag, CityAbove.Flag, CityLooks.Flag };

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Listen()
    {
        if (!System.Array.Exists(Flags, CommandLine.Has)) return;
        CityScene.Ready -= OnReady;
        CityScene.Ready += OnReady;
    }

    static void OnReady(CityScene city)
    {
        if (city.Arrived && CityWalk.Current == null) city.StartCoroutine(OnceItsIslandIsDressed(city));
    }

    static IEnumerator OnceItsIslandIsDressed(CityScene city)
    {
        float until = GameClock.Time + DressedWithin;
        while (GameClock.Time < until && Islands.Instance != null && !Islands.Instance.Ready) yield return null;
        if (CityWalk.Current == null) Measured(city);
    }

    static void Measured(CityScene city)
    {
        if (CommandLine.Has(SailFlag)) Hosted(CitySailRound.Sail(city));
        else if (CommandLine.Has(CityAbove.Flag)) Hosted(CityAbove.Pictures(city, SwitchValue.After(CityAbove.Flag) ?? CityAbove.OwnFolder));
        else if (SwitchValue.After(CityLooks.Flag) is { } looks) Hosted(CityLooks.Pictures(city, looks));
        else if (CommandLine.Has(CityStandMeasured.Flag)) Hosted(CityStandMeasured.All(city));
        else if (CommandLine.Has(StreetFlag))
        {
            var toStreet = CityWalk.Logged(Within(CityWalk.RouteOf(city), StreetMetres));
            toStreet.StartCoroutine(SaySeen(city, toStreet));
            Debug.Log("CITY STREET begun: " + toStreet.way.Count + " points, to " + StreetAt(city, toStreet.way[toStreet.way.Count - 1]));
        }
        else Debug.Log("CITY WALK begun: " + CityWalk.Logged(CityWalk.RouteOf(city)).way.Count + " points");
    }

    static void Hosted(IEnumerator measured) => CityWalk.Begin(new List<Vector3>()).StartCoroutine(measured);

    static List<Vector3> Within(List<Vector3> way, float metres)
    {
        var kept = new List<Vector3>();
        float walked = 0f;
        for (int i = 0; i < way.Count; i++)
        {
            if (i > 0) walked += Vector3.Distance(way[i - 1], way[i]);
            kept.Add(way[i]);
            if (walked >= metres) break;
        }
        return kept;
    }

    static string StreetAt(CityScene c, Vector3 at)
    {
        var local = new Vector2(at.x - c.Centre.x, at.z - c.Centre.y);
        CityStreet near = null;
        float most = float.MaxValue;
        foreach (var st in c.Plan.streets)
        {
            float d = st.way.Nearest(local, out _);
            if (d < most) (most, near) = (d, st);
        }
        return near != null ? (near.name ?? "a street without a name") : "no street";
    }

    static IEnumerator SaySeen(CityScene c, CityWalk walk)
    {
        while (!walk.Done && !walk.Stuck) yield return null;
        while (true)
        {
            var me = Sailor.Mine;
            var said = new StringBuilder();
            if (me != null) said.AppendFormat(CultureInfo.InvariantCulture, "CITY STREET {0}: me at ({1:0.00}, {2:0.00}) on {3}", walk.Done ? "reached" : "STUCK", me.transform.position.x, me.transform.position.z, StreetAt(c, me.transform.position));
            foreach (var n in Crews.Shared)
                if (Crews.Alive(n) && !n.IsOwner) said.AppendFormat(CultureInfo.InvariantCulture, "; another at ({0:0.00}, {1:0.00}) on {2}", n.Feet.x, n.Feet.z, StreetAt(c, n.Feet));
            Debug.Log(said.ToString());
            for (var wait = MeasurerWait.Game(SaysEvery); wait.MoveNext();) yield return wait.Current;
        }
    }
}
