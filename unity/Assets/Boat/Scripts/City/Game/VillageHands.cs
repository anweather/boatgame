using System.Collections.Generic;
using UnityEngine;

// What a village's people have in their hands for the crew (#1567), between the talk, which poses them, and the trade, which knows what they ask and draws it, one of these a village (Of, by LiveVillage.Number), so that nobody of one is taken for somebody of the other: who asks what (Asked, filled by the trade), the palms held out this frame on this machine with where they are and which way is up (Out), where somebody stands who could be handed a thing or a coin (Stands), what came of a hand's deed, for the talk to say (Told), what whoever stands nearest a player says of the board's ask to go and see an island (OfTheBoard, by its place), what has just come to somebody or gone from them, for the talk to keep and them to speak of (Came: a parcel, CrewWatched), and who is to speak up to a player unasked, as if that player had raised a hand to them (SpeaksUp). Folk is the village's people of the day once they are made. The second village's people ask nothing from their hands yet.
public sealed class VillageHands : IRemembersTime
{
    public readonly struct Palm
    {
        public readonly Vector3 at, up, ahead;
        public readonly bool pays;

        public Palm(Vector3 at, Vector3 up, Vector3 ahead, bool pays)
        {
            this.at = at;
            this.up = up;
            this.ahead = ahead;
            this.pays = pays;
        }
    }

    public const float CallsFor = 0.7f;

    public static readonly VillageHands Home = new(), Near = new();

    public static VillageHands Of(int village) => village == LiveVillage.NearNumber ? Near : Home;

    public System.Func<int, Ask> Asked;
    public System.Func<int, Vector3?> Stands;
    public Folk Folk;
    public readonly Dictionary<int, Palm> Out = new();
    public readonly Queue<(int person, int to, TalkKind kind)> Told = new();
    public readonly Queue<(int person, string deed)> Came = new();
    readonly Dictionary<int, (int person, double until)> calls = new();

    public VillageHands() => WentBack.Tells(this);

    public void ClockWentBack(double was, double now)
    {
        calls.Clear();
        Told.Clear();
        Came.Clear();
    }

    public void Tell(int person, int to, TalkKind kind)
    {
        if (Told.Count < 64) Told.Enqueue((person, to, kind));
    }

    public readonly Queue<(int to, TalkKind kind, int place)> OfTheBoard = new();

    public void SaysOfTheBoard(int to, TalkKind kind, int place)
    {
        if (OfTheBoard.Count < 8) OfTheBoard.Enqueue((to, kind, place));
    }

    public void TellTheShore(int to) => Tell(-1, to, TalkKind.Shore);

    public void SetsOut(int to) => Tell(-1, to, TalkKind.First);

    public void ComesTo(int person, string deed)
    {
        if (Came.Count < 64) Came.Enqueue((person, deed));
    }

    public void SpeaksUp(int person, int to, float seconds = CallsFor) => calls[to] = (person, GameClock.World + seconds);

    public int CalledBy(int player) => calls.TryGetValue(player, out var call) && GameClock.World < call.until ? call.person : -1;

    public void Forgotten(Folk whose)
    {
        if (Folk != whose) return;
        Folk = null;
        Stands = null;
        Out.Clear();
        Told.Clear();
        OfTheBoard.Clear();
        calls.Clear();
    }
}
