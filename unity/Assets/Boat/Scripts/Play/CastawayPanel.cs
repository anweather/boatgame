// The start's part of the screen and the debug panel (R03, PanelRows): wrecked and the island not yet under one's feet, the screen dark until it is; washing up's own drawing; the raft's empty places, a ring on each place a log is still to be laid, faded in while the start shows them; the panel's skip points past the beginning, for playing it again (the raft built, the village, a storm, the open sea, the flax, the glass sea, the forest island, the crossing); and the start's part of a playtest note.
using UnityEngine;

public static class CastawayPanel
{
    static float placesShown;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Register()
    {
        PanelRows.Covers(100, _ => Castaway.Instance != null && Castaway.Instance.Waiting);
        PanelRows.Overlay(100, _ => { if (WashUp.Instance != null) WashUp.Instance.Draw(); });
        PanelRows.Mark(100, EmptyPlaces);
        PanelRows.Under(100, new PanelRows.Block(_ => Castaway.Instance != null && Castaway.Instance.CanSkip, _ => 49f, SkipPoints));
        PanelRows.NotePart(300, () =>
        {
            var cast = Castaway.Instance;
            return cast == null || !cast.Begun ? "begun aboard" : cast.Storming ? "the storm" : cast.Done ? "raft built, " + cast.Jumps + " jumps" : "building the raft: " + cast.LogsPlaced + " logs laid";
        });
    }

    static void SkipPoints(Helm helm, Rect r)
    {
        var cast = Castaway.Instance;
        var style = PanelRows.Style;
        GUI.color = new Color(0f, 0f, 0f, 0.45f);
        GUI.DrawTexture(r, Texture2D.whiteTexture);
        GUI.color = Color.white;
        GUI.Label(new Rect(r.x + 6, r.y + 3, 76, 20), "<b>Jump to:</b>", style);
        if (!cast.Done && GUI.Button(new Rect(r.x + 80, r.y + 3, 92, 20), "raft built F6")) cast.SkipToRaft();
        if (GUI.Button(new Rect(r.x + 175, r.y + 3, 84, 20), "village F7")) cast.SkipToVillage();
        if (GUI.Button(new Rect(r.x + 262, r.y + 3, 84, 20), "storm F8")) cast.SkipToStorm();
        if (GUI.Button(new Rect(r.x + 349, r.y + 3, 60, 20), "sea F9")) cast.SkipToOpenSea();
        if (GUI.Button(new Rect(r.x + 412, r.y + 3, 52, 20), "flax F11")) cast.SkipToFlax();
        if (GUI.Button(new Rect(r.x + 80, r.y + 26, 200, 20), "glass sea, " + Castaway.GlassNames[cast.GlassNext] + " (Shift F9)")) cast.SkipToGlass();
        if (GUI.Button(new Rect(r.x + 283, r.y + 26, 140, 20), "forest island (Shift F7)")) cast.SkipToForest();
        if (GUI.Button(new Rect(r.x + 426, r.y + 26, 120, 20), "crossing (Shift F8)")) cast.SkipToCrossing();
    }

    static void EmptyPlaces(Sailor s, Camera cam, float dt)
    {
        var cast = Castaway.Instance;
        bool show = cast != null && cam != null && cast.ShowsEmptyPlaces(s);
        placesShown = Mathf.MoveTowards(placesShown, show ? 1f : 0f, dt * (show ? 4f : 6f));
        if (placesShown <= 0.01f || cast == null || cam == null || cast.LogsPlaced >= Castaway.Logs) return;
        float size = Mathf.Round(Screen.height * 0.036f) * 0.7f;
        var carried = LooseThings.Instance != null ? LooseThings.Instance.HeldPart : null;
        for (int i = cast.LogsPlaced; i < Castaway.Logs; i++)
            for (int k = -2; k <= 2; k++)
            {
                var place = cast.LogPlace(i, k * 0.18f);
                if (s.LooseAt.HasValue && (s.LooseAt.Value - place).sqrMagnitude < 0.01f) continue;
                var seen = ThirdPersonView.Seen(cam, place);
                if (seen.z <= 0f || BehindCarried(cam.transform.position, place, carried)) continue;
                PanelRows.Ring(new Vector2(seen.x, Screen.height - seen.y), size, 0.65f * placesShown);
            }
        GUI.color = Color.white;
    }

    static bool BehindCarried(Vector3 eye, Vector3 place, Loose carried) =>
        carried != null && carried.Solid != null && carried.Solid.enabled && carried.Solid.Raycast(new Ray(eye, place - eye), out _, (place - eye).magnitude);
}
