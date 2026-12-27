using UnityEngine;

// How a whale is heard (#1502): the names her sounds are asked for by (the sound module makes them, WhaleRecipes), how loud each is at its source, from where it begins to fall and where it is gone, how late a sound comes over the sea, and how often the old one sings a phrase.
public static class WhaleHeard
{
    public const string BlowName = "Whale: blow", DrawName = "Whale: draw", DripName = "Whale: drip", SongName = "Whale: song", HumName = "Whale: hum";
    public const float BlowLoud = 0.95f, BlowNear = 45f, BlowFar = 3000f, DrawLoud = 0.5f, DrawNear = 10f, DrawFar = 260f, DripLoud = 0.5f, DripNear = 9f, DripFar = 220f;
    public const float SongLoud = 0.8f, SongNear = 400f, SongFar = 4000f, HumLoud = 0.3f, SoundSpeed = 343f, PhraseSeconds = 15f, PhraseEvery = 19f;

    public static float Late(float metres) => metres / SoundSpeed;

    public static float Fall(float distance, float near, float far)
    {
        if (distance >= far) return 0f;
        float edge = Mathf.InverseLerp(far * 0.6f, far, distance);
        return (distance <= near ? 1f : near / distance) * (1f - edge * edge * (3f - 2f * edge));
    }
}
