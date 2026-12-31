using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// A save made at a great city: its city made ahead at the start, and the screen kept dark with the city's name until it is laid; a save made ashore on an island this machine has not raised yet: dark with IslandMade until its land stands, and the player held there (HeldAshore) (PauseMenu). The testing jump to a city says over the living picture, undarkened, that the city is being made (CitiesInWorld.SailInWords, #1820).
public partial class PauseMenu
{
    void MakeTheSavedCityAhead()
    {
        var kept = KeptSaves.Read(Store, SaveName, Format, out _);
        if (kept != null && kept.SeedKept && kept.cityLaid && CitiesInWorld.Instance != null) CitiesInWorld.Instance.Prepare(kept.islandsSeed, kept.standing);
    }

    public const float CityWaitedFor = 120f, ArrivingLifts = 1.5f, ArrivingQuiet = 0.3f;
    public const string IslandMade = "Your island is being made";

    public static string Arriving { get; private set; }
    public static float ArrivingDark { get; private set; }
    static GUIStyle arrivingStyle;

    static IEnumerator AtTheCity(SaveGame save)
    {
        var cities = CitiesInWorld.Instance;
        if (!save.SeedKept || cities == null) yield break;
        double began = GameClock.WorkerSeconds;
        if (GroundHere.Now != null && GroundHere.Now.Seed != save.islandsSeed) cities.PutOnSeed(save.islandsSeed);
        if (!save.cityLaid || !cities.enabled) yield break;
        Arriving = CitiesInWorld.CityNear(save.islandsSeed, save.standing, out int cityKey) ?? "";
        ArrivingDark = 1f;
        Quieten();
        var s = Sailor.Mine;
        float waited = 0f, raised = -1f;
        cities.Waited = true;
        while (!cities.LaidHere && waited < CityWaitedFor)
        {
            if (raised < 0f && cities.Laid != null) raised = waited;
            if (s != null) s.Strand(save.standing, save.yaw);
            waited += GameClock.FrameTookSeconds;
            yield return null;
        }
        cities.Waited = false;
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "SAVE at a city: {0} after {1:0.0} s, {2} posts; its island raised after {3:0.0} s, the city laid in {4:0.0} s; the screen dark with the name {5}; its island {6}", cities.LaidHere ? cities.Laid.Plan.name + " laid" : "no city laid", waited, cities.Posts, raised, raised >= 0f ? waited - raised : -1f, Arriving.Length > 0 ? Arriving : "(none found)", cities.IslandSaid(save.islandsSeed, cityKey, began)));
    }

    int putAshore;

    IEnumerator OnceTheLandStands(Vector3 standing, float yaw, bool madeOnOlderLand)
    {
        int put = ++putAshore;
        bool dark = HeldAshore.NoLandYet(standing);
        if (dark)
        {
            Arriving = IslandMade;
            ArrivingDark = 1f;
            Quieten();
        }
        yield return HeldAshore.Until(standing, yaw, "SAVE", CrewToCome.OwnLandWaitedFor, () => put == putAshore && !InAFriendsNow);
        if (madeOnOlderLand && !InAFriendsNow && put == putAshore && Sailor.Mine is { Aboard: false } me && GroundHere.Now is { } ground && HomeLift.OutOf(standing, ground.HeightAt(new Vector2(standing.x, standing.z))) is { } lifted)
        {
            me.Strand(lifted, yaw);
            Debug.Log($"SAVE made on older land: put {lifted.y - standing.y:0.0} m higher, on the ground as it is now");
        }
        if (dark && put == putAshore) yield return Lifting();
    }

    static IEnumerator Lifting()
    {
        float t = 0f;
        while (t < ArrivingLifts)
        {
            t += GameClock.FrameTookSeconds;
            ArrivingDark = 1f - Mathf.Clamp01(t / ArrivingLifts);
            Quieten();
            yield return null;
        }
        ArrivingDark = 0f;
        Arriving = null;
        Quieten();
    }

    static void Quieten()
    {
        AudioListener.volume = Settings.Sound * Mathf.Lerp(1f, ArrivingQuiet, ArrivingDark);
        if (Castaway.Instance is { } start) start.Hold.HiddenElsewhere = ArrivingDark >= 1f;
    }

    static void StyleArriving()
    {
        arrivingStyle ??= new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Normal };
        arrivingStyle.fontSize = ArrivingWords.LettersHigh(Screen.height);
        arrivingStyle.normal.textColor = new Color(0.86f, 0.83f, 0.74f);
    }

    static void DrawSailIn()
    {
        if (Open || string.IsNullOrEmpty(CitiesInWorld.SailInWords)) return;
        StyleArriving();
        var band = new Rect(0f, Screen.height * ArrivingWords.SailInAt, Screen.width, Screen.height * ArrivingWords.SailInHigh);
        ScreenMarks.Fill(band, new Color(0f, 0f, 0f, ArrivingWords.SailInShade));
        GUI.color = Color.white;
        GUI.Label(band, CitiesInWorld.SailInWords, arrivingStyle);
    }

    static void DrawArriving()
    {
        if (ArrivingDark <= 0f)
        {
            DrawSailIn();
            return;
        }
        GUI.color = new Color(0f, 0f, 0f, ArrivingDark);
        GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
        if (!string.IsNullOrEmpty(Arriving))
        {
            StyleArriving();
            GUI.color = new Color(1f, 1f, 1f, ArrivingDark);
            GUI.Label(new Rect(0, Screen.height * 0.4f, Screen.width, Screen.height * 0.2f), Arriving, arrivingStyle);
        }
        GUI.color = Color.white;
    }
}
