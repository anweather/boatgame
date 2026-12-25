using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// The menu's Debug and Advanced pages, drawn from the rows the modules give (DebugMenu, PauseMenu).
public partial class PauseMenu
{
    List<DebugMenu.Row> debugRows;
    public string PageName => page.ToString();
    public string ChosenLabel => chosen < items.Count ? items[chosen].label : "";
    public const int DebugRowsSeen = 11;

    public IReadOnlyList<string> DebugLabels => debugRows != null ? debugRows.ConvertAll(r => r.label) : new List<string>();

    void DebugTake(DebugMenu.Row row)
    {
        if (row.shuts) Show(false);
        if (row.take != null) row.take();
        else row.side?.Invoke(1);
    }

    void DrawDebug()
    {
        debugRows = page == Page.Advanced ? DebugMenu.AdvancedRows() : DebugMenu.Rows(() => { page = Page.Advanced; chosen = 0; });
        int total = debugRows.Count + 1;
        if (chosen >= total) chosen = total - 1;
        int first = Mathf.Clamp(chosen - DebugRowsSeen / 2, 0, Mathf.Max(0, total - DebugRowsSeen));
        for (int i = 0; i < total; i++)
        {
            bool back = i == debugRows.Count;
            var row = back ? null : debugRows[i];
            System.Action act = back ? () => { page = page == Page.Advanced ? Page.Debug : Page.Main; chosen = 0; } : () => DebugTake(row);
            items.Add((back ? "Back" : row.label, act));
            if (i < first || i >= first + DebugRowsSeen) continue;
            GUILayout.BeginHorizontal();
            string shown = back ? "Back" : row.side != null ? "<   " + row.label + "   >" : row.label;
            if (GUILayout.Button(shown, i == chosen ? itemOn : item)) { chosen = i; act(); }
            if (i == chosen) chosenAt = GUILayoutUtility.GetLastRect();
            if (!back && row.side != null)
            {
                if (GUILayout.Button("-", item, GUILayout.Width(40f))) { chosen = i; row.side(-1); }
                if (GUILayout.Button("+", item, GUILayout.Width(40f))) { chosen = i; row.side(1); }
            }
            GUILayout.EndHorizontal();
        }
        GUILayout.Space(8f);
        GUILayout.Label($"{chosen + 1} of {total}", note);
        Ring();
    }
}
