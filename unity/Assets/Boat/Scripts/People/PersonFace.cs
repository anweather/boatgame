using UnityEngine;

// What a face can do, by the names of the shapes in the models: a smile, the looks, a blink, the five shapes of a mouth that speaks and the four ways the eyes turn; and how the parts of a moment become one face: feelings held to a whole, the mouth's part of a feeling giving way to speech, the eyes' turn split into its shapes, and a blink that ends shut and never past it.
public enum FaceShape
{
    Smile, Blink, Worry, Surprise, Effort, Laugh, Sad, Afraid, Stern, Tired, Cold, Moved, Proud, Listening, BrowUp, Squint, SayAh, SayEe, SayOh, SayOo, SayMm,
    LookLeft, LookRight, LookUp, LookDown,
}

public static class PersonFace
{
    public const int Count = 25, InMoves = 21;
    public const float MostFelt = 1.25f, SpeechTakes = 0.45f, MostTurned = 1.2f, OwnMostTurned = 1.1f;

    public static readonly string[] Names = System.Enum.GetNames(typeof(FaceShape));

    public static readonly FaceShape[] Feelings =
    {
        FaceShape.Smile, FaceShape.Laugh, FaceShape.Surprise, FaceShape.Worry, FaceShape.Afraid, FaceShape.Effort, FaceShape.Cold, FaceShape.Tired, FaceShape.Sad, FaceShape.Moved, FaceShape.Proud, FaceShape.Stern, FaceShape.Listening,
    };

    public static readonly FaceShape[] Says = { FaceShape.SayAh, FaceShape.SayEe, FaceShape.SayOh, FaceShape.SayOo };

    public static float Lid(FaceShape f) => f switch
    {
        FaceShape.Sad => 0.27f, FaceShape.Tired => 0.55f, FaceShape.Proud => 0.2f, FaceShape.Effort => 0.55f, FaceShape.Laugh => 0.45f, FaceShape.Smile => 0.15f, FaceShape.Squint => 0.45f, FaceShape.Cold => 0.4f, FaceShape.Moved => 0.22f,
        FaceShape.Stern => 0.18f, FaceShape.LookDown => 0.27f, FaceShape.Surprise => -0.35f, FaceShape.Afraid => -0.4f, FaceShape.Listening => -0.12f, FaceShape.BrowUp => -0.07f, FaceShape.Worry => -0.08f, FaceShape.LookUp => -0.08f, _ => 0f,
    };

    public static float MouthOf(FaceShape f) => f switch
    {
        FaceShape.Laugh => 0.75f, FaceShape.Surprise => 0.7f, FaceShape.Afraid => 0.6f, FaceShape.Effort => 0.5f, FaceShape.Cold => 0.5f, FaceShape.Smile => 0.35f, FaceShape.Sad => 0.3f, FaceShape.Worry => 0.3f, FaceShape.Tired => 0.2f, _ => 0f,
    };

    public static void Together(float[] felt, Vector2 feltGaze, PersonLife life, float[] whole)
    {
        for (int i = 0; i < Count; i++) whole[i] = i < InMoves ? felt[i] : 0f;
        whole[(int)FaceShape.BrowUp] += life.BrowUp;
        whole[(int)FaceShape.Smile] += life.Smile;
        float x = Mathf.Clamp(life.Gaze.x / PersonLife.EyeTurn, -OwnMostTurned, OwnMostTurned) + feltGaze.x, y = Mathf.Clamp(life.Gaze.y / PersonLife.EyeUp, -OwnMostTurned, OwnMostTurned) + feltGaze.y;
        whole[(int)FaceShape.LookLeft] = Mathf.Clamp(x, 0f, MostTurned);
        whole[(int)FaceShape.LookRight] = Mathf.Clamp(-x, 0f, MostTurned);
        whole[(int)FaceShape.LookUp] = Mathf.Clamp(y, 0f, MostTurned);
        whole[(int)FaceShape.LookDown] = Mathf.Clamp(-y, 0f, MostTurned);
        float sum = 0f, busy = 0f, talk = 0f, lids = 0f;
        foreach (var f in Feelings) sum += Mathf.Max(0f, whole[(int)f]);
        if (sum > MostFelt)
            foreach (var f in Feelings) whole[(int)f] *= MostFelt / sum;
        foreach (var f in Feelings) busy += whole[(int)f] * MouthOf(f);
        foreach (var f in Says) talk += life.Mouth[f];
        foreach (var f in Feelings) whole[(int)f] *= 1f - SpeechTakes * MouthOf(f) * Mathf.Min(1f, talk * 1.5f);
        for (int f = (int)FaceShape.SayAh; f <= (int)FaceShape.SayMm; f++) whole[f] += life.Mouth[(FaceShape)f] * Mathf.Max(0.25f, 1f - 0.7f * busy);
        for (int f = 0; f < Count; f++) lids += whole[f] * Lid((FaceShape)f);
        float want = Mathf.Max(whole[(int)FaceShape.Blink], life.Shut);
        whole[(int)FaceShape.Blink] = Mathf.Clamp(Mathf.Max(want * (1f - lids), Mathf.Min(0f, 1.02f - lids)), -0.6f, 1.4f);
    }
}
