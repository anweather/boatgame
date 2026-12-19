using UnityEngine;

// The boat workbench's dock (C179, BoatWorkbenchPlan.Dock): a plank walk on piles across the bows of the small boats' berths (the two rafts, the village canoe, the motor canoe), from the building kit as the village's dock is (BuildingKit.Decking, Post, Beam, Lashing): its planks, two bearers under them, a pile each side every few metres sunk into the sea and lashed under the boards; the boats lie off it on their moorings.
public class WorkbenchDock : MonoBehaviour
{
    public const float PileThick = 0.22f, BearerThick = 0.16f, PileFoot = -6f;

    void Start()
    {
        var (from, to) = BoatWorkbenchPlan.Dock;
        float length = (to - from).magnitude;
        transform.SetPositionAndRotation(from, Quaternion.LookRotation(to - from, Vector3.up));
        BuildingKit.Decking(transform, BoatWorkbenchPlan.DockWide, length, BoatWorkbenchPlan.DockWide, 0.01f, 31);
        float under = -DockDeck.Thick - 0.08f;
        int piles = BoatWorkbenchPlan.Piles(length);
        for (int side = -1; side <= 1; side += 2)
        {
            float x = side * (BoatWorkbenchPlan.DockWide * 0.5f - 0.1f);
            BuildingKit.Beam(transform, transform.TransformPoint(new Vector3(x, under, 0f)), transform.TransformPoint(new Vector3(x, under, length)), BearerThick, name: "Bearer");
            for (int i = 0; i < piles; i++)
            {
                var top = transform.TransformPoint(new Vector3(x + side * 0.12f, under + 0.1f, length * i / (piles - 1f)));
                BuildingKit.Post(transform, new Vector3(top.x, PileFoot, top.z), top, PileThick);
                BuildingKit.Lashing(transform, top + Vector3.down * 0.18f, Vector3.up, PileThick);
            }
        }
    }
}
