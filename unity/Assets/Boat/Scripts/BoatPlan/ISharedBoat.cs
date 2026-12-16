using UnityEngine;

public interface ISharedBoat
{
    bool IsSpawned { get; }
    ulong Id { get; }
    void AskMoor(int post, float length);
    void AskPeg(bool on);
    void AskBatten(bool on);
    void AskStep(ulong spareOn);
    void AskLash(ulong other, ulong spareOn);
    void AskHarpoon(HarpoonAsk ask, Vector2 aim, float seconds);
    void Jump(Vector3 to, Quaternion turned);
}
