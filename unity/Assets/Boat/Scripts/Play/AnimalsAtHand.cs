using UnityEngine;

// An empty hand and an animal (#246, D7: no new button): the aim ring finds a crab, the goat with a rope's end round its neck or a goose's nest within reach, the hand closing on it does what that hand would do, and opening it lets go. Only the taking and the letting go are told to the crew, the taking again every few seconds for whoever comes ashore or joins later; all else follows from them on every machine.
public class AnimalsAtHand : MonoBehaviour
{
    public const float TellsAgainEvery = 4f;

    AshoreTold holding;
    float nextTell;
    bool holds, pointed, wasClosed;
    int mine;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        if (AshoreSwitch.On) new GameObject("Animals at hand").AddComponent<AnimalsAtHand>();
    }

    void Update()
    {
        using var cost = Cost.Of("AnimalsAtHand.Update");
        var me = Sailor.Mine;
        var animals = AshoreAnimals.Instance;
        if (me == null || animals == null) return;
        if (pointed) me.LooseAt = null;
        pointed = false;
        bool closed = me.HandClosed;
        if (mine != Shared.Me) IAmAnother();
        if (holds)
        {
            if (!me.HandHeld || !animals.Near(holding.island)) LetGo(me, animals);
            else if (Shared.Together && GameClock.Reached(nextTell)) TellAgain();
        }
        else if (me.HandsEmpty && !me.Aboard && me.LooseAt == null && animals.Touching(out var would, out var at))
        {
            me.LooseAt = at;
            pointed = true;
            if (closed && !wasClosed)
            {
                Tell(would);
                holding = would;
                holds = would.deed != AshoreDeed.Nipped;
                nextTell = GameClock.Next(TellsAgainEvery);
            }
        }
        wasClosed = closed;
    }

    void IAmAnother()
    {
        if (Shared.Crew) holds = false;
        else AshoreAnimals.Becomes(mine, Shared.Me);
        holding.who = mine = Shared.Me;
    }

    void TellAgain()
    {
        nextTell = GameClock.Next(TellsAgainEvery);
        Tell(holding);
    }

    void LetGo(Sailor me, AshoreAnimals animals)
    {
        holds = false;
        holding.take = false;
        holding.at = animals.From(holding.island, me.Feet);
        holding.clock = GameClock.World;
        Tell(holding);
    }

    public static void Heard(long island, int herd, int which, int deed, bool take, int who, Vector2 at, double clock) =>
        AshoreAnimals.Heard(new AshoreTold { island = island, herd = herd, which = which, deed = (AshoreDeed)deed, take = take, who = who, at = at, clock = clock });

    public static string Kept => AshoreAnimals.Kept;

    public static void AsTold(string kept) => AshoreAnimals.AsTold(kept);

    static void Tell(AshoreTold told)
    {
        if (Shared.Joined) Shared.Send.AnimalHand(told.island, told.herd, told.which, (int)told.deed, told.take, told.who, told.at, told.clock);
        else AshoreAnimals.Heard(told);
    }
}
