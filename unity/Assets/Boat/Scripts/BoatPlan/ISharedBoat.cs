using UnityEngine;

public interface ISharedBoat
{
    bool IsSpawned { get; }
    ulong Id { get; }
    void AskMoor(int post, float length, Vector3 top);
    void AskPeg(bool on);
    void AskRailPeg(int cut);
    void AskBatten(bool on);
    void AskStep(ulong spareOn);
    void AskLash(ulong other, ulong spareOn);
    void AskHarpoon(HarpoonAsk ask, Vector2 aim, float seconds);
    void Jump(Vector3 to, Quaternion turned);
    void AskBreakMast();
    void AskStory(int deed);
    void AskBlow(Vector3 force, Vector3 at);
    void TellIcebergStruck(Vector3 at, float closing);
}
