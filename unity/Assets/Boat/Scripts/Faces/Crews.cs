using System.Collections.Generic;
using UnityEngine;

public interface IHere
{
    Transform transform { get; }
    bool Aboard { get; }
    bool Hanging { get; }
    bool Diving { get; }
    bool Swimming { get; }
    bool InAir { get; }
    bool HandClosed { get; }
    bool HandHeld { get; }
    int HandsHeld { get; }
    bool HandsEmpty { get; }
    bool HandRaised { get; }
    bool HandHeldOut { get; }
    bool BothHeldOut { get; }
    float ArmsReach { get; }
    Vector3? LooseAt { get; set; }
    void Touch(Transform on, Vector3 local, float seconds);
    int PurseHand { get; set; }
    int BowlHand { get; set; }
    bool PurseReach { get; set; }
    bool Hips(out Vector3 at, out Quaternion facing);
    Vector3 Palm(int hand, out Vector3 facing);
    bool Holds(int hand);
    bool Down(int hand);
    bool Closed(int hand);
    bool[] Laden { get; }
    int Carrying { get; set; }
    bool Sits { get; }
    bool Crouches { get; }
    Component Deck { get; }
    float Yaw { get; }
    void Strand(Vector3 where, float facing);
    void BoardAt(Component deck, Vector3 where);
    void Carried(Vector3 by);
}

public interface IShared
{
    bool IsSpawned { get; }
    bool IsOwner { get; }
    bool IsServer { get; }
    Vector3 Feet { get; }
    int RestCode { get; }
    string Key { get; }
    int Who { get; }
    int Look { get; }
    bool InWater { get; }
    Vector3 Eyes { get; }
    float LookYaw { get; }
    Transform Deck { get; }
    void AskOwnRaft(Vector3 feet, Vector2 facing);
    void SharePrint(Vector3 at, Vector3 forward, bool left);
    void Struck(Vector3 stagger, float blow);
    bool IsOwnedByServer { get; }
    bool HandRaised { get; }
    bool HandHeldOut { get; }
    bool BothHeldOut { get; }
    int PurseHand { get; }
    int BowlHand { get; }
    Vector4? Wing { get; }
    Vector3 Palm(int hand, out Vector3 facing);
    bool Hips(out Vector3 at, out Quaternion facing);
}

public static class Crews
{
    static IHere here;

    public static IHere Here
    {
        get => Alive(here) ? here : null;
        set => here = value;
    }

    public static readonly List<IShared> Shared = new();

    public static bool Alive(object member) => member != null && (member is not Object o || o != null);
}
