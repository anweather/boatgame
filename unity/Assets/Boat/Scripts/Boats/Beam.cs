using UnityEngine;

// A spar lashed across two boats, holding them together (Boat.Lash): two canoes and two beams are a
// catamaran. The beams carry what one hull does that the other doesn't: a wave lifting one, the sail
// heeling them, one hull's weight hanging off the other as the boat rolls. That load bends a beam;
// past its strength it snaps (D2: no chance, and a sign first: it flexes and creaks as the strain
// grows). Each beam between a pair takes an equal share, so a second beam halves the strain.
public class Beam
{
    public const float Mass = LashPlan.BeamMass;

    public readonly Boat root, other;
    public readonly float z;
    public readonly float strength;
    public Transform look;

    public float Load { get; set; }
    public float Strain => strength > 0f ? Load / strength : 0f;

    public float Age { get; set; }
    public const float Settle = 2f;

    public Beam(Boat root, Boat other, float z, float strength)
    {
        this.root = root;
        this.other = other;
        this.z = z;
        this.strength = strength;
    }
}
