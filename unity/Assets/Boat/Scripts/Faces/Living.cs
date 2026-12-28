using System.Collections.Generic;
using UnityEngine;

// The people and things of a place as an ear needs them (-ears): whoever draws a village or a town hands it over (Living.Here), and says who is near, where they stand, what their hands are doing and how far into it, which of the place's things stand near (a fire, a well, a quay), and what its people sound like all talking at once; the sound module makes them heard. Nothing here is heard by itself.
public enum LivingAge { Child, Grown, Old }

public struct LivingSoul
{
    public int id;
    public Vector3 at;
    public string does;
    public LivingAge age;
    public bool woman, talks, walks, indoors, crafts, sells;
    public float into, cycle, voice;
}

public readonly struct LivingThing
{
    public readonly string what;
    public readonly Vector3 at;

    public LivingThing(string what, Vector3 at)
    {
        this.what = what;
        this.at = at;
    }
}

public interface ILivingPlace
{
    string Town { get; }
    int Seed { get; }
    int People { get; }
    Vector3 Middle { get; }
    float Reach { get; }
    float Hour { get; }
    float RainWithin { get; }
    bool OwnBeasts { get; }
    IReadOnlyList<LivingThing> Things { get; }
    void Near(Vector3 ear, float metres, List<LivingSoul> into);
    IReadOnlyList<HumLine> Murmurs(int count);
    void Speaks(Vector3 ear, double clock);
}

public static class Living
{
    static readonly List<ILivingPlace> here = new();

    public static IReadOnlyList<ILivingPlace> Here => here;

    public static void Laid(ILivingPlace place)
    {
        if (place != null && !here.Contains(place)) here.Add(place);
    }

    public static void Gone(ILivingPlace place) => here.Remove(place);
}
