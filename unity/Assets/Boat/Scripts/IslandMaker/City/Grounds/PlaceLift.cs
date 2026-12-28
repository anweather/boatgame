using UnityEngine;

// The lift one arrives by at a place high over the cloud (-town, the city above the clouds), as plain data and sums: the basket and the barrel that weighs it, pieces of the place's plan by name and so left out of what stands still, the wheel their rope runs over, how far under its head the basket sets out and how long it takes; how far down it is at a second (Down) and how it sways (Sway), slow through the grey at first, then quicker, then easing to its head. The walking page's Lift (page/peak.js) goes by the same numbers.
public sealed class PlaceLift
{
    public const float Rise = 742f, Lasts = 74f, Grey = 26f, First = 0.12f, Swings = 0.05f, SwingsAt = 0.9f, StillAt = 40f;

    public readonly string basket, barrel;
    public readonly Vector3 basketAt, barrelAt, axle;
    public readonly float half, wheel;

    public PlaceLift(string basket, Vector3 basketAt, string barrel, Vector3 barrelAt, Vector3 axle, float wheel, float half)
    {
        this.basket = basket;
        this.basketAt = basketAt;
        this.barrel = barrel;
        this.barrelAt = barrelAt;
        this.axle = axle;
        this.wheel = wheel;
        this.half = half;
    }

    public bool Moves(string piece) => piece == basket || piece == barrel;

    static float Soft(float v)
    {
        v = Mathf.Clamp01(v);
        return v * v * (3f - 2f * v);
    }

    public static float Down(float seconds)
    {
        float u = Mathf.Clamp01(seconds / Lasts), slow = Grey / Lasts;
        return Rise * (1f - (u < slow ? First * (u / slow) : First + (1f - First) * Soft((u - slow) / (1f - slow))));
    }

    const float Between = 0.1f, Quickest = 20.5f;

    public static float Hurries(float seconds) => Mathf.Clamp01((Down(seconds) - Down(seconds + Between)) / (Between * Quickest));

    public static float Sway(float seconds, float down) => Swings * Mathf.Sin(seconds * SwingsAt) * Mathf.Min(1f, down / StillAt);

    public Vector3 BasketAt(float seconds)
    {
        float down = Down(seconds);
        return basketAt + new Vector3(Sway(seconds, down), -down, 0f);
    }

    public bool Holds(Vector3 from) => Mathf.Abs(from.x) < half + 0.2f && Mathf.Abs(from.z) < half + 0.2f && from.y > -0.5f && from.y < 2.5f;

    public bool OnItsWay(Vector3 feet) => Mathf.Abs(feet.x - basketAt.x) < half + 0.2f && Mathf.Abs(feet.z - basketAt.z) < half + 0.2f && feet.y < basketAt.y - 0.5f && feet.y > basketAt.y - Rise - 1f;

    public Vector3 BarrelAt(float seconds) => barrelAt + Vector3.down * (Rise - Down(seconds));
}
