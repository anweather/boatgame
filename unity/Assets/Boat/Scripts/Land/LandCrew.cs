using UnityEngine;

public interface ILandCrew : IHere
{
    Component Deck { get; }
    bool CanBoard { get; }
    Transform LookedAt { get; }
    bool[] Laden { get; }
    int Carrying { get; set; }
    bool Reaching { get; set; }
    bool LoosePuts { get; set; }
    bool HandHeld { get; }
    bool Digging { get; }
    float Yaw { get; }
    float Weary { get; set; }
    bool Sinking { get; set; }
    Shocked Shock { get; }
    float Hauls { get; set; }
    bool Holds(int hand);
    bool Down(int hand);
    bool Closed(int hand);
    Vector3 Palm(int hand, out Vector3 facing);
    void Rested();
    void Strand(Vector3 where, float facing);
    void Carried(Vector3 by);
    void WakeLying(Vector3 where, float facing);
    bool Lies { get; }
    bool Sits { get; }
    bool Crouches { get; }
    void BoardAt(Component deck, Vector3 where);
}

public static class LandCrew
{
    public static ILandCrew Mine => Crews.Here as ILandCrew;

    public static LooseThings Things => LooseThings.Instance;
}
