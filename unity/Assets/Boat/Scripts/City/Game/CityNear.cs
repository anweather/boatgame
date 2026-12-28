using UnityEngine;

// Whom a far city is laid for (ComesAndGoes): one's own eye, and on the machine that keeps the world every friend too, for that machine decides what happens there; and while somebody is on their way to it by a leap, as if they were there.
public sealed class CityNear
{
    readonly ComesAndGoes comes = new();

    public bool Step(Vector3 place, Vector3 eye, bool awaited) => comes.Step(awaited ? 0f : Nearest(place, eye), GameClock.FrameTookSeconds);

    static float Nearest(Vector3 place, Vector3 eye)
    {
        float near = ComesAndGoes.Off(place, eye);
        if (!Shared.Together || !Shared.Keeper) return near;
        for (int i = 0; i < Crews.Shared.Count; i++)
            if (Crews.Alive(Crews.Shared[i]) && Crews.Shared[i].IsSpawned) near = Mathf.Min(near, ComesAndGoes.Off(place, Crews.Shared[i].Feet));
        return near;
    }
}
