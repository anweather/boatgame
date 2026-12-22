using UnityEngine;

// The boat workbench's eye (C179, BoatWorkbenchPlan.EyeAt): the game camera of Scenes/Modules/BoatWorkbench.unity, set on one vessel by its name and stood round it on a turntable (a turn in TurnSeconds), in a close orbit, aboard, alongside as she sails or rows (from her bow quarter round to her stern quarter in TurnSeconds) or above looking down into her, following the vessel as the sea moves it; the Editor's workbench window and tools/measure/boats/workbench.mjs set it (Show).
public class WorkbenchEye : MonoBehaviour
{
    public string vessel = "Ship";
    public BoatWorkbenchPlan.Eye eye = BoatWorkbenchPlan.Eye.Turntable;
    public float turnSeconds = 24f;
    public float turnFrom;

    public static WorkbenchEye Here => FindFirstObjectByType<WorkbenchEye>();

    public static string Show(string vesselName, string eyeName)
    {
        var here = Here;
        if (here == null) return "no workbench eye";
        if (!BoatWorkbenchPlan.TryNamed(vesselName, out var v)) return "no vessel named " + vesselName;
        here.vessel = BoatWorkbenchPlan.NameOf(v);
        if (System.Enum.TryParse(eyeName, true, out BoatWorkbenchPlan.Eye e)) here.eye = e;
        here.turnFrom = GameClock.Time;
        return here.vessel + " " + here.eye;
    }

    void LateUpdate()
    {
        using var cost = Cost.Of("WorkbenchEye.LateUpdate");
        if (!BoatWorkbenchPlan.TryNamed(vessel, out var v)) return;
        var shown = GameObject.Find(BoatWorkbenchPlan.NameOf(v));
        var middle = shown != null ? shown.transform.position : BoatWorkbenchPlan.Berth(v);
        var turned = shown != null ? Quaternion.Euler(0f, shown.transform.eulerAngles.y, 0f) : Quaternion.identity;
        float length = BoatWorkbenchPlan.LengthOf(v);
        float turn = eye is BoatWorkbenchPlan.Eye.Aboard or BoatWorkbenchPlan.Eye.Above or BoatWorkbenchPlan.Eye.Quarter ? 0f : (GameClock.Time - turnFrom) / Mathf.Max(1f, turnSeconds);
        var at = BoatWorkbenchPlan.EyeAt(eye, Vector3.zero, length, turn);
        var look = BoatWorkbenchPlan.LookAt(eye, Vector3.zero, length);
        if (BoatWorkbenchPlan.TurnsWithTheBoat(eye)) { at = turned * at; look = turned * look; }
        transform.position = middle + at;
        transform.rotation = Quaternion.LookRotation(middle + look - transform.position, eye == BoatWorkbenchPlan.Eye.Above ? turned * Vector3.forward : Vector3.up);
    }
}
