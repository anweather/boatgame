using UnityEngine;

// What each ear is to be given of a sound, from where it is and where the ears are (-ears): a sound at a place falls off, grows dull and loses its edges by its distance, is shadowed by land between, and heard from inside comes in at the door and dully through the walls; a sound all round (wind, sea, rain) the same for walls and door; a sound of one's own has only the room. The game's voices and the core's renderer both ask here, so what is rendered is what is played.
public enum AllRound { None, Wind, Sea, Rain, Life, Sky }

public static class EarWants
{
    public const float RoomNear = 4f, RoomShut = 0.6f, RoomOpen = 2.4f, RoomOwn = 0.6f, LivesInLeaves = 4.5f, LeavesTake = 0.7f, AtSource = 0.35f, EchoSmear = 0.6f, SeaShare = 0.8f;

    public static Vector2 Turned(Vector3 to, Vector2 ahead)
    {
        var flat = new Vector2(to.x, to.z);
        float far = to.magnitude;
        if (far < AtSource) return new Vector2(0f, 1f);
        return RoomMade.Turn(flat / far, ahead);
    }

    public static EarWant Placed(EarPlace place, Vector3 ear, Vector2 ahead, Vector3 at, float fall, float longer, bool walled) => Placed(place, ear, ahead, at, fall, longer, walled ? WayRound.Wall : 0f);

    public static EarWant Placed(EarPlace place, Vector3 ear, Vector2 ahead, Vector3 at, float fall, float longer, float round)
    {
        var to = at - ear;
        float far = to.magnitude;
        float hz = Farness.Both(Farness.Hz(far), Farness.ShadowHz(longer)), gain = fall * Farness.ShadowGain(longer);
        gain *= 1f - LeavesTake * place.leafy * Mathf.InverseLerp(30f, 90f, far);
        var toward = Turned(to, ahead);
        float smear = Farness.Smear(far), room = Mathf.Clamp(far / RoomNear, 1f, Mathf.Lerp(RoomShut, RoomOpen, place.open));
        float shut = WayRound.Share(round) * place.inside;
        if (round > 0f && shut < 1f)
        {
            gain *= Mathf.Pow(WayRound.Gain(round), 1f - shut);
            hz = Farness.Both(hz, Mathf.Lerp(WayRound.Hz(round), Farness.OpenHz, shut));
        }
        if (shut <= 0f) return EarWant.From(toward, gain, hz, smear, room);
        var door = RoomMade.Turn(place.door, ahead) * place.doorSharp;
        return new EarWant
        {
            point = gain * Mathf.Lerp(1f, place.throughDoor * 0.8f, shut),
            pointHz = Farness.Both(hz, Mathf.Lerp(Farness.OpenHz, 5200f, shut)),
            wide = gain * place.throughWalls * shut,
            wideHz = Mathf.Min(hz, place.throughWallsHz),
            toward = Vector2.Lerp(toward, door, shut),
            smear = Mathf.Max(smear, 0.25f * shut),
            room = Mathf.Lerp(room, 0.6f, shut),
        };
    }

    public static EarWant Round(EarPlace place, Vector2 ahead, float gain, float hz)
    {
        var door = RoomMade.Turn(place.door, ahead) * place.doorSharp;
        return new EarWant
        {
            wide = gain * place.throughWalls,
            wideHz = Farness.Both(hz, place.throughWallsHz),
            point = gain * place.throughDoor,
            pointHz = Farness.Both(hz, 6500f),
            toward = door,
            room = 0.3f * place.inside,
        };
    }

    public static EarWant Of(AllRound bed, EarPlace place, Vector2 ahead, float air) => bed switch
    {
        AllRound.Wind => Round(place, ahead, 1f, Mathf.Lerp(place.WindHz(air), Farness.OpenHz, place.inside)),
        AllRound.Sea => Round(place, ahead, 1f, place.SeaHz),
        AllRound.Life => Round(place, ahead, 1f + LivesInLeaves * place.leafy, Farness.OpenHz),
        AllRound.Sky => Round(place, ahead, 1f, Farness.OpenHz),
        _ => Round(place, ahead, RainOn.BedShare(place), Farness.OpenHz),
    };

    public static EarWant Echo(EchoHeardBack echo, Vector3 ear, Vector2 ahead) => EarWant.From(Turned(echo.from - ear, ahead), 1f, echo.hz, EchoSmear, 0.2f);

    public static EarWant Own(float gain) => new() { point = gain, pointHz = Farness.OpenHz, wideHz = Farness.OpenHz, toward = Vector2.up, room = RoomOwn };

    public static EarWant OnThings(Vector2 from, Vector2 ahead, float gain, float around, float hz)
    {
        var toward = RoomMade.Turn(from, ahead);
        return new EarWant { point = gain * (1f - around), pointHz = hz, wide = gain * around, wideHz = hz, toward = toward, room = 0.5f };
    }
}
