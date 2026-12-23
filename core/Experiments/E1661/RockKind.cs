// A kind of rock by its numbers alone (#1661): how thick its beds are and how hard, which way its cracks run and how far apart, how much they stray, how evenly it is cut, how it breaks when it lands and how steep a heap of it stands. Layered basalt for the Evening Door, chalk for the chalk city, granite of few cracks and great slabs.
using UnityEngine;

public sealed class RockKind
{
    public string name;
    public float hardLeast, hardMost, softLeast, softMost;
    public float hard, soft;
    public float tilt, tiltFrom;
    public float[] strikes;
    public float[] lean;
    public float[] apart;
    public float masterApart, acrossApart, bedShare, leastPiece, stray, uneven;
    public float holds, breaks, rubs;
    public Color old, fresh, stain, softColour;

    public static readonly RockKind Basalt = new()
    {
        name = "basalt", hardLeast = 3.5f, hardMost = 19f, softLeast = 0.5f, softMost = 2.6f, hard = 0.95f, soft = 0.3f, tilt = 5f, tiltFrom = 40f,
        strikes = new[] { 8f, 74f, 127f }, lean = new[] { 7f, -4f, 3f }, apart = new[] { 2.4f, 3.3f, 5.4f }, masterApart = 20f, acrossApart = 5f, bedShare = 0.5f, leastPiece = 0.7f, stray = 5f, uneven = 0.75f,
        holds = 1f, breaks = 0.5f, rubs = 0.68f,
        old = new Color(0.3f, 0.265f, 0.225f), fresh = new Color(0.5f, 0.46f, 0.41f), stain = new Color(0.15f, 0.135f, 0.115f), softColour = new Color(0.33f, 0.215f, 0.155f),
    };

    public static readonly RockKind Chalk = new()
    {
        name = "chalk", hardLeast = 0.9f, hardMost = 3.4f, softLeast = 0.15f, softMost = 0.35f, hard = 0.42f, soft = 0.3f, tilt = 2.5f, tiltFrom = 200f,
        strikes = new[] { 4f, 88f, 48f }, lean = new[] { 16f, 5f, -12f }, apart = new[] { 2.6f, 3.4f, 7f }, masterApart = 19f, acrossApart = 9f, bedShare = 0.5f, leastPiece = 0.5f, stray = 9f, uneven = 1f,
        holds = 0.5f, breaks = 0.95f, rubs = 0.62f,
        old = new Color(0.66f, 0.64f, 0.57f), fresh = new Color(0.87f, 0.86f, 0.81f), stain = new Color(0.45f, 0.44f, 0.35f), softColour = new Color(0.55f, 0.52f, 0.44f),
    };

    public static readonly RockKind Granite = new()
    {
        name = "granite", hardLeast = 7f, hardMost = 22f, softLeast = 0f, softMost = 0f, hard = 1f, soft = 1f, tilt = 11f, tiltFrom = 300f,
        strikes = new[] { 14f, 98f, 60f }, lean = new[] { 9f, -6f, 24f }, apart = new[] { 5.5f, 9f, 17f }, masterApart = 28f, acrossApart = 9f, bedShare = 0.5f, leastPiece = 1.1f, stray = 7f, uneven = 1.1f,
        holds = 1.3f, breaks = 0.3f, rubs = 0.7f,
        old = new Color(0.39f, 0.36f, 0.33f), fresh = new Color(0.62f, 0.55f, 0.49f), stain = new Color(0.2f, 0.19f, 0.175f), softColour = new Color(0.4f, 0.36f, 0.33f),
    };

    public static RockKind Of(string name) => name == "chalk" ? Chalk : name == "granite" ? Granite : Basalt;
}
