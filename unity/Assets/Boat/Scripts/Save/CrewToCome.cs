using System.Collections.Generic;
using UnityEngine;

// The crew whose places a save holds and who are not here yet (#1730): a host whose game stopped goes on alone and hosts again, and each friend who joins finds their place as it was kept, if it is still near the host (Near); until then every save made holds the places of those still to come, so a second stop loses nobody's.
public sealed class CrewToCome
{
    public const float Near = 400f, SettlesFor = 2f;

    readonly List<SaveGame.CrewPlace> places = new();

    public int Count => places.Count;

    public void Expect(List<SaveGame.CrewPlace> saved)
    {
        places.Clear();
        if (saved == null) return;
        foreach (var place in saved) places.Add(place);
    }

    public SaveGame.CrewPlace Come(System.Func<string, bool> isPlace)
    {
        for (int i = 0; i < places.Count; i++)
        {
            var place = places[i];
            if (!isPlace(place.id)) continue;
            places.RemoveAt(i);
            return place;
        }
        return null;
    }

    public void Into(SaveGame save)
    {
        foreach (var p in places)
            if (!Holds(save.crew, p.id)) save.crew.Add(p);
    }

    static bool Holds(List<SaveGame.CrewPlace> crew, string id)
    {
        foreach (var c in crew)
            if (c.id == id) return true;
        return false;
    }

    readonly Dictionary<string, Vector3> seen = new();

    public void Saw(string who, Vector3 at) => seen[who] = at;

    public static bool Heard(Vector3 at, bool aboard) => aboard || at != Vector3.zero;

    public bool ComesToTheHost(string who, Vector3 at, bool aboardNothing, Vector3 host)
    {
        if (aboardNothing) return true;
        return !StillNear(at, host) && !(seen.TryGetValue(who, out var was) && StillNear(at, was));
    }

    public const float LandWaitedFor = 60f, OwnLandWaitedFor = 300f;

    public static bool WaitsForTheLand(bool solidHere, float landHigh, float waited, float most = LandWaitedFor) => !solidHere && landHigh > 0f && waited < most;

    public static bool StillNear(Vector3 place, Vector3 host) => (new Vector2(place.x, place.z) - new Vector2(host.x, host.z)).magnitude <= Near;
}
