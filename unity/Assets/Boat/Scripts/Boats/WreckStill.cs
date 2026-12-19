using UnityEngine;

// The wreck laid still for the boat workbench (C179): the castaway's wreck as its parts are drawn on the starting beach (WreckParts, through the building kit's looks), three hewn logs side by side with their cross lashings, two broken planks across them and the spar with its rolled sail, sitting low in the water at its berth; nothing in it moves or can be taken.
public class WreckStill : MonoBehaviour
{
    public const float LogThick = 0.34f, LogLong = 4.2f, LogsApart = 0.38f;

    void Start()
    {
        for (int i = 0; i < 3; i++)
        {
            float x = (i - 1) * LogsApart;
            var log = PartsDrawn.Draw(transform, "Hewn log " + (i + 1), ShipMesh.Build(WreckParts.Log(LogThick, LogLong - 0.4f * i)), BuildingKit.Of(KitLook.Log));
            if (log != null) log.localPosition = new Vector3(x, 0f, 0.15f * i);
            PartsDrawn.Draw(transform, "Lashing " + (i + 1), ShipMesh.Build(WreckParts.CrossLashing(new Vector3(x, LogThick * 0.55f, 1.1f), 0.13f, new Vector3(x, 0f, 1.1f), LogThick)), BuildingKit.Of(KitLook.Rope));
        }
        for (int i = 0; i < 2; i++)
        {
            var plank = PartsDrawn.Draw(transform, "Broken plank " + (i + 1), ShipMesh.Build(WreckParts.BrokenPlank(1.6f + 0.5f * i, 0.28f, 0.05f, i)), BuildingKit.Of(KitLook.WornPlank));
            if (plank != null) plank.SetLocalPositionAndRotation(new Vector3(0f, LogThick * 0.5f + 0.03f, -0.8f + 1.3f * i), Quaternion.Euler(0f, 90f + 14f * (i * 2 - 1), 0f));
        }
        var spar = PartsDrawn.Draw(transform, "Spar and rolled sail", ShipMesh.Build(WreckParts.RolledSail(0.11f, 0.26f, 2.2f, 0.5f)), BuildingKit.Of(KitLook.Log));
        if (spar != null) spar.SetLocalPositionAndRotation(new Vector3(0.55f, LogThick * 0.5f + 0.12f, 0f), Quaternion.Euler(0f, 8f, 0f));
    }
}
