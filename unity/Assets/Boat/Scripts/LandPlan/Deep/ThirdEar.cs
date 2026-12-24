using UnityEngine;

// What one's ears are told of the third note this moment (brief 390): what each throat near hums, how near and to which side, a friend's among them; one's own; the chord in the skull; where in the town's own hum it is. The city says it, the sound module's ThirdPlayed makes it heard; with nobody to say it, nothing is.
public sealed class ThirdEar
{
    public const float Theirs = 0.15f, Friend = 0.17f, Town = 0.13f;
    public const int Throats = 8, TownThroat = 3, FriendsFrom = 4;

    public static readonly ThirdEar Now = new();

    static readonly float[] reach = { 7f, 4.2f, 5f };

    public struct Said
    {
        public float near, hz, side, r0, r1, r2, l0, l1, l2;
    }

    public readonly Said[] said = new Said[Throats];
    public float ownRatio = 1f, ownLoud, skull;
    public bool townSoon;
    public double townAt = double.MinValue;

    public static Said Of(ThirdSung sung, int i, float metres, float side)
    {
        int f = ThirdKeeping.Family(i);
        var n = sung.notes[i];
        return new Said { near = Theirs * DeepHearing.Hum(metres, reach[i]), hz = DeepHearing.HumHz(metres), side = side, r0 = ReefChord.Of(f, 0), r1 = ReefChord.Of(f, 1), r2 = ReefChord.Of(f, 2), l0 = n[0], l1 = n[1], l2 = n[2] };
    }

    public static Said OfFriend(float ratio, float loud, float metres, float side) => new() { near = Friend * ThirdNote.Between(metres), hz = DeepHearing.HumHz(metres), side = side, r0 = ratio, l0 = loud };

    public static Said OfTown(float loud) => new() { near = Town, hz = 1200f, r2 = ReefChord.Of(ReefChord.Lacking, 2), l2 = loud };

    public static float Aside(Vector3 to, Vector3 right) => to.sqrMagnitude < 1e-6f ? 0f : Vector3.Dot(to, right) / Mathf.Max(0.5f, to.magnitude);

    public void Silent()
    {
        System.Array.Clear(said, 0, Throats);
        (ownLoud, skull, townAt, townSoon) = (0f, 0f, double.MinValue, false);
    }

    public void Takes(ThirdEar from)
    {
        System.Array.Copy(from.said, said, Throats);
        (ownRatio, ownLoud, skull, townAt) = (from.ownRatio, from.ownLoud, from.skull, from.townAt);
    }
}
