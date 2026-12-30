using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

// Where home's people keep what they took out of the wreck of the crew's wall (-our-shelf, ShelfRules.Saves) until it hangs again: a small mat by the fire of the broken village (AtHome), and the same mat by the fire of the camp on the new island, before what was saved from the ship (AtTheCamp), three places on it. And the wall of the new home (OfTheNew): by the way from the landing to the fire, built in a few steps in the half day after the village's board stands (StepOf), from the clock and the deeds alone, so that whoever comes later finds it built. All in the world's own metres, the same on every machine.
public static class ShelfKeeps
{
    public const float Apart = 0.44f, MatLong = 1.5f, MatWide = 0.62f, FromTheFire = 4.4f, FromTheCampFire = 5.1f, BuiltIn = 0.5f, NearestFire = 8.5f, FarthestFire = 32f, Nearest = 2.9f, Farthest = 7f, CampClear = 11f;
    public const int Places = 3, Whole = 4;

    public sealed class Mat
    {
        public Vector3 at;
        public float turn;
        public readonly List<(Vector3 at, Quaternion turn)> spots = new();
    }

    static Mat Laid(Vector2 at, Vector2 toward, System.Func<Vector2, float> ground)
    {
        float turn = Mathf.Atan2(toward.x - at.x, toward.y - at.y) * Mathf.Rad2Deg;
        var mat = new Mat { at = new Vector3(at.x, ground(at), at.y), turn = turn };
        var way = Quaternion.Euler(0f, turn, 0f);
        for (int k = 0; k < Places; k++)
        {
            var p = mat.at + way * new Vector3((k - 1) * Apart, 0f, 0f);
            mat.spots.Add((new Vector3(p.x, ground(new Vector2(p.x, p.z)) + 0.035f, p.z), way * Quaternion.Euler(0f, k == 0 ? 24f : k == 1 ? -12f : 41f, 0f)));
        }
        return mat;
    }

    public static Mat AtHome(HomeVillagePlan plan, System.Func<Vector2, bool> walkable, Vector2 wreck)
    {
        var fire = plan.site.middle;
        float first = Mathf.Atan2(wreck.x - fire.x, wreck.y - fire.y) * Mathf.Rad2Deg;
        for (float out_ = FromTheFire; out_ < 9f; out_ += 0.5f)
            for (int k = 0; k < 24; k++)
            {
                var at = fire + HomeVillageSite.Compass(first + (k % 2 == 0 ? 15f : -15f) * ((k + 1) / 2)) * out_;
                bool free = true;
                for (int a = 0; a < 8 && free; a++) free = walkable(at + HomeVillageSite.Compass(45f * a) * 0.8f);
                if (free) return Laid(at, fire, plan.Ground);
            }
        return Laid(fire + HomeVillageSite.Compass(first) * FromTheFire, fire, plan.Ground);
    }

    public static Mat AtTheCamp(NewVillagePlan laid, Vector2 centre)
    {
        var at = laid.camp.fire + HomeVillageSite.Compass(laid.camp.facing - 6f) * FromTheCampFire;
        return Laid(at + centre, laid.camp.fire + centre, p => laid.village.Ground(p - centre));
    }

    public static KitRecipe Of(Mat mat, System.Func<Vector2, float> ground)
    {
        var r = KitRecipe.Made("plain", "a mat with the crew's things", 0f, 0f);
        r.Begin(KitPart.Plank, CityLooks.HomeStraw);
        var way = Quaternion.Euler(0f, mat.turn, 0f);
        Vector3 On(float x, float z)
        {
            var p = mat.at + way * new Vector3(x, 0f, z);
            return new Vector3(x, ground(new Vector2(p.x, p.z)) - mat.at.y + 0.018f, z);
        }
        const int strips = 6;
        for (int k = 0; k < strips; k++)
        {
            float z = (k + 0.5f) / strips * MatWide - MatWide * 0.5f;
            HomeParts.Slat(r, k is 0 or strips - 1 ? CityLooks.HomeThatch : CityLooks.HomeStraw, On(-MatLong * 0.5f - 0.02f * (k % 2), z), On(MatLong * 0.5f + 0.015f * (k % 3), z), MatWide / strips * 0.97f, 0.022f, Vector3.up);
        }
        return r;
    }

    sealed class Kept
    {
        public ShelfAtHome.Place? place;
    }

    static readonly ConditionalWeakTable<NewVillagePlan, Kept> places = new();

    public static ShelfAtHome.Place? OfTheNew(NewVillagePlan laid) => places.GetValue(laid, p => new Kept { place = ShelfAtHome.StandsAtTheNew(p) }).place;

    public static ShelfAtHome.Place InTheWorld(ShelfAtHome.Place own, Vector2 centre) => new(own.foot + new Vector3(centre.x, 0f, centre.y), own.turn);

    public static int StepOf(VillageRising rising)
    {
        if (rising == null || rising.PeopleAshore == 0 || !rising.things[0].Whole) return 0;
        float days = (float)((rising.now - rising.things[0].done) / rising.settings.daySeconds);
        return Mathf.Clamp(1 + (int)(days / BuiltIn * (Whole - 1)), 1, Whole);
    }

    public static double WholeAt(VillageRising rising) => rising.things[0].done + BuiltIn * rising.settings.daySeconds;

    public static float WornFor(VillageRising rising) => StepOf(rising) < Whole ? 0f : (float)((rising.now - rising.things[0].done) / rising.settings.daySeconds) - BuiltIn;
}
