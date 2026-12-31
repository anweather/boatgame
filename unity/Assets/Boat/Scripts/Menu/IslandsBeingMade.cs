using UnityEngine;

// The dark screen while a new game's islands are made (StartHold): its line of words near the foot, and a thin bar of how far it is.
public sealed class IslandsBeingMade
{
    GUIStyle low;

    public void Draw(StartHold hold)
    {
        ScreenMarks.Fill(ScreenMarks.Whole, Color.black);
        Foot(hold, true);
    }

    public void Foot(StartHold hold, bool words)
    {
        if (hold.Line != null)
        {
            low ??= new GUIStyle(GUI.skin.label) { alignment = TextAnchor.LowerCenter, wordWrap = true };
            low.fontSize = Mathf.Max(12, Mathf.RoundToInt(Screen.height * 0.02f));
            float wide = Screen.width * 0.6f, foot = Screen.height * 0.93f, bar = Screen.height * 0.16f, thick = Mathf.Max(2f, Mathf.Round(Screen.height * 0.003f));
            GUI.color = ScreenMarks.Warm(0.75f);
            if (words) GUI.Label(new Rect((Screen.width - wide) * 0.5f, foot - Screen.height * 0.12f, wide, Screen.height * 0.12f), hold.Line, low);
            var line = new Rect((Screen.width - bar) * 0.5f, foot + thick * 3f, bar, thick);
            ScreenMarks.Fill(line, ScreenMarks.Warm(0.18f));
            ScreenMarks.Fill(new Rect(line.x, line.y, line.width * hold.Share, line.height), ScreenMarks.Warm(0.75f));
        }
        GUI.color = Color.white;
    }
}
