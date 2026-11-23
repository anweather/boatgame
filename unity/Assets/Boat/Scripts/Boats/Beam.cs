using UnityEngine;

// A spar lashed across two boats, holding them together (Boat.Lash): two canoes and two beams are a
// catamaran. The beams carry what one hull does that the other doesn't: a wave lifting one, the sail
// heeling them, one hull's weight hanging off the other as the boat rolls. That load bends a beam;
// past its strength it snaps (D2: no chance, and a sign first: it flexes and creaks as the strain
// grows). Each beam between a pair takes an equal share, so a second beam halves the strain.
public class Beam
{
    /// <summary>A spar's weight (kg).</summary>
    public const float Mass = LashPlan.BeamMass;

    /// <summary>The two boats it joins: the one the rest are lashed to, and one lashed to it.</summary>
    public readonly Boat root, other;
    /// <summary>Where it crosses them, along the root (local z, m).</summary>
    public readonly float z;
    /// <summary>The most bending it takes at its lashing (N m).</summary>
    public readonly float strength;
    public Transform look;

    /// <summary>The bending at its lashing now, smoothed over a moment (N m).</summary>
    public float Load { get; set; }
    public float Strain => strength > 0f ? Load / strength : 0f;

    /// <summary>How long it's been lashed (s): a new lashing settles for a moment before it takes load,
    /// as the two hulls come together.</summary>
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
