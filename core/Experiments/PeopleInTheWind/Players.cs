using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The four sailors of the study, each with their way laid on the village's own paths (HomeVillageRuin's way up to the refuge): one who heeds the signs, one who is late on the dock's landing, one who runs out in the eye to fetch the old net-mender and brings them back, and the same one if they stay with the net-mender in the lee of the second wind instead.
public static class Players
{
    public const float OldWalks = 0.8f, Gathers = 20f, SitsDownFrom = 1.5f;

    public static List<Walker> Of(HomeInTheStorm s)
    {
        var ruin = s.ruin;
        var mender = ruin.people.First(p => p.hut == HomeVillageData.NetMender);
        var first = ruin.people.First(p => p.hut == HomeVillageData.Kept);
        var up = mender.up;
        var down = up.Reverse().ToArray();
        var landing = ruin.plan.Piece(HomePieceKind.Landing).at;
        var fromLanding = new[] { landing, ruin.plan.site.middle }.Concat(first.up).ToArray();
        float eye = s.hours.EyeFrom + StormHours.EyeEdge;
        WalkerLeg Leg(string doing, string words, Vector2[] way, float from, float speed, float waits = 0f) => new() { doing = doing, words = words, way = way, from = from, speed = speed, waits = waits };
        WalkerLeg out_ = Leg("the wind stops; runs down for the net-mender", "at the net-mender's door", down, eye, Walker.Runs);
        return new List<Walker>
        {
            new("heeds the signs", s, true, new() { Leg("the grey veil: sets out from the hut with the others", "in the lee with the 24, sits down", first.up, first.leaves, Walker.Walks) }),
            new("is late", s, false, new() { Leg("on the landing, still hauling the canoe; the wind strikes; runs", "in the lee with the 24", fromLanding, 0f, Walker.Runs) }),
            new("runs out in the eye", s, true, new() { out_, Leg("gets the net-mender up, and they set out", "back in the lee, both of them", up, eye, OldWalks, Gathers) }),
        };
    }
}
