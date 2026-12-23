using UnityEngine;

// The water a whale moves, as the hulls feel it (#1502): the sea adds it to its waves as it adds a ring wave's (SeaHeightSources), so a raft rises a hand's breadth as she goes under and settles behind her. Drawn by SeaWhale.hlsl from the same numbers, never as a ring; it never breaks and carries nothing along.
public sealed class WhaleWave : ISeaHeightSource
{
    readonly WhaleWater water;

    public WhaleWave(WhaleWater water) => this.water = water;

    public bool Over(double world) => false;
    public float HeightAt(Vector3 at, double world) => water.HeightAt(new Vector2(at.x, at.z));
    public Vector3 FlowAt(Vector3 at, double world) => Vector3.zero;
    public float SteepnessAt(Vector3 at, double world) => 0f;
    public float BreaksOver => 0f;
    public Vector3 CrestVelocity => Vector3.zero;
    public DeckBreak Deck => default;
    public void AddAt(Vector3 at, double world, ref SeaSourceSample sample) => sample.height += water.HeightAt(new Vector2(at.x, at.z));

    public bool DrawnRing(double world, out Vector4 place, out Vector4 crest, out Vector4 way, out Vector4 more, out float white)
    {
        place = crest = way = more = Vector4.zero;
        white = 0f;
        return false;
    }

    public bool Misses(Vector3 least, Vector3 most, double world)
    {
        for (int i = 0; i < water.whales; i++)
            if (Within(water.rounds[i], water.rounds[i].z, least, most)) return false;
        for (int i = 0; i < water.printed; i++)
            if (Within(water.prints[i], water.prints[i].z * 2f, least, most)) return false;
        return true;
    }

    static bool Within(Vector4 at, float reach, Vector3 least, Vector3 most) =>
        at.x > least.x - reach && at.x < most.x + reach && at.y > least.z - reach && at.y < most.z + reach;
}
