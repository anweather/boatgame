using UnityEngine;

public static class Sounds
{
    public interface IAnswer
    {
        void Once(string name, Vector3? at, float volume, float pitch, float near, float far);

        void Lifted(float lift);
    }

    static IAnswer answer;

    public static bool Answered => answer != null;

    public static void AnsweredBy(IAnswer by) => answer = by;

    public static void Once(string name, Vector3? at, float volume, float pitch = 1f, float near = 2f, float far = 120f) => answer?.Once(name, at, volume, pitch, near, far);

    public static void Lifted(float lift) => answer?.Lifted(lift);
}
