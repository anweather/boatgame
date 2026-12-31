using UnityEngine;

public interface ILandCrew : IHere
{
    bool CanBoard { get; }
    Transform LookedAt { get; }
    bool Reaching { get; set; }
    bool LoosePuts { get; set; }
    bool Digging { get; }
    float Weary { get; set; }
    bool Sinking { get; set; }
    Shocked Shock { get; }
    float Hauls { get; set; }
    void Rested();
    void WakeLying(Vector3 where, float facing);
    bool Lies { get; }
}

public static class LandCrew
{
    public static ILandCrew Mine => Crews.Here as ILandCrew;

    public static LooseThings Things => LooseThings.Instance;
}
