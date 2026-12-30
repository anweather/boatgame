using UnityEngine;

// The gangway from the ship's pier to her main deck (B306): a plank from its foot on the pier to the gangway's port in her rail, laid again each frame from where she lies, so it gives as she rides the swell; there only while she is held alongside the pier (Boat.Alongside), gone when she has sailed. Walked on as any ground; its head boards her (TakesAboard) and her port lets one off onto it (OffAt).
public class Gangway : MonoBehaviour
{
    public const float Wide = 0.75f, Thick = 0.08f, Nominal = 3f, BoardsWithin = 0.9f, OffOnto = 1.1f, InboardOfPort = 0.9f, OffFrom = 0.5f, OnPortBy = 0.15f;

    public static Gangway Instance { get; private set; }

    public Boat Ship { get; private set; }
    public Vector3 Foot { get; private set; }
    public float Side => Mathf.Sign(Ship.transform.InverseTransformPoint(Foot).x);

    Transform plank;
    BoxCollider walk;

    public Collider Walk => walk;

    public void Set(Boat ship, Vector3 foot, Bollard post)
    {
        Instance = this;
        Ship = ship;
        Foot = foot;
        plank = BuildingKit.Plank(transform, Vector3.zero, Quaternion.identity, Nominal, Wide, Thick, 41);
        plank.SetParent(transform, false);
        var rungs = new GameObject("Cleats").transform;
        rungs.SetParent(plank, false);
        for (int k = 0; k < 7; k++)
        {
            float x = -Nominal * 0.5f + (k + 0.5f) * Nominal / 7f;
            BuildingKit.Beam(rungs, plank.TransformPoint(new Vector3(x, Thick + 0.02f, -Wide * 0.45f)), plank.TransformPoint(new Vector3(x, Thick + 0.02f, Wide * 0.45f)), 0.04f, look: KitLook.WornPlank, name: "Cleat");
        }
        walk = plank.gameObject.AddComponent<BoxCollider>();
        walk.center = new Vector3(0f, Thick * 0.5f, 0f);
        walk.size = new Vector3(Nominal, Thick, Wide);
        ClearOfHer();
        Lay();
    }

    public bool Down => Ship != null && Ship.Afloat.Alongside && !Ship.Stowed;

    public static bool LaidTo(Boat ship, out OwnRaftPlan.Pier pier, out Vector3 foot, out Vector3 head)
    {
        (pier, foot, head) = (default, default, default);
        if (ship == null || Instance == null || Instance.Ship != ship || !Instance.Down || OwnRafts.Instance == null) return false;
        (pier, foot, head) = (OwnRafts.Instance.Pier, Instance.Foot, Instance.Head);
        return true;
    }

    public Vector3 PortLocal => new Vector3(Side * (ShipParts.Half(ShipPlan.GangwayPort) - OnPortBy), ShipParts.SideTop(ShipPlan.GangwayPort) + ShipParts.CapThick, ShipPlan.GangwayPort);

    public Vector3 Head => Ship.transform.TransformPoint(PortLocal);

    public Vector3 InboardLocal => new Vector3(Side * (ShipParts.Half(ShipPlan.GangwayPort) - InboardOfPort), ShipPlan.MainDeck, ShipPlan.GangwayPort);

    void FixedUpdate()
    {
        using var cost = Cost.Of("Gangway.FixedUpdate");
        Lay();
    }

    void LateUpdate()
    {
        using var cost = Cost.Of("Gangway.LateUpdate");
        Lay();
    }

    void Lay()
    {
        if (plank == null) return;
        bool down = Down;
        if (plank.gameObject.activeSelf != down)
        {
            plank.gameObject.SetActive(down);
            if (down) ClearOfHer();
        }
        if (!down) return;
        var head = Head;
        var span = head - Foot;
        var flat = new Vector3(span.x, 0f, span.z);
        var turn = Quaternion.LookRotation(flat.sqrMagnitude > 1e-4f ? flat.normalized : Vector3.forward, Vector3.up) * Quaternion.Euler(0f, -90f, 0f);
        float tilt = Mathf.Atan2(span.y, flat.magnitude) * Mathf.Rad2Deg;
        plank.SetPositionAndRotation((Foot + head) * 0.5f - Vector3.up * Thick, turn * Quaternion.Euler(0f, 0f, tilt));
        plank.localScale = new Vector3(span.magnitude / Nominal, 1f, 1f);
    }

    void ClearOfHer()
    {
        foreach (var hers in Ship.GetComponentsInChildren<Collider>(true))
            foreach (var mine in plank.GetComponentsInChildren<Collider>(true))
                Physics.IgnoreCollision(hers, mine);
    }

    public bool TakesAboard(Vector3 feet, Vector3 step, Collider underfoot)
    {
        if (!Down || underfoot != walk) return false;
        var head = Head;
        var toward = new Vector2(head.x - Foot.x, head.z - Foot.z);
        if (Vector2.Dot(new Vector2(step.x, step.z), toward) <= 0f) return false;
        return new Vector2(feet.x - head.x, feet.z - head.z).magnitude < BoardsWithin;
    }

    public bool OffAt(Boat on, Vector3 feetLocal, Vector3 walkedLocal)
    {
        if (!Down || on != Ship) return false;
        if (Mathf.Abs(feetLocal.z - ShipPlan.GangwayPort) > ShipPlan.GangwayPortHalf - 0.1f) return false;
        if (Side * feetLocal.x < ShipParts.Half(ShipPlan.GangwayPort) - OffFrom) return false;
        return Side * walkedLocal.x > 0f;
    }
}
