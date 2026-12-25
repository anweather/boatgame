using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

// This machine's own player when everybody may sit down to let time pass (#1667, -sit-together, off: nothing of it is made): hands its own sitting to SittingAsks and what the others' machines say of theirs to SitAsked, gives the network the code that carries both, takes the rest key while a friend's asking is on the screen as the answer to it, and draws the one line at the foot of the picture in the colour of the friend's cloth. The pace is the host's (Hurrying, CrewSeated).
public sealed class SittingTogether : MonoBehaviour
{
    public static readonly bool On = CommandLine.Has(SitWords.Flag);

    const float High = 0.026f, FromBelow = 0.012f, HailNear = 40f, LooksEvery = 0.5f;

    static SittingTogether instance;

    readonly SittingAsks own = new();
    readonly SitAsked asked = new();
    readonly List<SitAsked.Mate> mates = new();
    readonly List<(string words, Color colour)> parts = new();
    GUIStyle style;
    float nextLook;

    VoyageWatch watch;

    public static Voyage Voyage => instance != null && instance.watch != null ? instance.watch.Now : Voyage.None;

    public static Boat Watched => instance != null && instance.watch != null ? instance.watch.Boat : null;

    public static bool Asks => instance != null && instance.own.Asks;

    public static SitAsked.Line Shows => instance != null ? instance.asked.Now : SitAsked.Line.None;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Make()
    {
        if (!On) return;
        var go = new GameObject("Sitting together");
        DontDestroyOnLoad(go);
        instance = go.AddComponent<SittingTogether>();
    }

    void Awake() => useGUILayout = false;

    public static int Code(int rest) => instance == null ? rest : SitWords.Code(rest, instance.own.Asks, instance.asked.Told, instance.own.Roused);

    public static bool TakesTheKey(bool pressed, bool seated, ref Vector2 move)
    {
        if (instance == null) return pressed;
        if (instance.asked.WalkWaits(move.magnitude > 0.2f, GameClock.FrameTookSeconds)) move = Vector2.zero;
        if (!instance.asked.Answered(pressed)) return pressed;
        instance.own.Answers();
        move = Vector2.zero;
        return !seated;
    }

    void Update()
    {
        using var cost = Cost.Of("SittingTogether.Update");
        var me = Sailor.Mine;
        if (me == null) return;
        float real = GameClock.FrameTookSeconds;
        bool asks = own.Asks;
        string roused = Rouses(me);
        if (roused != null) own.Rouses();
        own.Step(Rest.Seated(me.Pose), me.Lies, me.Yaw, me.Pitch, real);
        if (asks != own.Asks) Debug.Log(own.Asks ? "SITTING asks for time to pass" : $"SITTING no longer asks: {(roused ?? (Rest.Seated(me.Pose) ? "looks about" : "got up"))}");
        mates.Clear();
        foreach (var c in Crews.Shared)
            if (Crews.Alive(c) && c.IsSpawned && !c.IsOwner) mates.Add(new SitAsked.Mate { id = c.Who, asks = SitWords.Asks(c.RestCode), told = SitWords.Told(c.RestCode) });
        WatchesTheBoats(me);
        var sea = SeaInScene.Handed;
        bool holds = System.Array.Exists(me.Holding, h => h != null);
        asked.Step(own.Asks, SitAsked.Busy(me.Swimming || me.Diving || me.Hanging, me.OnALadder, me.InAir, me.Knocked.Down, holds, sea.Here ? sea.Weather.windStrength : 0f), mates, real);
    }

    void WatchesTheBoats(Sailor me)
    {
        bool everybody = own.Asks;
        int ashore = me.boat == null ? 1 : 0;
        foreach (var m in mates) everybody &= m.asks;
        foreach (var c in Crews.Shared)
            if (Crews.Alive(c) && c.IsSpawned && !c.IsOwner && c is IMate mate && mate.OnBoat == null) ashore++;
        watch ??= new VoyageWatch(SkyInScene.Handed);
        watch.Step(everybody, ashore);
    }

