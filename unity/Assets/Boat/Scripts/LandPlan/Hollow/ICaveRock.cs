// The rock of a cave as a body, a raft or a pole asks it: how far any place lies out in the air (above nothing) or in rock (below), which way is out, and how high the water stands there. PassageRock answers by the sums the cave is worn by, PassageShape by the triangles the game collides with.
using UnityEngine;

public interface ICaveRock
{
    PassageNet Net { get; }
    float Air(float x, float y, float z);
    Vector3 Out(float x, float y, float z, float e);
    float WaterAt(float x, float y, float z);
}
