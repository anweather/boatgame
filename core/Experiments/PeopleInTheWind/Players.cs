using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The four sailors of the study, each with their way laid on the village's own paths (HomeVillageRuin): one who heeds the signs and crosses the ridge with the others in the eye, one who is late on the dock's landing, one who runs out in the eye to fetch the one who is late (HomeLate) and brings them in with an arm under theirs, and the same one if they let the old one walk at their own pace.
public static class Players
{
    public static List<Walker> Of(HomeInTheStorm s)
    {
        var ruin = s.ruin;
        var late = ruin.late;
        var first = ruin.people.First(p => p.hut == HomeVillageData.Kept && !p.late);
        var landing = ruin.plan.Piece(HomePieceKind.Landing).at;
        var fromLanding = new[] { landing, ruin.plan.site.middle }.Concat(first.up).ToArray();
        WalkerLeg Leg(string doing, string words, Vector2[] way, float from, float speed, float waits = 0f) => new() { doing = doing, words = words, way = way, from = from, speed = speed, waits = waits };
        WalkerLeg Over() => Leg("the wind stops; crosses the ridge with the others", "in the lee of the far side", new[] { first.refuge, first.across }, first.legs[1].from, HomeVillageRuin.SlowWalk);
        Walker Fetches(string name, float pace) => new(name, s, true, new()
        {
            Leg("the wind stops; runs down for the old one", "at their door", late.run, s.hours.EyeFrom, Walker.Runs),
            Leg("gets them out, and they set off", "in the lee with the 24, both of them", late.back, s.hours.EyeFrom, pace, late.getsOut),
        });
        var up = Leg("the grey veil: sets out from the hut with the others", "in the lee with the 24, sits down", first.up, first.leaves, Walker.Walks);
        return new List<Walker>
        {
            new("heeds the signs", s, true, first.legs.Count > 3 ? new() { up, Over() } : new() { up }),
            new("is late", s, false, new() { Leg("on the landing, still hauling the canoe; the wind strikes; runs", "in the lee with the 24", fromLanding, 0f, Walker.Runs) }),
            Fetches("fetches the old one, an arm under theirs", late.pace * HomeVillageRuin.ArmHelps),
            Fetches("fetches them at their own pace", late.pace),
        };
    }
}
