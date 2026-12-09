using System.Collections.Generic;
using UnityEngine;

// The watch for a great storm's rogue wave (B163): once a second of the world's clock, on the keeper (or alone), the rogues the seed puts within Reach of the view in the second just gone (StormRogues) are raised where the sea is a great storm's (its strength GreatFrom and up), their way the wind's there and their size the sea's, through Meteors.StormRogue, which sends each to every peer as a charm's rogue is sent, so every machine floats and draws the same wave.
public class StormRoguesComing : MonoBehaviour
{
    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;
    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;

    public const float Reach = 1500f;

    double watchedTo = double.NaN;
    readonly List<StormRogues.Rogue> due = new();

    public static bool Great(float seaStrength) => seaStrength >= StormRogues.GreatFrom;

    void Update()
    {
        using var cost = Cost.Of("StormRoguesComing.Update");
        if (Shared.Together && !Shared.Keeper) return;
        var sea = theSea.InScene;
        var cam = Camera.main;
        if (sea == null || cam == null || !theSky.Here) return;
        double now = GameClock.World;
        if (double.IsNaN(watchedTo) || now < watchedTo || now - watchedTo > 60.0)
        {
            watchedTo = now;
            return;
        }
        if (now - watchedTo < 1.0) return;
        double from = watchedTo;
        watchedTo = now;
        if (!Great(sea.weather.SeaStrength)) return;
        var eye = cam.transform.position;
        StormRogues.Near(theSky.Seed, eye.x, eye.z, Reach, from, now, due);
        if (due.Count == 0) return;
        float hs = sea.Waves.SignificantHeight;
        var meteors = Meteors.Here;
        foreach (var r in due)
        {
            var place = new Vector3((float)r.X, 0f, (float)r.Z);
            var wind = sea.WindAt(place);
            var way = new Vector2(wind.x, wind.z);
            if (way.sqrMagnitude < 1e-6f) way = Vector2.up;
            meteors.StormRogue(place, way.normalized, hs, StormRogues.RisesAt(r, meteors.TicksPerSecond));
        }
    }
}
