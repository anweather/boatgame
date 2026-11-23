using UnityEngine;

// A crew member for tests (B27): a weight standing at a place on a deck, its hands empty. Add one to a
// boat's Crew and the boat weighs it there, and the players aboard keep their room from it.
public class CrewStub : ICrew
{
    public Vector3 Place { get; set; }
    public float High { get; set; } = CrewSums.KneelHigh;
    public bool HasTiller => false;
    public float Steer => 0f;
    public float Throttle => 0f;
    public float OarPort => 0f;
    public float OarStarboard => 0f;
    public bool Bailing => false;
    public float Anchoring => 0f;
}
