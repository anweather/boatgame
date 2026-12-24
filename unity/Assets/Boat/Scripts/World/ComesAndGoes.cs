// When a place that stands far out in the sea is read and laid, and when all of it is given back (the city in the cave, its two ways, the city under the sea, the city above the clouds): it comes once somebody it is for is within Comes of it, and goes when for a while (Lingers) all of them have been farther off than Goes, so that nobody who turns about at its edge, and no single frame while a camera follows a leap, has it made twice. Whom it is for says CityNear.
using UnityEngine;

public sealed class ComesAndGoes
{
    public const float Comes = 3000f, Goes = 4500f, Lingers = 20f;

    float away;

    public bool Here { get; private set; }

    public bool Step(float metres, float seconds)
    {
        if (metres < Comes) Here = true;
        away = Here && metres > Goes ? away + seconds : 0f;
        if (away > Lingers) (Here, away) = (false, 0f);
        return Here;
    }

    public static float Off(Vector3 place, Vector3 at) => World.Distance(new Vector2(place.x, place.z), new Vector2(at.x, at.z));
}
