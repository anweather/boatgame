// The sounds asked for by name (Once, which may begin some seconds late, as a sound from far off does, and Lifted: answered by the sound module), and how much a great city's built land between the ears and the surf shelters it (S03: LandBetween, set by the city while it is laid; ShelterOver halves the surf each ShelterHalves metres of land past ShelterFrom). Whoever knows the air is dead says how still it is (Stills, until StillsNoMore), and the stillest of them takes away the last of the wind in the ears, which otherwise is never quite nothing (Stirring).
using System.Collections.Generic;
using UnityEngine;

public static class Sounds
{
    public interface IAnswer
    {
        void Once(string name, Vector3? at, float volume, float pitch, float near, float far, float late, float degreesWide);

        void Lifted(float lift);

        void Ready(string name);
    }

    static IAnswer answer;

    public static bool Answered => answer != null;

    public static void AnsweredBy(IAnswer by) => answer = by;

    public static void Once(string name, Vector3? at, float volume, float pitch = 1f, float near = 2f, float far = 120f, float late = 0f, float degreesWide = 0f) => answer?.Once(name, at, volume, pitch, near, far, late, degreesWide);

    public static void Lifted(float lift) => answer?.Lifted(lift);

    public static void Ready(string name) => answer?.Ready(name);

    public const float ShelterFrom = 15f, ShelterHalves = 10f, ShelterStep = 4f;

    public static System.Func<Vector3, Vector3, float> LandBetween;

    static readonly List<System.Func<float>> stillness = new();

    public static void Stills(System.Func<float> by)
    {
        if (!stillness.Contains(by)) stillness.Add(by);
    }

    public static void StillsNoMore(System.Func<float> by) => stillness.Remove(by);

    public static float Stirring
    {
        get
        {
            float still = 0f;
            foreach (var by in stillness) still = Mathf.Max(still, by());
            return 1f - Mathf.Clamp01(still);
        }
    }

    public static float ShelterOver(float landMetres) => Mathf.Pow(0.5f, Mathf.Max(0f, landMetres - ShelterFrom) / ShelterHalves);

    public static float Shelter(Vector3 ear, Vector3 from) => LandBetween != null ? ShelterOver(LandBetween(ear, from)) : 1f;
}
