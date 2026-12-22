// The boat workbench's window (C179, Boat > Boat Workbench): opens Scenes/Modules/BoatWorkbench.unity, picks a vessel and stands the workbench's eye on it (turntable, close orbit, aboard, alongside, above) in Play mode or frames it in the Scene view out of it, sails her on a reach, rows her or moors her again (WorkbenchRun), sweeps her close for z-fighting and jagged edges and looks for the sea inside her (WorkbenchSeaInside), shows or hides its groups of parts (hull, rigging, gear, inside), and keeps its numbers and faults in view (WorkbenchFaults), counted again each second.
using UnityEditor;
using UnityEngine;

public class BoatWorkbenchWindow : EditorWindow
{
    int picked = BoatWorkbenchPlan.All.Length - 2;
    readonly bool[] groupsShown = { true, true, true, true };
    WorkbenchFaults.Count count;
    double countedAt;
    Vector2 scroll;
    string sweep;

    [MenuItem("Boat/Boat Workbench")]
    public static void Open() => GetWindow<BoatWorkbenchWindow>("Boat workbench");

    void OnInspectorUpdate()
    {
        if (EditorApplication.timeSinceStartup - countedAt < 1.0) return;
        countedAt = EditorApplication.timeSinceStartup;
        count = WorkbenchFaults.Of(WorkbenchFaults.Find(VesselName));
        Repaint();
    }

    string VesselName => BoatWorkbenchPlan.NameOf(BoatWorkbenchPlan.All[picked]);

    void OnGUI()
    {
        if (GUILayout.Button("Open the workbench scene"))
            UnityEditor.SceneManagement.EditorSceneManager.OpenScene(ModuleScenes.Named(ModuleScenes.BoatWorkbenchScene).Path);
        var names = System.Array.ConvertAll(BoatWorkbenchPlan.All, BoatWorkbenchPlan.NameOf);
        picked = EditorGUILayout.Popup("Vessel", picked, names);
        using (new EditorGUILayout.HorizontalScope())
            foreach (BoatWorkbenchPlan.Eye eye in System.Enum.GetValues(typeof(BoatWorkbenchPlan.Eye)))
                if (GUILayout.Button(eye.ToString())) Look(eye);
        using (new EditorGUILayout.HorizontalScope())
            foreach (BoatWorkbenchPlan.Run run in System.Enum.GetValues(typeof(BoatWorkbenchPlan.Run)))
                if (GUILayout.Button(run.ToString()) && Application.isPlaying) Debug.Log(WorkbenchRun.Start(VesselName, run.ToString()));
        using (new EditorGUILayout.HorizontalScope())
        {
            if (GUILayout.Button("Sweep close") && Application.isPlaying) sweep = WorkbenchFaults.SweepReport(VesselName);
            if (GUILayout.Button("Look for the sea inside") && Application.isPlaying) WorkbenchSeaInside.Measure(VesselName);
        }
        if (!string.IsNullOrEmpty(sweep)) EditorGUILayout.HelpBox(sweep, MessageType.None);
        EditorGUILayout.LabelField("Parts shown", EditorStyles.boldLabel);
        using (new EditorGUILayout.HorizontalScope())
            for (int g = 0; g < groupsShown.Length; g++)
            {
                bool now = GUILayout.Toggle(groupsShown[g], ((BoatWorkbenchPlan.PartGroup)g).ToString(), "Button");
                if (now == groupsShown[g]) continue;
                groupsShown[g] = now;
                WorkbenchFaults.Show(WorkbenchFaults.Find(VesselName), (BoatWorkbenchPlan.PartGroup)g, now);
            }
        EditorGUILayout.LabelField("Numbers", EditorStyles.boldLabel);
        EditorGUILayout.LabelField("Parts", count.parts + (count.groups != null ? $"  (hull {count.groups[0]}, rigging {count.groups[1]}, gear {count.groups[2]}, inside {count.groups[3]})" : ""));
        EditorGUILayout.LabelField("Triangles", count.triangles.ToString("N0"));
        EditorGUILayout.LabelField("Draws", count.draws.ToString());
        EditorGUILayout.LabelField("Floating clear", count.clear.ToString());
        EditorGUILayout.LabelField("Bare shapes", count.bare.ToString());
        scroll = EditorGUILayout.BeginScrollView(scroll);
        if (count.clearNames != null) foreach (var n in count.clearNames) EditorGUILayout.LabelField("clear: " + n);
        if (count.bareNames != null) foreach (var n in count.bareNames) EditorGUILayout.LabelField("bare: " + n);
        EditorGUILayout.EndScrollView();
        if (!Application.isPlaying) EditorGUILayout.HelpBox("The boats build their parts in Play mode: press Play to see them and their numbers.", MessageType.Info);
    }

    void Look(BoatWorkbenchPlan.Eye eye)
    {
        if (Application.isPlaying) { WorkbenchEye.Show(VesselName, eye.ToString()); return; }
        var v = BoatWorkbenchPlan.All[picked];
        var view = SceneView.lastActiveSceneView;
        if (view == null) return;
        var at = BoatWorkbenchPlan.Berth(v);
        float length = BoatWorkbenchPlan.LengthOf(v);
        var eyeAt = BoatWorkbenchPlan.EyeAt(eye, at, length, 0.1f);
        view.LookAt(BoatWorkbenchPlan.LookAt(eye, at, length), Quaternion.LookRotation(BoatWorkbenchPlan.LookAt(eye, at, length) - eyeAt), Vector3.Distance(eyeAt, at));
    }
}
