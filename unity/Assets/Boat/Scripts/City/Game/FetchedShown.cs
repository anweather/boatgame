using System.Collections.Generic;
using UnityEngine;

// What home's weaver brings, drawn (-somebody-comes; FetchedThings): beside them on the raft or the ship while they sail home with it, and under the loom's sails from the day after. Made when it is first told and put away when it is gone; nothing of it is looked for each frame.
public sealed class FetchedShown
{
    readonly List<GameObject> lie = new();
    Transform root;
    GameObject aboard;
    string has = "", laid = "";
    Boat on;

    static GameObject Made(Transform under, string want, Vector3 at, Quaternion turn)
    {
        var mesh = KitMesh.Made();
        mesh.Add(FetchedThings.Of(want), Vector3.zero, Quaternion.identity);
        var thing = KitDrawn.Draw(under, "Brought home: " + want, mesh, false);
        thing.SetLocalPositionAndRotation(at, turn);
        return thing.gameObject;
    }

    public void Shows(PassengerTold told, Boat boat, HomeVillageAlive home, int day, Transform under)
    {
        root = under;
        bool sails = told.brings && told.Along >= 0 && told.all[told.Along].at == PassengerIs.Aboard && boat != null;
        string now = sails ? told.want : "";
        if (now != has || on != boat)
        {
            if (aboard != null) Object.Destroy(aboard);
            (has, on) = (now, boat);
            aboard = sails && FetchedThings.Has(now) ? Made(boat.transform, now, PassengerAlive.BesideTheSeat(told), Quaternion.Euler(0f, 12f, 0f)) : null;
        }
        string asked = home == null ? "" : day + told.Brought;
        if (asked == laid) return;
        laid = asked;
        Clear();
        if (home == null) return;
        foreach (var (want, at, turn) in FetchedThings.InTheVillage(home.plan, told.brought, day, PassengersKept.Now.wall)) lie.Add(Made(root, want, at, Quaternion.Euler(0f, turn, 0f)));
    }

    void Clear()
    {
        foreach (var x in lie)
            if (x != null) Object.Destroy(x);
        lie.Clear();
    }

    public void Gone()
    {
        Clear();
        if (aboard != null) Object.Destroy(aboard);
        (has, laid) = ("", "");
    }
}
