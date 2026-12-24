using UnityEngine;

// The menu's Settings page drawn: a row a setting (PauseMenuSettings' Row), a box or a slider with its value beside it (PauseMenu).
public partial class PauseMenu
{
    void DrawSettings()
    {
        MakeRows();
        for (int i = 0; i < rows.Count; i++) DrawSetting(i, rows[i]);
        string about = chosen < rows.Count ? rows[chosen].about?.Invoke() : null;
        if (!string.IsNullOrEmpty(about)) GUILayout.Label(about, note);
        GUILayout.Space(10f);
        if (GUILayout.Button("Back", chosen == rows.Count ? itemOn : item)) GoTo(Page.Main);
        if (chosen == rows.Count) chosenAt = GUILayoutUtility.GetLastRect();
        AddBack();
        GUILayout.Space(16f);
        DrawSaid();
        Ring();
    }

    void DrawSetting(int i, Row row)
    {
        GUILayout.BeginHorizontal();
        if (GUILayout.Button(row.name, i == chosen ? itemOn : item, GUILayout.Width(row.toggle ? 300f : 170f))) { chosen = i; if (row.toggle) Nudge(row, 1); }
        if (i == chosen) chosenAt = GUILayoutUtility.GetLastRect();
        GUILayout.Space(12f);
        float was = row.get(), now;
        if (row.toggle) now = GUILayout.Toggle(was > 0.5f, "", GUILayout.Width(40f), GUILayout.Height(40f)) ? 1f : 0f;
        else
        {
            GUILayout.BeginVertical();
            GUILayout.Space(16f);
            now = GUILayout.HorizontalSlider(was, row.min, row.max);
            GUILayout.EndVertical();
            GUILayout.Space(8f);
            GUILayout.Label(row.value != null ? row.value(was) : "", note, GUILayout.Width(90f), GUILayout.Height(40f));
        }
        GUILayout.EndHorizontal();
        if (!Mathf.Approximately(now, was)) { chosen = i; SetRow(row.key, row.step >= 1f ? Mathf.Round(now) : now); }
        items.Add((row.name, () => { if (row.toggle) Nudge(row, 1); }));
    }
}
