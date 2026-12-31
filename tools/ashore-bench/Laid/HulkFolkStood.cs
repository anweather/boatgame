// The people of a city of hulks for the ashore bench (#1794): each of HulkFolk's asked for as a great city's people are (CityFolkDressed), on the deck as the swell lifts it.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class HulkFolkStood
{
    public const float Reach = 120f;

    static float U(int who, int salt) => Seeded.Unit(who, salt, 641);

    static CityStance Stance(HulkDoes does) => does switch
    {
        HulkDoes.Walks => CityStance.Walking,
        HulkDoes.Carries => CityStance.Carrying,
        HulkDoes.Works => CityStance.AtWork,
        HulkDoes.Buys => CityStance.Buying,
        HulkDoes.Sits => CityStance.Sitting,
        _ => CityStance.Standing,
    };

    public static Stand Stood(HulkCity city, List<HulkPerson> folk, HulkSwell swell, List<Vector3> eyes)
    {
        var all = new List<FolkAsked>();
        foreach (var o in folk)
        {
            var at = city.World(o.at + Vector3.up * swell.At(o.at.z));
            if (eyes.All(e => (e - at).magnitude > Reach) || eyes.Any(e => (new Vector2(e.x - at.x, e.z - at.z)).magnitude < 3.4f)) continue;
            bool child = U(o.who, 1) < 0.14f, old = !child && U(o.who, 2) < 0.12f;
            all.Add(new FolkAsked { who = o.who, at = at + Vector3.up * 0.015f, heading = city.place.Way(o.heading.sqrMagnitude > 1e-6f ? o.heading : Vector2.up), pace = o.does is HulkDoes.Walks or HulkDoes.Carries ? 0.9f : 0f, stance = Stance(o.does), thing = o.does == HulkDoes.Carries ? "work" : null, age = child ? PersonAge.Child : old ? PersonAge.Old : PersonAge.Grown, tall = child ? Mathf.Lerp(0.95f, 1.35f, U(o.who, 3)) : Mathf.Lerp(1.55f, 1.84f, U(o.who, 3)) });
        }
        return CityFolkDressed.Stood("People", all, HulkKit.Id, KitBuildings.People(HulkKit.Id), 400.0, eyes, new List<Vector3>());
    }
}
