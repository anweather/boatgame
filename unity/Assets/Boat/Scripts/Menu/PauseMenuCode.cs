using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;

// The menu's join code: a friend's code put in on a wheel of its letters by the stick, the mouse or the keys (PauseMenu).
public partial class PauseMenu
{
    public string Code => joinCode;

    void AskCode()
    {
        page = Page.Code;
        aimed = -1;
        if (joinCode.Length >= CodeLength) joinCode = "";
    }

    public void CodeAim(int index) => aimed = index < 0 ? -1 : index % CodeLetters.Length;

    public void CodeTake()
    {
        if (aimed >= 0 && joinCode.Length < CodeLength) joinCode += CodeLetters[aimed];
        else if (aimed < 0 && joinCode.Length == CodeLength) CodeJoin();
    }

    public void CodeUndo()
    {
        if (joinCode.Length > 0) joinCode = joinCode.Substring(0, joinCode.Length - 1);
    }

    void CodeJoin()
    {
        var net = Peers.Session;
        if (net == null || joinCode.Length != CodeLength) return;
        SaveBeforeGoing();
        net.JoinOnline(joinCode);
        page = Page.Together;
        chosen = 0;
    }

    void CodeInput(Keyboard kb, Gamepad pad)
    {
        if (pad != null)
        {
            var stick = pad.leftStick.ReadValue();
            if (stick.magnitude > 0.55f)
                aimed = Mathf.RoundToInt(Mathf.Repeat(Mathf.Atan2(stick.x, stick.y) * Mathf.Rad2Deg, 360f) / (360f / CodeLetters.Length)) % CodeLetters.Length;
            else if (padAimed) aimed = -1;
            padAimed = stick.magnitude > 0.55f;
            if (pad.dpad.right.wasPressedThisFrame) aimed = (Mathf.Max(aimed, 0) + 1) % CodeLetters.Length;
            if (pad.dpad.left.wasPressedThisFrame) aimed = (Mathf.Max(aimed, 0) + CodeLetters.Length - 1) % CodeLetters.Length;
            if (pad.buttonSouth.wasPressedThisFrame) CodeTake();
            if (pad.buttonWest.wasPressedThisFrame) CodeUndo();
        }
        if (kb != null)
        {
            if (kb.backspaceKey.wasPressedThisFrame) CodeUndo();
            if ((kb.enterKey.wasPressedThisFrame || kb.numpadEnterKey.wasPressedThisFrame) && joinCode.Length == CodeLength) CodeJoin();
        }
    }
    bool padAimed;

    void DrawCode()
    {
        if (letter == null)
        {
            letter = new GUIStyle(GUI.skin.label) { fontSize = 22, alignment = TextAnchor.MiddleCenter };
            letterOn = new GUIStyle(letter) { fontSize = 34, fontStyle = FontStyle.Bold };
            letterOn.normal.textColor = new Color(1f, 0.92f, 0.7f);
            slots = new GUIStyle(GUI.skin.label) { fontSize = 40, alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold };
        }
        var e = Event.current;
        var middle = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f + 40f);
        float ring = Mathf.Min(Screen.height * 0.27f, 230f);
        if (e.type == EventType.KeyDown && e.character != 0)
        {
            char c = char.ToUpperInvariant(e.character);
            if (char.IsLetterOrDigit(c) && joinCode.Length < CodeLength) joinCode += c;
            e.Use();
        }
        if (e.type == EventType.MouseMove || e.type == EventType.MouseDown || e.type == EventType.Repaint && !padAimed && Mouse.current != null && Mouse.current.delta.ReadValue() != Vector2.zero)
        {
            var from = e.mousePosition - middle;
            aimed = from.magnitude > ring * 0.55f && from.magnitude < ring * 1.35f
                ? Mathf.RoundToInt(Mathf.Repeat(Mathf.Atan2(from.x, -from.y) * Mathf.Rad2Deg, 360f) / (360f / CodeLetters.Length)) % CodeLetters.Length : -1;
        }
        if (e.type == EventType.MouseDown && e.button == 0) { CodeTake(); e.Use(); }
        if (e.type == EventType.MouseDown && e.button == 1) { CodeUndo(); e.Use(); }

        string shown = "";
        for (int i = 0; i < CodeLength; i++) shown += (i < joinCode.Length ? joinCode[i] : '_') + (i < CodeLength - 1 ? " " : "");
        GUI.Label(new Rect(0, middle.y - ring - 176f, Screen.width, 44f), MenuWords.CodeTitle, title);
        GUI.Label(new Rect(0, middle.y - ring - 120f, Screen.width, 56f), shown, slots);
        for (int i = 0; i < CodeLetters.Length; i++)
        {
            float a = i * (360f / CodeLetters.Length) * Mathf.Deg2Rad;
            var at = middle + new Vector2(Mathf.Sin(a), -Mathf.Cos(a)) * ring;
            GUI.Label(new Rect(at.x - 30f, at.y - 30f, 60f, 60f), CodeLetters[i].ToString(), i == aimed ? letterOn : letter);
        }
        bool whole = joinCode.Length == CodeLength;
        string will = MenuWords.CodeMiddle(joinCode, CodeLength, aimed >= 0 ? CodeLetters[aimed] : (char?)null);
        GUI.Label(new Rect(middle.x - 120f, middle.y - 40f, 240f, 80f), will, aimed < 0 && whole ? letterOn : whole || aimed >= 0 ? slots : note);
        GUI.Label(new Rect(Screen.width * 0.5f - 320f, middle.y + ring + 40f, 640f, 48f), MenuWords.CodeHint(byPad), note);
        GUI.Label(new Rect(Screen.width * 0.5f - 320f, middle.y + ring + 72f, 640f, 48f), MenuWords.BeforeTheMicrophone(Peers.Session is { Muted: true }), note);
    }
}
