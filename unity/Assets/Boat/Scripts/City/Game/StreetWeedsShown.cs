using UnityEngine;

// The weeds in a great city's paved streets in play (#1769): once the city is laid, those near the eye (StreetWeeds) handed to the islands' own plants' drawing (IslandPlantsFew) each time the eye has gone PavingWeeds.Moved metres or the screen's dot has changed. A city that is not paved has none, and this is not there at all.
public sealed class StreetWeedsShown : MonoBehaviour
{
    CityScene city;
    IslandPlantsFew plants;
    Vector3 gatheredAt = Vector3.positiveInfinity;
    float dot;

    public static void Begin(CityScene c)
    {
        if (c == null || c.Weeds == null || c.Weeds.Count == 0 || c.GetComponent<StreetWeedsShown>() != null || IslandPlantsFew.OfTheIslands() is not { } plants) return;
        var shown = c.gameObject.AddComponent<StreetWeedsShown>();
        shown.city = c;
        shown.plants = plants;
    }

    void LateUpdate()
    {
        using var cost = Cost.Of("StreetWeedsShown.LateUpdate");
        var cam = Camera.main;
        if (cam == null || plants == null) return;
        var eye = cam.transform.position;
        float seen = PavingWeeds.DotOf(cam.fieldOfView, cam.pixelHeight);
        if ((eye - gatheredAt).sqrMagnitude > PavingWeeds.Moved * PavingWeeds.Moved || Mathf.Abs(seen - dot) > 0.05f * seen) Gather(eye, seen);
        if (plants.Count > 0) plants.Draw(new Bounds(eye, Vector3.one * (2f * PavingWeeds.Farthest + 4f)));
    }

    void Gather(Vector3 eye, float seen)
    {
        (gatheredAt, dot) = (eye, seen);
        var off = city.World(Vector3.zero);
        plants.Clear();
        city.Weeds.Near(eye - off, seen, (w, level, place) =>
        {
            place.m03 += off.x;
            place.m13 += off.y;
            place.m23 += off.z;
            plants.Add(w.plant, w.shape, level, place);
        });
        plants.HandOver();
    }

    void OnDestroy() => plants?.Release();
}
