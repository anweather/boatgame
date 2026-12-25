using UnityEditor;
using UnityEngine;

// A way to cast a meteor while a hand cannot hold one yet, for development only: menu Boat > Dev > Cast a Meteor Where the Eyes Look, in Play mode, casts from the eyes (Camera.main) at where the look meets the sea or the ground (Meteors.CastAtLook). It is no button of the player's (D7) and is not in a build; the tools call Meteors.Here.CastAtLook the same way.
public static class MeteorDev
{
    const string Item = "Boat/Dev/Cast a Meteor Where the Eyes Look";

    [MenuItem(Item)]
    static void CastAtLook() => Meteors.Here.CastAtLook(Camera.main);

    [MenuItem(Item, true)]
    static bool InPlay() => Application.isPlaying;
}
