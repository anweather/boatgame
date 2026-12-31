// What an island's far shape is told of its broken rock before the island is raised (643): asked for by the island maker once the island is near enough to be raised soon (RockAsked, one for an island however often its plan is made anew), found by whoever lays the rock (Land/RockAfar) when the far shape is first worked out.
using UnityEngine;

public interface IRockAfar
{
    float Stands(Vector2 local, float ground);
    float Share(Vector2 local);
    Color Over(Vector2 local, Color ground);
    bool Refuses(Vector2 local);
    int Finer { get; }
    Color Ledge { get; }
    System.Func<Vector3, uint> Masses();
    void LetGo();
}

public sealed class RockAsked
{
    IRockAfar found;
    bool looked;

    public IRockAfar Found
    {
        get
        {
            lock (this) return found;
        }
    }

    public void Look(System.Func<IRockAfar> how)
    {
        lock (this)
        {
            if (looked) return;
            (looked, found) = (true, how());
        }
    }
}
