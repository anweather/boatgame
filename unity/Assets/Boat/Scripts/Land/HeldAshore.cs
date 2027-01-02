using System.Collections;
using System.Globalization;
using UnityEngine;

// Whoever a save or the host puts ashore where this machine has not raised the land yet is held where they were put until it stands (CrewToCome.WaitsForTheLand): let go at once they fell into the sea and the land rose over them, and on a hill they lost the place they had saved at.
public static class HeldAshore
{
    public static bool NoLandYet(Vector3 at, float waited = 0f, float most = CrewToCome.LandWaitedFor)
    {
        var islands = Islands.Instance;
        var xz = new Vector2(at.x, at.z);
        return islands != null && !islands.CannotBeMadeAt(xz) && CrewToCome.WaitsForTheLand(islands.SolidAt(xz), Strewn.LandAt(islands.seed, xz), waited, most);
    }

    public static bool BoatWaits(Transform boat)
    {
        var islands = Islands.Instance;
        if (islands == null) return false;
        var at = new Vector2(boat.position.x, boat.position.z);
        var plan = islands.PlanAt(at);
        float land = plan is { GroundMade: false } ? 0f : islands.HeightAt(at);
        return OpensAtTheSave.BoatWaits(plan != null, islands.SolidAt(at), land, islands.CannotBeMadeAt(at));
    }

    public static float LandUnder(Vector3 at)
    {
        var xz = new Vector2(at.x, at.z);
        var islands = Islands.Instance;
        return islands == null ? float.NegativeInfinity : islands.PlanAt(xz) is { GroundMade: true } ? islands.HeightAt(xz) : Strewn.LandAt(islands.seed, xz);
    }

    public static IEnumerator Until(Vector3 at, float yaw, string why, float most, System.Func<bool> still)
    {
        float waited = 0f;
        while (LandCrew.Mine is { } mine && mine.Deck == null && still() && NoLandYet(at, waited, most))
        {
            mine.Strand(at, yaw);
            waited += GameClock.FrameTookSeconds;
            yield return null;
        }
        if (waited > 0f) Debug.Log(string.Format(CultureInfo.InvariantCulture, "{0} held {1:0.0} s until the land stood here", why, waited));
    }
}
