using UnityEngine;

// One of a boat's crew, as the boat sees it (Boat reads these every physics step): a hand on the
// tiller and which way it pushes it, a motor's throttle, how hard each side's oar is pulled, and
// whether it is bailing, and what it does with the anchor's line. A player on this machine (Sailor), or on another (Net/NetSailor).
public interface ICrew
{
    bool HasTiller { get; }
    float Steer { get; }
    float Throttle { get; }
    float OarPort { get; }
    float OarStarboard { get; }
    bool Bailing { get; }
    /// <summary>1 letting the anchor's line out, -1 hauling it in.</summary>
    float Anchoring { get; }
    /// <summary>Where it stands on the boat's deck, in the boat's own frame (B27: its weight is there).</summary>
    Vector3 Place { get; }
    float High { get; }
}

public interface ICrewMember : ICrew
{
    bool Seated { get; }
    bool AtTheOars { get; }
}
