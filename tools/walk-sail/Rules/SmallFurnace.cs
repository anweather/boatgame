using UnityEngine;

// The small furnace at the landing of the Smoking Mountain (GLOSSARY: a thing between two): one press works the bellows for four strokes, each makes its fire hotter, and it cools by itself, slowly enough for somebody who is in no hurry; while it is hot enough the glass on the pipe grows at its mouth. Two make a float in one go, one at the bellows and one at the pipe; one alone blows it hot, hurries round to the mouth, and does so twice. And the stone that floats: how far a thrown piece flies. On the ground, x and z.
public static class SmallFurnace
{
    public const float Reach = 1.9f, AtTheMouth = 1.5f, Stroke = 0.22f, Cools = 0.045f, Hot = 0.45f, Ready = 0.8f, Grown = 11f, Beat = 0.6f, Speed = 10f, Falls = 9.8f, Dark = 0.12f;

    public const int Strokes = 4;

    public static float Struck(float heat) => Mathf.Min(1f, heat + Stroke);

    public static float Goes(float heat, float dt) => Mathf.Max(Dark, heat - Cools * dt);

    public static float Grows(float grown, float heat, float dt) => heat < Hot ? grown : Mathf.Min(1f, grown + dt / Grown);

    public static bool Reaches(Vector2 at, Vector2 thing) => (at - thing).magnitude < Reach;

    public static bool Blows(Vector2 at, Vector2 mouth) => (at - mouth).magnitude < AtTheMouth;

    public static float FliesFor(float rises, float above) => (rises * Speed + Mathf.Sqrt(rises * Speed * rises * Speed + 2f * Falls * Mathf.Max(0.1f, above))) / Falls;
}
