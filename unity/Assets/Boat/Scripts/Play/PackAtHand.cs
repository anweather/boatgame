using UnityEngine;

// The pack and the great feet meeting this machine's own sailor (K44, D24): a knock lays the sailor down for a moment, pushed the way the animal went, and opens both hands; which mates hold a burning torch, which keeps the pack off, is read from the loose things; and the hunt's tellings go to the crew and come back here.
public static class PackAtHand
{
    public const float TorchWithin = 2.2f, Burns = 0.3f;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        if (!DinosaurSwitch.On) return;
        Dinosaurs.HoldsATorch = mate => TorchBy(mate.Feet);
        Dinosaurs.TorchHere = () => Sailor.Mine != null && TorchBy(Sailor.Mine.Feet);
        Dinosaurs.Knocked -= Knocked;
        Dinosaurs.Knocked += Knocked;
        Dinosaurs.Tells -= Tell;
        Dinosaurs.Tells += Tell;
    }

    static bool TorchBy(Vector3 feet)
    {
        foreach (var t in Torch.All)
            if (t != null && t.Thing != null && t.Thing.State == LooseState.Held && t.Flame > Burns && (t.Thing.transform.position - feet).magnitude < TorchWithin) return true;
        return false;
    }

    static void Knocked(Vector3 push, float seconds)
    {
        var me = Sailor.Mine;
        if (me == null) return;
        me.Pushed(push);
        me.KnockDown(seconds);
    }

    static void Tell(long island, byte[] told) => Shared.Send.Pack(island, told);

    public static void Heard(long island, byte[] told) => Dinosaurs.Heard(island, told);
}
