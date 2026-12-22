using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEngine;

// The Debug page's "A ship by the dock" worked in a build started as a player starts it (B315; -ship-check <folder>, tools/check/guards/ship.mjs): first that the ship stowed is not drawn (B315: kept on, she must still be hidden), then from the fresh start on the wrecked island and after each of the page's places, the row taken as a player takes it, then whether she is there to see (her object on, her parts drawn, her share of a view from her pier), at her pier, and boarded; a picture from her pier and one from one's own eyes each time, and a SHIP CHECK line.
public class ShipCheck : MonoBehaviour
{
    const int OutlineLayer = 31;
    const string Row = "A ship by the dock";
    public const float LeastShare = 0.005f, FarthestFromPier = 30f;

    static readonly string[] Places =
    {
        "",
        "Jump to the raft built",
        "Go to the village",
        "Go to the forest island",
        "Go to the open sea",
        "Jump to a storm",
        "Jump to the flax",
        "Jump to a glass sea",
        "Jump to the crossing",
    };

    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    string folder;

    public static void Run(string folder)
    {
        var t = new GameObject("Ship check").AddComponent<ShipCheck>();
        t.folder = folder;
    }

    IEnumerator Start()
    {
        Application.runInBackground = true;
        Directory.CreateDirectory(folder);
        float from = GameClock.Time;
        while ((Castaway.Instance == null || !Castaway.Instance.CanSkip || Sailor.Mine == null || OwnRafts.Instance == null) && GameClock.Time - from < 120f) yield return null;
        yield return Wait(4f);
        int failed = 0;
        int shownStowed = Drawn(OwnRafts.Instance.ship, out int partsStowed);
        bool unseen = OwnRafts.Instance.ship.Stowed && shownStowed == 0;
        if (!unseen) failed++;
        Debug.Log("SHIP CHECK stowed before the row: " + (unseen ? "PASS" : "FAIL") + ", " + (OwnRafts.Instance.ship.Stowed ? "stowed" : "laid") + ", parts drawn " + shownStowed + "/" + partsStowed + " (none while she is stowed)");
        for (int i = 0; i < Places.Length; i++)
        {
            string place = Places[i];
            string name = place == "" ? "the fresh start" : "after \"" + place + "\"";
            if (place != "")
            {
                if (!Take(place, out string why))
                {
                    Debug.Log("SHIP CHECK " + name + ": no such place row (" + why + ")");
                    continue;
                }
                yield return Wait(6f);
            }
            if (!Take(Row, out string none))
            {
                failed++;
                Debug.Log("SHIP CHECK " + name + ": FAIL, no \"" + Row + "\" row (" + none + ")");
                continue;
            }
            yield return Wait(4f);
            yield return new WaitForEndOfFrame();
            if (!Judge(name, i, out string line)) failed++;
            Debug.Log("SHIP CHECK " + line);
        }
        Debug.Log("SHIP CHECK done: " + failed + " failed");
        yield return null;
        Application.Quit();
    }

    static IEnumerator Wait(float seconds)
    {
        float from = GameClock.Time;
        int frames = 0;
        while (GameClock.Time - from < seconds || frames < 30)
        {
            frames++;
            yield return null;
        }
    }

    static bool Take(string label, out string why)
    {
        why = null;
        var rows = new List<DebugMenu.Row>(DebugMenu.Rows(() => { }));
        Debug.Log("SHIP CHECK the Debug page's rows before " + label + ": " + string.Join(" | ", rows.ConvertAll(r => r.label)));
        var row = rows.Find(r => r.label.StartsWith(label));
        if (row == null)
        {
            rows = new List<DebugMenu.Row>(DebugMenu.AdvancedRows());
            row = rows.Find(r => r.label.StartsWith(label));
        }
        if (row == null || row.take == null)
        {
            why = "the rows: " + string.Join(", ", rows.ConvertAll(r => r.label));
            return false;
        }
        row.take();
        return true;
    }

