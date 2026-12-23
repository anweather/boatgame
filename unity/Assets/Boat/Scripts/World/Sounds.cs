// The sounds asked for by name (Once, Lifted: answered by the sound module), and how much a great city's built land between the ears and the surf shelters it (S03: LandBetween, set by the city while it is laid; ShelterOver halves the surf each ShelterHalves metres of land past ShelterFrom).
using UnityEngine;

public static class Sounds
{
    public interface IAnswer
    {
        void Once(string name, Vector3? at, float volume, float pitch, float near, float far, float degreesWide);

        void Lifted(float lift);

        void Ready(string name);
    }

    static IAnswer answer;

    public static bool Answered => answer != null;

    public static void AnsweredBy(IAnswer by) => answer = by;

    public static void Once(string name, Vector3? at, float volume, float pitch = 1f, float near = 2f, float far = 120f, float degreesWide = 0f) => answer?.Once(name, at, volume, pitch, near, far, degreesWide);

    public static void Lifted(float lift) => answer?.Lifted(lift);

    public static void Ready(string name) => answer?.Ready(name);

    public const float ShelterFrom = 15f, ShelterHalves = 10f, ShelterStep = 4f;

    public static System.Func<Vector3, Vector3, float> LandBetween;

    public static float ShelterOver(float landMetres) => Mathf.Pow(0.5f, Mathf.Max(0f, landMetres - ShelterFrom) / ShelterHalves);

    public static float Shelter(Vector3 ear, Vector3 from) => LandBetween != null ? ShelterOver(LandBetween(ear, from)) : 1f;
}
