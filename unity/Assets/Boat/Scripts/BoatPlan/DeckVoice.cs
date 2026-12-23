using UnityEngine;

// How far a crew mate's voice carries (#1663), as plain sums: B64's fall (full at arm's length, 3 dB a doubling, faded out at 26 m) and, between two sailors in the open air on the same boat's decks, the same fall faded out at 40 m instead, so a call from the ship's bow reaches her wheel in fair weather; nearer than 15.6 m, where the old fade begins, no voice changes, so a storm drowns what it drowned. Below decks, in a cabin, off the boat or in the water a voice is as it was. Off unless started with -deck-voice; the voices in play (NetVoice) ask Between twice a second.
public static class DeckVoice
{
    public const string Asked = "-deck-voice";
    public static bool On = CommandLine.Has(Asked);

    public const float Near = 1f, Far = 26f, AlongADeck = 40f, Steep = 0.5f, FadesFrom = 0.6f, LoudDb = 12f, SpokenDb = -24f;

    public static bool InTheOpen(Vector3 feet)
    {
        foreach (var room in ShipPlan.Rooms)
        {
            if (room.Open) continue;
            float half = HullPlan.HalfWidthAt(ShipPlan.Lines, feet.z, feet.y);
            if (feet.y >= room.floor - 0.3f && feet.y < room.ceiling - 0.3f && feet.z > room.aft && feet.z < room.fore && Mathf.Abs(feet.x) <= half) return false;
        }
        return true;
    }

    public static float Reach(bool on, bool sameBoat, bool bothInTheOpen) => on && sameBoat && bothInTheOpen ? AlongADeck : Far;

    public static float Between(bool on, object boat, Vector3 feet, object otherBoat, Vector3 otherFeet, bool hasRooms) =>
        Reach(on, boat != null && ReferenceEquals(boat, otherBoat), !hasRooms || InTheOpen(feet) && InTheOpen(otherFeet));

    public static float Fall(float far, float distance)
    {
        if (distance >= far) return 0f;
        float g = distance <= Near ? 1f : Mathf.Pow(Near / distance, Steep);
        float edge = Mathf.InverseLerp(far * FadesFrom, far, distance);
        return g * (1f - edge * edge * (3f - 2f * edge));
    }

    public static float HeardDb(float far, float distance)
    {
        float gain = Fall(far, distance);
        return gain <= 0f ? float.NegativeInfinity : SpokenDb + LoudDb + 20f * Mathf.Log10(gain);
    }
}
