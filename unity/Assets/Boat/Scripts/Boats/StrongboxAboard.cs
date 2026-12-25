using UnityEngine;

// Where the ship's strongbox stands (#1563), in her hull's frame: in the stern room against the port side, under the shelves and between the casks and the table's benches, in both of the ship's dressings, its front inboard (Turn). A chest of the size handed in stands off her curved side by its nearest corner.
public static class StrongboxAboard
{
    public const float Along = -10.02f, OffTheSide = 0.05f, Turn = 90f;

    public static Vector3 At(float wide, float deep, float high)
    {
        float floor = ShipPlan.MainDeck, side = float.PositiveInfinity;
        foreach (float along in new[] { -wide * 0.5f, 0f, wide * 0.5f })
            foreach (float up in new[] { 0f, high }) side = Mathf.Min(side, ShipParts.InsideFace(Along + along, floor + up));
        return new Vector3(-(side - deep * 0.5f - OffTheSide), floor, Along);
    }
}
