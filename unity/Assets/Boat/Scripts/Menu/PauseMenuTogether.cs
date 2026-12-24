using UnityEngine;

// The menu's Play together page: the session's words, whether players can hurt players, host, join by a code or an address typed, start again as a friend's game was started, and leave (PauseMenu).
public partial class PauseMenu
{
    void AddTogether(IPlayTogether net, bool together, bool crew)
    {
        if (net != null) GUILayout.Label(net.Status, note);
        if (net != null && net.Voice != null && together) GUILayout.Label(net.Voice, note);
        if (net != null && !together) GUILayout.Label(MenuWords.BeforeTheMicrophone(net.Muted), note);
        if (net != null && net.Mic != MicIs.Off) GUILayout.Label(MenuWords.TheShell, note);
        GUILayout.Space(8f);
        AddHurting(crew);
        if (net != null && (!together || net.Mic != MicIs.Off)) items.Add((MenuWords.MicrophoneRow(net.Muted), net.ToggleMute));
        if (net != null && together) items.Add(("Leave", net.Leave));
        else if (net != null) AddJoining(net);
        AddBack();
    }

    void AddHurting(bool crew)
    {
        if (crew) GUILayout.Label(Hurting(HostRules.PlayersHurtPlayers) + " (the host's choice)", note);
        else items.Add((Hurting(Settings.PlayersHurtPlayers), () => { Settings.PlayersHurtPlayers = !Settings.PlayersHurtPlayers; Settings.Save(); }));
    }

    static string Hurting(bool on) => "Players can hurt players: " + (on ? "on" : "off");

    void AddJoining(IPlayTogether net)
    {
        if (net.StartsLike != null) items.Add((SameWorld.StartAgain, () => StartLike(net.StartsLike, net.JoiningTo)));
        items.Add(("Host", net.HostOnline));
        items.Add(("Host on this network", net.Host));
        items.Add((MenuWords.JoinWithCode, () => { page = Page.Code; aimed = -1; }));
        if (joinCode.Trim().Length > 0) items.Add((MenuWords.JoinTyped(joinCode), () => JoinTyped(net)));
    }

    void JoinTyped(IPlayTogether net)
    {
        string to = joinCode.Trim();
        SaveBeforeGoing();
        if (MenuWords.IsAddress(to))
        {
            net.Join(to);
            return;
        }
        joinCode = to.ToUpperInvariant();
        net.JoinOnline(joinCode);
    }

    void DrawCodeTyped()
    {
        GUILayout.Space(12f);
        GUILayout.Label(MenuWords.TypedBox, note);
        GUI.SetNextControlName("code");
        joinCode = GUILayout.TextField(joinCode, 40, field);
    }
}
