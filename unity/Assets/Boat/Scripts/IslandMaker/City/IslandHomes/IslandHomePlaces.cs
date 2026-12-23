using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The few ordinary homes that stand in the list of places (PlaceList), each a farmstead, a hamlet or a small village as its own world lays it on its own island, so that the kit bench draws them, the walker walks them and the tests hold them: the bone people's first, the people of the islands a crew reaches first on the game's own world, then the chalk people's, first on worlds 2, 4 and 5, then the people of the lashed ships, whose islands are the most of the game's own world.
public static class IslandHomePlaces
{
    public const int FarmsteadSight = 20000, HamletSight = 60000, VillageSight = 110000;

    public static int SightMost(HomesKind kind) => kind switch { HomesKind.Farmstead => FarmsteadSight, HomesKind.Hamlet => HamletSight, _ => VillageSight };

    public static readonly (string key, string people, int world, int island, HomesKind kind)[] Shown =
    {
        ("bone-farmstead", "bone", 1, 537329712, HomesKind.Farmstead),
        ("bone-farmstead-in-the-pines", "bone", 1, 537460772, HomesKind.Farmstead),
        ("bone-hamlet", "bone", 3, 536150096, HomesKind.Hamlet),
        ("bone-village", "bone", 3, 536543280, HomesKind.Village),
        ("chalk-farmstead", "chalk", 2, 537329680, HomesKind.Farmstead),
        ("chalk-hamlet", "chalk", 4, 537067536, HomesKind.Hamlet),
        ("chalk-hamlet-on-the-downs", "chalk", 4, 537591840, HomesKind.Hamlet),
        ("chalk-village", "chalk", 5, 537198560, HomesKind.Village),
        ("hulks-farmstead", "hulks", 1, 537460672, HomesKind.Farmstead),
        ("hulks-hamlet", "hulks", 1, 538247136, HomesKind.Hamlet),
        ("hulks-village", "hulks", 1, 537722784, HomesKind.Village),
        ("giant-farmstead", "giant", 1, 539295697, HomesKind.Farmstead),
        ("giant-farmstead-in-the-thorn", "giant", 2, 537853872, HomesKind.Farmstead),
        ("giant-hamlet", "giant", 2, 537460581, HomesKind.Hamlet),
        ("giant-village", "giant", 1, 534314996, HomesKind.Village),
        ("cone-farmstead", "cone", 1, 534708128, HomesKind.Farmstead),
        ("cone-farmstead-in-the-palms", "cone", 2, 537198496, HomesKind.Farmstead),
        ("cone-hamlet", "cone", 4, 537984960, HomesKind.Hamlet),
        ("cone-village", "cone", 2, 536936352, HomesKind.Village),
        ("cliff-farmstead", "cliff", 1, 537854096, HomesKind.Farmstead),
        ("cliff-farmstead-in-the-pines", "cliff", 1, 538116144, HomesKind.Farmstead),
        ("cliff-hamlet", "cliff", 1, 538640389, HomesKind.Hamlet),
        ("cliff-village", "cliff", 1, 538509312, HomesKind.Village),
        ("caps-farmstead", "caps", 3, 534315012, HomesKind.Farmstead),
        ("caps-farmstead-on-the-moor", "caps", 3, 538771568, HomesKind.Farmstead),
        ("caps-hamlet", "caps", 3, 539164672, HomesKind.Hamlet),
        ("caps-village", "caps", 3, 534315014, HomesKind.Village),
        ("grid-farmstead", "grid", 3, 536805376, HomesKind.Farmstead),
        ("grid-farmstead-in-the-palms", "grid", 3, 536674192, HomesKind.Farmstead),
        ("grid-hamlet", "grid", 3, 537460704, HomesKind.Hamlet),
        ("grid-village", "grid", 3, 537722992, HomesKind.Village),
        ("stilt-hamlet", "stilt", 5, 539033456, HomesKind.Hamlet),
        ("stilt-hamlet-in-the-mangroves", "stilt", 5, 538771344, HomesKind.Hamlet),
        ("stilt-village", "stilt", 5, 538378208, HomesKind.Village),
        ("stilt-village-in-the-jungle", "stilt", 5, 537460592, HomesKind.Village),
    };

    static readonly Dictionary<string, Lazy<HomesLaid>> laid = Shown.ToDictionary(s => s.key, s => new Lazy<HomesLaid>(() => HomesMaker.Lay(IslandHomes.Find(s.world, s.island, s.kind), s.key)));

    public static HomesLaid Laid(string key) => laid[key].Value;

    public static readonly MadePlace[] Places = Shown.Select(s =>
    {
        var hand = HomesHands.Of(s.people);
        return new MadePlace(s.key, () => Laid(s.key).Plan(), () => VillageGround.Make(Laid(s.key).ground, () => Laid(s.key).Plan(), s.key, false), hand.Kit)
        {
            ready = () => IslandHomes.Islands != null,
            people = () => Laid(s.key).People,
            folk = hour => HomesFolk.At(Laid(s.key), hour switch { PlaceHour.Dawn => HomesFolk.Dawn, PlaceHour.Noon => HomesFolk.Noon, _ => HomesFolk.Dusk }, hour == PlaceHour.Noon),
            glows = hand.Glows,
            sightMost = SightMost(s.kind),
        };
    }).ToArray();
}
