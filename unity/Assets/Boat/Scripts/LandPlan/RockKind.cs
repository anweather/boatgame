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
    public float holds, breaks, rubs, rough;
    public Color old, fresh, stain, softColour;

    public static readonly RockKind Basalt = new()
    {
        name = "basalt", hardLeast = 3.5f, hardMost = 19f, softLeast = 0.5f, softMost = 2.6f, hard = 0.95f, soft = 0.3f, tilt = 5f, tiltFrom = 40f,
        strikes = new[] { 8f, 74f, 127f }, lean = new[] { 7f, -4f, 3f }, apart = new[] { 2.4f, 3.3f, 5.4f }, masterApart = 20f, acrossApart = 5f, bedShare = 0.5f, leastPiece = 0.7f, stray = 5f, uneven = 0.75f,
        holds = 1f, breaks = 0.5f, rubs = 0.68f, rough = 0.6f,
        old = new Color(0.155f, 0.137f, 0.117f), fresh = new Color(0.31f, 0.285f, 0.25f), stain = new Color(0.062f, 0.056f, 0.05f), softColour = new Color(0.2f, 0.115f, 0.075f),
    };

    public static readonly RockKind Chalk = new()
    {
        name = "chalk", hardLeast = 1.4f, hardMost = 6f, softLeast = 0.15f, softMost = 0.35f, hard = 0.42f, soft = 0.3f, tilt = 2.5f, tiltFrom = 200f,
        strikes = new[] { 4f, 88f, 48f }, lean = new[] { 16f, 5f, -12f }, apart = new[] { 2.6f, 3.4f, 7f }, masterApart = 19f, acrossApart = 9f, bedShare = 0.5f, leastPiece = 0.5f, stray = 9f, uneven = 1f,
        holds = 0.5f, breaks = 0.95f, rubs = 0.62f, rough = 0.3f,
        old = new Color(0.5f, 0.48f, 0.41f), fresh = new Color(0.74f, 0.73f, 0.68f), stain = new Color(0.24f, 0.235f, 0.17f), softColour = new Color(0.55f, 0.52f, 0.44f),
    };

    public static readonly RockKind Sandstone = new()
    {
        name = "sandstone", hardLeast = 1.8f, hardMost = 9f, softLeast = 0.4f, softMost = 1.8f, hard = 0.8f, soft = 0.22f, tilt = 3f, tiltFrom = 120f,
        strikes = new[] { 5f, 92f, 60f }, lean = new[] { 5f, -3f, 4f }, apart = new[] { 3f, 4.4f, 9f }, masterApart = 17f, acrossApart = 6f, bedShare = 0.6f, leastPiece = 0.7f, stray = 5f, uneven = 0.9f,
        holds = 0.8f, breaks = 0.7f, rubs = 0.66f, rough = 0.45f,
        old = new Color(0.27f, 0.18f, 0.115f), fresh = new Color(0.46f, 0.32f, 0.2f), stain = new Color(0.11f, 0.075f, 0.055f), softColour = new Color(0.33f, 0.16f, 0.09f),
    };

    public static readonly RockKind Granite = new()
    {
        name = "granite", hardLeast = 7f, hardMost = 22f, softLeast = 0f, softMost = 0f, hard = 1f, soft = 1f, tilt = 11f, tiltFrom = 300f,
        strikes = new[] { 14f, 98f, 60f }, lean = new[] { 9f, -6f, 24f }, apart = new[] { 2.8f, 11f, 19f }, masterApart = 26f, acrossApart = 15f, bedShare = 0.5f, leastPiece = 1.1f, stray = 11f, uneven = 1.1f,
        holds = 1.3f, breaks = 0.3f, rubs = 0.7f, rough = 0.7f,
        old = new Color(0.23f, 0.21f, 0.19f), fresh = new Color(0.42f, 0.36f, 0.31f), stain = new Color(0.09f, 0.085f, 0.08f), softColour = new Color(0.23f, 0.21f, 0.19f),
    };

    public static readonly RockKind[] All = { Basalt, Chalk, Sandstone, Granite };

    public static RockKind Of(string name) => System.Array.Find(All, k => k.name == (name == WallSets.Columns ? Basalt.name : name)) ?? throw new System.ArgumentException($"no rock {name}");
}
