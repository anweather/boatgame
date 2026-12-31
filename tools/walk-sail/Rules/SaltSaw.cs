using UnityEngine;

// The long saw at the landing of the White Salt City (GLOSSARY: a thing between two): a blade with a grip at each end, over a block of rose salt. It bites only when it is pulled, so two sit into a beat, one pull each; one alone has to push it back between two pulls, which bites nothing and takes longer. One press is three pulls, each made as soon as the blade is at the other end, so nobody has to be quick. The cut goes down pull by pull until a slab comes off. On the ground, x and z.
public static class SaltSaw
{
    public const float Reach = 1.7f, LetsGo = 2.6f, Pull = 0.7f, Push = 1.2f, Bite = 0.1112f, Patient = 2.2f, Dips = 4f, Throws = 3.6f, KneeDeep = 0.35f;

    public const int Pulls = 3;

    public static float Side(int end) => end == 1 ? -1f : 1f;

    public static bool MayPull(float blade, int end) => blade * Side(end) < 0f;

    public static float Cut(float cut) => Mathf.Min(1f, cut + Bite);

    public static float Goes(float blade, float to, float dt, bool pushed) => Mathf.MoveTowards(blade, to, 2f * dt / (pushed ? Push : Pull));

    public static bool Pushes(bool friend, float waited) => !friend || waited > Patient;

    public static bool Reaches(Vector2 at, Vector2 thing) => (at - thing).magnitude < Reach;
}
