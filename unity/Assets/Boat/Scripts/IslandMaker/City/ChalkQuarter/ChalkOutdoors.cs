using UnityEngine;

// What the chalk quarter's outdoor works share: their stuffs and small sums.
public static class ChalkOutdoors
{
    public const string White = ChalkParts.White, Flint = ChalkParts.Flint, Sarsen = ChalkParts.Sarsen, Oak = ChalkParts.Oak, Dark = ChalkParts.DarkOak, Grey = ChalkParts.GreyOak, Ash = ChalkParts.Ash, Iron = ChalkParts.Iron, Wool = ChalkParts.Wool, Blue = ChalkParts.Blue, Pale = ChalkParts.PaleBlue, Gold = ChalkParts.Gold, Linen = ChalkParts.Linen, Red = ChalkParts.Red, Straw = ChalkParts.Straw, Rope = ChalkParts.Rope;

    public static float U(int k, int salt) => ChalkParts.U(77, k, salt);

    public static KitRecipe Trough(float wide) => ChalkThings.Piece("spring trough", wide, 1f, 5, r =>
    {
        r.Box(Sarsen, new Vector3(0f, -0.3f, 0f), new Vector3(wide, 0.62f, 0.14f));
        r.Box(Sarsen, new Vector3(0f, -0.3f, 0.86f), new Vector3(wide, 0.62f, 1f));
        foreach (float x in new[] { 0f, wide - 0.16f }) r.Box(Sarsen, new Vector3(x, -0.3f, 0.14f), new Vector3(x + 0.16f, 0.62f, 0.86f));
        r.Box(ChalkParts.Spring, new Vector3(0.16f, 0f, 0.14f), new Vector3(wide - 0.16f, 0.5f, 0.86f));
        r.Box(White, new Vector3(wide * 0.5f - 0.4f, 0f, 1f), new Vector3(wide * 0.5f + 0.4f, 1.5f, 1.4f));
        r.Box(Flint, new Vector3(wide * 0.5f - 0.42f, 0.95f, 0.98f), new Vector3(wide * 0.5f + 0.42f, 1.15f, 1.42f));
        r.Add(SolidShape.Prism, Sarsen, new Vector3(wide * 0.5f, 1.68f, 1.2f), new Vector3(1f, 0.36f, 0.56f), Quaternion.identity);
        ChalkParts.Bar(r, Iron, new Vector3(wide * 0.5f, 1.02f, 1.02f), new Vector3(wide * 0.5f, 0.95f, 0.66f), 0.09f);
        ChalkParts.Bar(r, ChalkParts.Spring, new Vector3(wide * 0.5f, 0.92f, 0.66f), new Vector3(wide * 0.5f, 0.48f, 0.6f), 0.06f);
        r.Add(SolidShape.Round, Oak, new Vector3(0.35f, 0.2f, -0.35f), new Vector3(0.36f, 0.4f, 0.36f), Quaternion.identity);
    });

    public static KitRecipe Bench() => ChalkThings.Piece("sarsen bench", 1.7f, 0.46f, 3, r =>
    {
        foreach (float x in new[] { 0.1f, 1.2f }) r.Box(Sarsen, new Vector3(x, -0.15f, 0.04f), new Vector3(x + 0.4f, 0.38f, 0.42f));
        r.Box(Oak, new Vector3(0f, 0.38f, 0f), new Vector3(1.7f, 0.46f, 0.46f));
        r.Rest(new Vector3(0.85f, 0.46f, 0.23f), 180f, RestPose.Seat, 2);
    });
}
