using System.Collections.Generic;
using UnityEngine;
using static InteriorFit;

// A cottage as it is being laid out: its rooms from the hearth's gable, its door and windows, what stands in it so far, the places that must be walked to, and its own numbers from the seed.
public sealed class InteriorWork
{
    public InteriorCottage c;
    public InteriorLayout lay;
    public float L, D, P;
    public bool two;
    public int doorRoom;
    public float d0, d1;
    public readonly List<(int wall, float from, float to, float sill, float top)> windows = new();
    public readonly List<InteriorThing> things = new();
    public readonly List<(Vector2 at, string what)> reach = new();
    public int salt;
    public InteriorThing warmBed, table, hearth;

    public float U(int k) => 0.5f + 0.5f * TestGround.Hash(c.seed, k, 1201 + salt++);

    public float H(int k) => TestGround.Hash(c.seed, k, 1201 + salt++);

    public (float u0, float u1, float v0, float v1) Room(int r) => r == 0 ? (0f, two ? P : L, 0f, D) : (P + PartitionThick, L, 0f, D);
}
