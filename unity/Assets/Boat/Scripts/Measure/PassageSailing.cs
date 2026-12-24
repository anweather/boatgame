using System.Collections.Generic;
using UnityEngine;

// How the measured passage is sailed (PassageVoyage): the heading at the mark, or as near the wind as the boat beats on the nearer tack; kept off the land by PassageHelm (B365: the other tack when this one runs at land within its look, held TackHeld, else the nearest heading clear of it, looked again every LookEvery); and the sails reefed when the mast's strain passes ReefStrain or she heels past her most (a hull with sides more: the ship rolls past 14 degrees in a light sea), as a crew would, and shaken out after ShakeOutAfter of the game's time easy.
public sealed class PassageSailing
{
    const float Beat = 52f, BeatShip = 60f, TackPast = 12f, LookEvery = 1f, TackHeld = 600f, DriftMost = 35f, IslandsPast = 600f;
    const float ReefStrain = 0.6f, ReefHeel = 14f, ReefHeelHull = 24f, ShakeOutStrain = 0.3f, ShakeOutShare = 0.5f, ShakeOutAfter = 300f, ReefedTo = 0.5f;

    readonly Boat boat;
    readonly Autopilot pilot;
    readonly List<IslandPlan> near = new();
    readonly float beat;
    float tack = 1f, heldTack, nextLook, kept = float.NaN, easyFor;

    public PassageSailing(Boat boat, Autopilot pilot)
    {
        this.boat = boat;
        this.pilot = pilot;
        beat = boat.design.levels ? BeatShip : Beat;
    }

    public int LandTacks { get; private set; }
    public int LandSwings { get; private set; }
    public int Reefs { get; private set; }

    float Highest(Vector2 at)
    {
        float most = -1000f;
        foreach (var plan in near) most = Mathf.Max(most, plan.Height(at));
        return most;
    }

    static float Compass(Vector3 way) => Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg;

    public void Steer(Vector3 to)
    {
        var w = SeaInScene.Handed.Weather.Wind;
        var windFrom = -new Vector3(w.x, 0f, w.z).normalized;
        to.y = 0f;
        float off = Vector3.SignedAngle(windFrom, to.normalized, Vector3.up);
        heldTack = Mathf.Max(0f, heldTack - GameClock.Step);
        bool beating = Mathf.Abs(off) < beat;
        if (!beating || heldTack <= 0f && Mathf.Sign(off) != tack && Mathf.Abs(off) > TackPast) tack = Mathf.Sign(off);
        if (GameClock.Reached(nextLook))
        {
            nextLook = GameClock.Next(LookEvery);
            KeepOffTheLand(Compass(windFrom), beating, off);
        }
        pilot.offWind = float.IsNaN(kept) ? Wanted(beating, off) : kept;
    }

    float Wanted(bool beating, float off) => beating ? tack * beat : off;

    void KeepOffTheLand(float windFrom, bool beating, float off)
    {
        var v = boat.Body.linearVelocity;
        float speed = new Vector2(v.x, v.z).magnitude;
        float drift = speed > 0.3f ? Mathf.DeltaAngle(Compass(boat.transform.forward), Compass(v)) : 0f;
        drift = Mathf.Clamp(drift, -DriftMost, DriftMost);
        var at = new Vector2(boat.transform.position.x, boat.transform.position.z);
        float look = PassageHelm.Look(speed);
        IslandPlan.Near(Islands.Instance != null ? Islands.Instance.seed : 1, at, look + IslandsPast, near);
        kept = float.NaN;
        if (near.Count == 0) return;
        if (beating && PassageHelm.TackAway(Highest, at, windFrom, beat, tack, look, drift))
        {
            tack = -tack;
            heldTack = TackHeld;
            LandTacks++;
            CityPassage.Say(CityPassage.F("tacked off the land at ({0:0}, {1:0}): {2} tack", at.x, at.y, tack > 0f ? "starboard" : "port"));
        }
        float wanted = windFrom + Wanted(beating, off);
        float clear = PassageHelm.Heading(Highest, at, wanted, windFrom, beat, look, drift);
        if (Mathf.Abs(Mathf.DeltaAngle(wanted, clear)) <= 0.5f) return;
        kept = Mathf.DeltaAngle(windFrom, clear);
        LandSwings++;
    }

    public void Reef()
    {
        var sail = boat.Sail;
        if (sail == null) return;
        float heel = Vector3.Angle(boat.transform.up, Vector3.up), most = boat.design.awash ? ReefHeel : ReefHeelHull;
        bool hard = boat.Rig.MastStrain > ReefStrain || heel > most;
        bool easy = boat.Rig.MastStrain < ShakeOutStrain && heel < most * ShakeOutShare;
        easyFor = easy ? easyFor + GameClock.Step : 0f;
        if (hard && sail.set > ReefedTo + 0.05f)
        {
            boat.SetSails(ReefedTo);
            Reefs++;
            CityPassage.Say(CityPassage.F("reefed: the mast's strain {0:0.00}, heeled {1:0} degrees, the sail set to {2:0.0}", boat.Rig.MastStrain, heel, ReefedTo));
        }
        else if (easyFor > ShakeOutAfter && sail.set < 0.95f)
        {
            boat.SetSails(1f);
            CityPassage.Say(CityPassage.F("shaken out: the mast's strain {0:0.00}, heeled {1:0} degrees, every sail full", boat.Rig.MastStrain, heel));
        }
    }
}
