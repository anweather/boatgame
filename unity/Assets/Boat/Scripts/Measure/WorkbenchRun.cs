using UnityEngine;

// The boat workbench's runs (C179, BoatWorkbenchPlan.Run): one vessel let off her mooring and laid clear of the row, then sailed on a reach across the wind with her sails set, a hand aboard at her sheets (a CrewStub, so they draw) and the tiller pegged (BoatHelm.Peg trims them), or rowed with her sails down; the motor canoe, with no sail, runs on her motor. Moor puts her back on her berth as she was. For tools/measure/boats/workbench.mjs (sail, row) and the Editor's workbench window.
public static class WorkbenchRun
{
    public static string Start(string vesselName, string runName)
    {
        if (!BoatWorkbenchPlan.TryNamed(vesselName, out var v)) return "no vessel named " + vesselName;
        if (!System.Enum.TryParse(runName, true, out BoatWorkbenchPlan.Run run)) return "no run named " + runName;
        var boat = BoatOf(v);
        if (boat == null) return "no boat " + BoatWorkbenchPlan.NameOf(v);
        if (run == BoatWorkbenchPlan.Run.Moored) return Moor(boat, v);
        var w = SeaInScene.Handed.Weather.Wind;
        float heading = run == BoatWorkbenchPlan.Run.Sailing ? BoatWorkbenchPlan.ReachHeading(new Vector2(w.x, w.z)) : BoatWorkbenchPlan.RowHeading;
        Lay(boat, BoatWorkbenchPlan.RunFrom(v), heading);
        boat.GetComponent<Mooring>().holding = false;
        bool sails = run == BoatWorkbenchPlan.Run.Sailing && boat.Sail != null && boat.design.motorPush <= 0f;
        boat.SetSails(sails ? 1f : 0f);
        boat.row = run == BoatWorkbenchPlan.Run.Rowing ? 1f : 0f;
        boat.throttle = run == BoatWorkbenchPlan.Run.Sailing && boat.design.motorPush > 0f ? 1f : 0f;
        boat.Crew.RemoveAll(c => c is CrewStub);
        if (sails) boat.Crew.Add(new CrewStub { Place = new Vector3(0f, Sailor.Floor(boat.design), 0f) });
        if (sails) boat.Helm.Peg(true);
        return $"{BoatWorkbenchPlan.NameOf(v)} {run} heading {heading:0}";
    }

    static string Moor(Boat boat, BoatWorkbenchPlan.Vessel v)
    {
        boat.Helm.Peg(false);
        boat.Crew.RemoveAll(c => c is CrewStub);
        boat.row = 0f;
        boat.throttle = 0f;
        boat.SetSails(1f);
        var mooring = boat.GetComponent<Mooring>();
        Lay(boat, mooring.place, mooring.heading);
        mooring.holding = true;
        return BoatWorkbenchPlan.NameOf(v) + " moored";
    }

    static Boat BoatOf(BoatWorkbenchPlan.Vessel v)
    {
        var go = GameObject.Find(BoatWorkbenchPlan.NameOf(v));
        return go != null ? go.GetComponent<Boat>() : null;
    }

    static void Lay(Boat boat, Vector3 at, float heading)
    {
        var body = boat.Body;
        body.position = new Vector3(at.x, body.position.y, at.z);
        body.rotation = Quaternion.Euler(0f, heading, 0f);
        body.linearVelocity = Vector3.zero;
        body.angularVelocity = Vector3.zero;
        boat.transform.SetPositionAndRotation(body.position, body.rotation);
    }
}
