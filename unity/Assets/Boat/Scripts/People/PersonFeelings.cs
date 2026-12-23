using UnityEngine;

// What a face feels, eased: any two looks asked for at once are mixed as asked, each comes on softly and goes slower than it came (a surprise fast, tiredness slowly), and what is no longer asked for fades out by itself.
public sealed class PersonFeelings
{
    readonly float[] asked = new float[PersonFace.InMoves], going = new float[PersonFace.InMoves], felt = new float[PersonFace.InMoves];

    public float[] Felt => felt;

    public float this[FaceShape f] => felt[(int)f];

    public static float Comes(FaceShape f) => f switch { FaceShape.Surprise => 26f, FaceShape.Afraid => 20f, FaceShape.Effort => 18f, FaceShape.BrowUp => 24f, FaceShape.Tired => 3f, FaceShape.Cold => 5f, _ => 10f };

    public static float Goes(FaceShape f) => f switch { FaceShape.Effort => 12f, FaceShape.Surprise => 7f, FaceShape.BrowUp => 9f, FaceShape.Tired => 2f, _ => 4.5f };

    public void Feel(FaceShape f, float how) => asked[(int)f] = Mathf.Max(asked[(int)f], how);

    public void Feel(FaceShape a, float howA, FaceShape b, float howB)
    {
        Feel(a, howA);
        Feel(b, howB);
    }

    public void Step(float dt)
    {
        for (int i = 0; i < felt.Length; i++)
        {
            var f = (FaceShape)i;
            float k = 1f - Mathf.Exp(-dt * (asked[i] > felt[i] ? Comes(f) : Goes(f)));
            going[i] += (asked[i] - going[i]) * k;
            felt[i] += (going[i] - felt[i]) * k;
            if (asked[i] == 0f && felt[i] < 1e-4f) going[i] = felt[i] = 0f;
            asked[i] = 0f;
        }
    }
}