    string Rouses(Sailor me)
    {
        if (!own.Asks || !GameClock.Reached(nextLook)) return null;
        nextLook = GameClock.Next(LooksEvery);
        var at = me.transform.position;
        if (Dinosaurs.Instance != null && Dinosaurs.Instance.HuntsMe) return "a hunter";
        foreach (var c in Crews.Shared)
            if (Crews.Alive(c) && !c.IsOwner && c.HandRaised && (c.Feet - at).sqrMagnitude < HailNear * HailNear) return "a friend hails";
        return own.SailComes(me.boat == null ? NearestSail(at) : float.PositiveInfinity) ? "a sail comes near" : null;
    }

    static float NearestSail(Vector3 at)
    {
        float nearest = float.PositiveInfinity;
        foreach (var b in Every<Boat>.All)
            if (b != null && !b.Stowed && b.Crew.Count > 0 && b.Afloat.TiedTo == null && b.Body != null && b.isActiveAndEnabled && HurryBoat.Speed(b) >= HurryWatch.UnderWay)
                nearest = Mathf.Min(nearest, new Vector2(b.transform.position.x - at.x, b.transform.position.z - at.z).magnitude);
        return nearest;
    }

    static string NameOf(int who)
    {
        var kit = PlayerFigures.On ? RobotKit.Instance : null;
        return kit != null && kit.PersonOf(who) is { } row ? row.name : SitWords.Nobody;
    }

    void Lays()
    {
        parts.Clear();
        switch (asked.Now)
        {
            case SitAsked.Line.SitToo:
                Names(asked.About);
                parts.Add((SitWords.SitsDown, Color.white));
                parts.Add(("  " + Key, new Color(0.95f, 0.76f, 0.46f)));
                break;
            case SitAsked.Line.GotUp:
                Names(asked.About);
                parts.Add((RousedNow(asked.About) ? SitWords.LookedUp : SitWords.GotUp, Color.white));
                break;
            case SitAsked.Line.StillUp:
                parts.Add((SitWords.StillUp, Color.white));
                foreach (var m in mates)
                {
                    if (m.asks) continue;
                    Names(m.id);
                    parts.Add(((m.told ? SitWords.WasAsked : "") + "  ", Color.white));
                }
                break;
        }
    }

    void Names(int who) => parts.Add((NameOf(who), Color.Lerp(KitPalette.Dye(who), Color.white, 0.35f)));

    static bool RousedNow(int who)
    {
        foreach (var c in Crews.Shared)
            if (Crews.Alive(c) && c.Who == who) return SitWords.Roused(c.RestCode);
        return false;
    }

    static string Key => Gamepad.current is { } pad && (Keyboard.current == null || pad.lastUpdateTime > Keyboard.current.lastUpdateTime) ? pad.buttonEast.displayName : "C";

    void OnGUI()
    {
        using var cost = Cost.Of("SittingTogether.OnGUI");
        if (asked.Now == SitAsked.Line.None || asked.Much <= 0f || Event.current.type != EventType.Repaint) return;
        style ??= new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleLeft, wordWrap = false, fontStyle = FontStyle.Bold };
        float high = Screen.height * High, wide = 0f;
        style.fontSize = Mathf.RoundToInt(high * 0.8f);
        Lays();
        foreach (var p in parts) wide += style.CalcSize(new GUIContent(p.words)).x;
        float x = (Screen.width - wide) * 0.5f, y = Screen.height * (1f - FromBelow) - high;
        GUI.color = new Color(0.05f, 0.045f, 0.07f, 0.6f * asked.Much);
        GUI.DrawTexture(new Rect(x - high * 0.5f, y, wide + high, high), Texture2D.whiteTexture);
        foreach (var (words, colour) in parts)
        {
            float w = style.CalcSize(new GUIContent(words)).x;
            GUI.color = new Color(colour.r, colour.g, colour.b, asked.Much);
            GUI.Label(new Rect(x, y, w + 2f, high), words, style);
            x += w;
        }
        GUI.color = Color.white;
    }
}
