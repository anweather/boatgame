using UnityEngine;

// The one diving bell of the city under the sea for a whole crew: the machine that keeps the world decides where it hangs and tells it (DeepRide.Told), a friend's asks for a pull on its cord, and it goes on by itself where nobody of this machine is in it. A joiner hears it within TellsRest, and whoever sits in it goes with it.
public sealed class DeepBellShared
{
    public const float TellsOut = 0.25f, TellsRest = 2f;

    readonly DeepSwum body;
    float[] arrived;
    float nextTell;
    (int goes, int pulled) said;

    public DeepBellShared(DeepSwum body)
    {
        this.body = body;
        Shared.DeepBell.told = told => arrived = told;
        Shared.DeepBell.pulled = body.ride.Pull;
        body.AsksForAPull = Pulls;
        FairPlace.Knows(InTheBell);
        FairPlace.Loaded += body.ride.Hangs;
    }

    Vector3? InTheBell(int who, Vector3 feet) => body.WhereItHangs(feet + Vector3.up * DeepInWorld.EyeHigh) is { } eye ? eye - Vector3.up * DeepInWorld.EyeHigh : null;

    void Pulls()
    {
        if (Shared.Crew) Shared.Send.DeepBellPulled();
        else body.ride.Pull();
    }

    public void Step(float dt)
    {
        if (arrived != null && Shared.Crew && !body.ride.Hears(arrived)) Debug.LogError($"DEEP what the host told of the bell would not be heard: {arrived.Length} numbers");
        arrived = null;
        body.WithNobodyIn(dt);
        if (!Shared.Together || !Shared.Keeper) return;
        var now = (body.ride.goes, body.ride.pulled);
        if (now == said && !GameClock.Reached(nextTell)) return;
        said = now;
        nextTell = GameClock.Next(body.ride.goes != 0 ? TellsOut : TellsRest);
        Shared.Send.DeepBellSaid(body.ride.Told());
    }

    public void Gone()
    {
        (Shared.DeepBell.told, Shared.DeepBell.pulled) = (null, null);
        FairPlace.Forgets(InTheBell);
        FairPlace.Loaded -= body.ride.Hangs;
    }
}