    bool Judge(string name, int index, out string line)
    {
        var berth = OwnRafts.Instance;
        var ship = berth.ship;
        var me = Sailor.Mine;
        int drawn = Drawn(ship, out int parts);
        var pier = berth.Pier;
        var at = ship.transform.position;
        float fromBerth = new Vector2(at.x - pier.berth.at.x, at.z - pier.berth.at.y).magnitude;
        var eye = new Vector3(pier.from.x, Village.Instance.deck + 2.5f, pier.from.y) - new Vector3(pier.way.x, 0f, pier.way.y) * 6f;
        string stem = Path.Combine(folder, index.ToString("00") + "-" + (index == 0 ? "fresh" : Places[index].Replace("\"", "").Replace(' ', '-').ToLowerInvariant()));
        ViewTaker.Save(stem + "-own-eyes.png");
        float share = FromPier(ship, eye, stem + "-from-pier.png");
        bool on = ship.gameObject.activeInHierarchy;
        bool aboard = me != null && me.boat == ship;
        bool pass = on && !ship.Stowed && drawn > 0 && share >= LeastShare && fromBerth <= FarthestFromPier && aboard;
        line = string.Format(Inv, "{0}: {1}, her object {2}, {3}, parts drawn {4}/{5}, her share of the view from her pier {6:0.000} (at least {7:0.000}), {8:0.0} m from her berth (at most {9:0}), {10}",
            name, pass ? "PASS" : "FAIL", on ? "on" : "off", ship.Stowed ? "stowed" : "laid", drawn, parts, share, LeastShare, fromBerth, FarthestFromPier, aboard ? "aboard her" : "not aboard her");
        return pass;
    }

    static int Drawn(Boat ship, out int parts)
    {
        int drawn = 0;
        parts = 0;
        foreach (var r in ship.GetComponentsInChildren<Renderer>(true))
        {
            parts++;
            if (r.enabled && r.gameObject.activeInHierarchy) drawn++;
        }
        return drawn;
    }

    static float FromPier(Boat ship, Vector3 eye, string path)
    {
        var main = Camera.main;
        var c = new GameObject("Ship check camera").AddComponent<Camera>();
        c.CopyFrom(main);
        c.enabled = false;
        c.transform.SetPositionAndRotation(eye, Quaternion.LookRotation(ship.transform.position + Vector3.up * 3f - eye, Vector3.up));
        c.fieldOfView = 60f;
        int w = ViewTaker.Width, h = ViewTaker.Height;
        c.aspect = (float)w / h;
        var rt = new RenderTexture(w, h, 24, RenderTextureFormat.ARGB32);
        c.targetTexture = rt;
        c.Render();
        var tex = Read(rt, w, h);
        File.WriteAllBytes(path, tex.EncodeToPNG());
        Destroy(tex);
        var kept = new List<(GameObject go, int layer)>();
        foreach (var t in ship.GetComponentsInChildren<Transform>(true))
        {
            kept.Add((t.gameObject, t.gameObject.layer));
            t.gameObject.layer = OutlineLayer;
        }
        c.cullingMask = 1 << OutlineLayer;
        c.clearFlags = CameraClearFlags.SolidColor;
        c.backgroundColor = Color.magenta;
        c.Render();
        foreach (var (go, layer) in kept) go.layer = layer;
        var alone = Read(rt, w, h);
        int seen = 0;
        foreach (var p in alone.GetPixels32())
            if (p.r < 200 || p.g > 60 || p.b < 200) seen++;
        Destroy(alone);
        c.targetTexture = null;
        Destroy(c.gameObject);
        rt.Release();
        Destroy(rt);
        return (float)seen / (w * h);
    }

    static Texture2D Read(RenderTexture rt, int w, int h)
    {
        var was = RenderTexture.active;
        RenderTexture.active = rt;
        var tex = new Texture2D(w, h, TextureFormat.RGB24, false);
        tex.ReadPixels(new Rect(0, 0, w, h), 0, 0);
        RenderTexture.active = was;
        return tex;
    }
}
