using System.Collections.Generic;
using UnityEngine;

// The sailor knocked down (D24, B296): a knock (a lightning charm's, a throw against an iceberg, a blow) lays the body down and opens both hands, which hold nothing until up; a crew mate's hand held on the lying body helps it up in about 2 s (sent from the helper's machine, heard here), alone it comes to after 30 s, and down in the water with no boat near it washes ashore as when a boat is lost (KnockedDown, HelpUp).
public partial class Sailor
{
    public const float HelpSentEvery = 0.1f;

    public KnockedDown Knocked { get; } = new();
    public KnockEnd LastUp { get; private set; }
    public IMate Helping { get; private set; }

    readonly HelpHeard helpHeard = new();
    readonly List<HelpUp.Lying> downed = new();
    readonly List<IMate> downedMates = new();
    double helpSent = double.NegativeInfinity;

    public void HeardHelp() => helpHeard.Heard(GameClock.Now);

    public Vector3 Stagger { get; private set; }

    public void TakeBlow(Vector3 stagger, float blow, int by, int struck)
    {
        stagger.y = 0f;
        Stagger += stagger;
        staggeredAt = GameClock.Now;
        bool hurts = HostRules.PlayersHurtPlayers, knocks = PlayerBlows.Knocks(blow, by, struck, hurts);
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "BLOW taken from a player: {0:0} J, pushed {1:0.00} m/s, {2} (struck by player {3}, this is player {4})", blow, stagger.magnitude,
            knocks ? "knocked down" : !hurts ? "not knocked down: players cannot hurt players here" : "not hard enough to knock down", by, struck));
        if (knocks) KnockDown(KnockedDown.ComesToAfter);
    }

    double staggeredAt = double.NegativeInfinity;

    Vector3 Staggered(float dt)
    {
        if (GameClock.Now - staggeredAt > PlayerBlows.StaggerFor * 5f) Stagger = Vector3.zero;
        var now = Stagger;
        Stagger = PlayerBlows.Eased(Stagger, dt);
        return now;
    }

    public bool KnockDown(float seconds)
    {
        if (!Knocked.Knock(seconds)) return false;
        for (int i = 0; i < 2; i++) LetGo(i);
        Clear();
        BodyYaw = yaw;
        pitch = Mathf.Min(pitch, Rest.LieLooks);
        Pose = Rest.Pose.Lying;
        OnEdge = false;
        RestingAt = -1;
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "KNOCK down for {0:0.0} s", seconds));
        return true;
    }

    SailorIntent KnockedGate(SailorIntent intent)
    {
        if (Shock.Down && !Knocked.Down) KnockDown(Shock.DownLeft);
        bool boatNear = boat != null || WashUp.NearestBoat(transform.position) <= WashUp.BoatWithin;
        var end = Knocked.Step(GameClock.Step, helpHeard.On(GameClock.Now), Swimming, boatNear);
        if (end is KnockEnd.HelpedUp or KnockEnd.CameTo or KnockEnd.WashedUp) GetUp(end);
        return Knocked.GateWith(intent, Shock);
    }

    void GetUp(KnockEnd how)
    {
        LastUp = how;
        Shock.Up();
        helpHeard.Forget();
        if (how == KnockEnd.WashedUp)
        {
            if (WashUp.Instance != null) WashUp.Instance.Lose();
        }
        else StandUp();
        Debug.Log("KNOCK up: " + how);
    }

    void HelpDowned(bool[] hand)
    {
        Helping = null;
        if (Knocked.Down || view == null) return;
        downed.Clear();
        downedMates.Clear();
        foreach (var c in Crews.Shared)
        {
            if (!Crews.Alive(c) || c is not IMate other || other.IsOwner || other.InWater || Rest.PoseOf(other.RestCode) != Rest.Pose.Lying) continue;
            downed.Add(HelpUp.Body(other.Eyes, other.BodyYawSeen));
            downedMates.Add(other);
        }
        if (downed.Count == 0) return;
        var eye = view.transform;
        int k = HelpUp.Pick(eye.position, eye.forward, reach, downed);
        if (k < 0) return;
        bool free = false;
        for (int i = 0; i < 2; i++) free |= HelpUp.HandFree(hand[i], Holding[i] == null && !Laden[i], Knocked.Down);
        if (!free) return;
        Helping = downedMates[k];
        if (GameClock.Now - helpSent < HelpSentEvery) return;
        helpSent = GameClock.Now;
        Helping.HelpUp();
    }

    public void TestKnockDown(float seconds) => KnockDown(seconds);
}
