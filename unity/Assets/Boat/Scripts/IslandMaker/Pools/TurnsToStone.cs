using UnityEngine;

// What hangs under the drip of an island of pools turns to stone (brief 419, #1750): the water lays a skin on it from the first day, and after Days of the game's days it is stone through and through with its shape still to be known, only rounder. Hot springs lay 1 to 5 mm a day, so ten days are some two centimetres. No roll: the day it was hung and the day it is asked for say all of it. A thing taken down keeps the stone it has (Taken).
public enum HungThing { Glove, Shell, SailScrap, Coconut, Sandal, SmallBoat, Doll }

public enum StoneState { Wet, Skinned, Stone }

public readonly struct TurnsToStone
{
    public const float Days = 10f, SkinFrom = 1f, Thickest = 0.02f;

    public readonly HungThing thing;
    public readonly float hung, had, taken;

    public TurnsToStone(HungThing thing, float hung, float had = 0f, float taken = float.PositiveInfinity) => (this.thing, this.hung, this.had, this.taken) = (thing, hung, had, taken);

    public bool Hangs(float day) => day < taken;

    public float Under(float day) => Mathf.Clamp(had + Mathf.Max(0f, Mathf.Min(day, taken) - hung), 0f, Days);

    public float Share(float day) => Under(day) / Days;

    public float Thick(float day) => Thickest * Share(day);

    public StoneState State(float day) => Under(day) >= Days ? StoneState.Stone : Under(day) >= SkinFrom ? StoneState.Skinned : StoneState.Wet;

    public TurnsToStone Taken(float day) => Hangs(day) ? new TurnsToStone(thing, hung, had, day) : this;

    public TurnsToStone HungAgain(float day) => new(thing, day, Under(day));

    public string Said(float day) => State(day) switch
    {
        StoneState.Wet => "It drips.",
        StoneState.Skinned => "It has a skin of white stone.",
        _ => "It is stone."
    };
}
