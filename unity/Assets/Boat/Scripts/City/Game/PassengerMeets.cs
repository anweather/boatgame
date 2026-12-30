using UnityEngine;

// How whoever sailed along is met by the one they came for (-somebody-comes, PassengerAlive): the child is taken under the arms, lifted and swung round once and a half, and set down; the old ones stop face to face, take each other by the arms and say nothing at first. Both bodies come from the seconds since they met and from where the one who waited then stood, so that every machine has their hands on each other. Afterwards the one who waited goes back to what the day has them do.
public static class PassengerMeets
{
    public const float Lifts = 0.55f, SwungFor = 3.4f, Turns = 1.5f, HeldFor = 8.5f, StepsUp = 0.45f, GoesOn = 1.6f, Out = 0.95f, Up = 0.32f, Ribs = 0.71f;

    public static float Lasts(int who) => who == PassengerWords.Keo ? SwungFor : HeldFor;

    public static bool Embrace(int who, int shore) => who != PassengerWords.Weaver && shore == PassengerTold.KinShore(who);

    static float Bearing(Vector3 way) => Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg;

    static float Swing(float since) => PersonTurns.Soft((since - Lifts) / 0.7f) * PersonTurns.Soft((SwungFor - since) / 0.7f);

    static float Raised(float since) => PersonTurns.Soft(since / Lifts) * PersonTurns.Soft((SwungFor - since) / 0.5f);

    static LiveNow Doing(LiveNow was, string act, Vector3 at, float turn, float since, FaceShape mood)
    {
        var n = new LiveNow { seen = true, share = 1f, act = PersonActs.Of(act), actTime = since, at = at, turn = turn, seat = PersonActing.SeatHigh, mood = mood, feels = 0.9f };
        if (since < StepsUp && was.act != null) (n.was, n.wasTime, n.wasSeat, n.share) = (was.act, was.actTime, was.seat, PersonTurns.Soft(since / StepsUp));
        return n;
    }

    public static (LiveNow kin, LiveNow came) At(int who, LiveNow stood, Vector3 from, float kinTall, float cameTall, float since)
    {
        var way = from - stood.at;
        way.y = 0f;
        float faces = way.sqrMagnitude > 1e-4f ? Bearing(way) : stood.turn, first = Mathf.LerpAngle(stood.turn, faces, PersonTurns.Soft(since / StepsUp));
        return who == PassengerWords.Keo ? Swung(stood, from, first, faces, kinTall, cameTall, since) : Held(stood, from, first, faces, since);
    }

    static (LiveNow, LiveNow) Held(LiveNow stood, Vector3 from, float first, float faces, float since)
    {
        var there = stood.at + Quaternion.Euler(0f, faces, 0f) * Vector3.forward * HandsAboard.ArmsApart;
        there.y = from.y;
        var kin = Doing(stood, "holding each other by the arms, standing", stood.at, first, since, FaceShape.Smile);
        var came = Doing(default, "holding each other by the arms, standing", Vector3.Lerp(from, there, PersonTurns.Soft(since / StepsUp)), faces + 180f, since + 0.7f, FaceShape.Smile);
        return (kin, came);
    }

    static (LiveNow, LiveNow) Swung(LiveNow stood, Vector3 from, float first, float faces, float kinTall, float cameTall, float since)
    {
        float swing = Swing(since), raised = Raised(since), turned = first + 360f * Turns * PersonTurns.Soft((since - Lifts * 0.7f) / (SwungFor - Lifts));
        var kin = Doing(stood, "swinging a child round, standing", stood.at, turned, since, FaceShape.Laugh);
        var ahead = Quaternion.Euler(0f, turned, 0f);
        float lean = 52f * swing;
        var turn = ahead * Quaternion.Euler(0f, 180f, 0f) * Quaternion.Euler(lean, 0f, 0f);
        var ribs = stood.at + ahead * new Vector3(0f, HandsAboard.SwingHigh * kinTall / 1.7f + Up * 0.35f * swing, HandsAboard.SwingOut * kinTall / 1.7f);
        var hung = ribs - turn * Vector3.up * (Ribs * cameTall);
        var ground = stood.at + ahead * Vector3.forward * (HandsAboard.SwingOut * kinTall / 1.7f);
        ground.y = from.y;
        ground = Vector3.Lerp(from, ground, PersonTurns.Soft(since / StepsUp));
        var came = Doing(default, "swung round, standing", Vector3.Lerp(ground, hung, raised), turned + 180f, since, FaceShape.Laugh);
        came.tipped = turn;
        return (kin, came);
    }

    public static LiveNow GoesBackTo(LiveNow day, LiveNow stood, float after)
    {
        if (after >= GoesOn || !day.seen) return day;
        float u = PersonTurns.Soft(after / GoesOn);
        day.at = Vector3.Lerp(stood.at, day.at, u);
        if (day.share >= 1f && u < 0.4f) (day.was, day.wasTime, day.wasSeat, day.share) = (PersonActs.Of("listening, standing"), 0f, PersonActing.SeatHigh, u / 0.4f);
        return day;
    }
}
