using UnityEngine;

// A place one swims in by its own rules and not the open sea's: the city under the sea, where water carries one along its streets, bells hold air and somebody comes when one's breath is gone (DeepSwum). Who lays it says where it is; the sailor's own body asks (SailorDeep).
public struct SwumWish
{
    public float ahead, side, up, yaw, pitch;
    public bool hurry;
}

public struct Swum
{
    public Vector3 eye;
    public float breath, under;
    public bool dry, led;
    public Vector3 looks;
}

public interface ISwumPlace
{
    bool Holds(Vector3 eye);
    bool Dry(Vector3 at);
    Swum Goes(Vector3 eye, SwumWish wish, float dt);
}

public static class SwumPlace
{
    public static ISwumPlace Now;

    public static bool DryAt(Vector3 at) => Now != null && Now.Holds(at) && Now.Dry(at);
}
