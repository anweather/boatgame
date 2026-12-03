using System.Globalization;
using System.Text;
using UnityEngine;

// The eye drifting in toward a place for a film of its stand-ins (F49, tools/measure/land/tree-standins.mjs): Over metres up, held From metres out along a way for Settles seconds, then drawn in to To metres over Seconds, its distance shrinking by the same share each frame so every line is crossed as slowly, always looking at the place, with a field of view of its own if given; each frame's distance goes in Rows, so a film's frames can be read against the lines (TreeLevels), and given a folder each frame from the start of the drift is saved there whole at the view's own size (f0000.png on).
[DefaultExecutionOrder(150)]
public class EyeDrift : MonoBehaviour
{
    public const float Settles = 3f;

    Vector3 at, way;
    float from, to, seconds, over, began, fov;
    string film;
    int frame;
    readonly StringBuilder rows = new StringBuilder("frame,time,metres\n");

    public bool Done { get; private set; }
    public string Rows => rows.ToString();

    public static EyeDrift Send(Vector3 at, Vector3 way, float from, float to, float seconds, float over, float fov = 0f, string film = null)
    {
        var drift = new GameObject("Eye drift").AddComponent<EyeDrift>();
        way.y = 0f;
        drift.at = at;
        drift.way = way.normalized;
        drift.from = from;
        drift.to = to;
        drift.seconds = seconds;
        drift.over = over;
        drift.fov = fov;
        drift.film = film;
        drift.began = GameClock.Time + Settles;
        drift.Place(from);
        return drift;
    }

    void LateUpdate()
    {
        using var cost = Cost.Of("EyeDrift.LateUpdate");
        if (Done) return;
        float t = Mathf.Clamp01((GameClock.Time - began) / seconds);
        float metres = from * Mathf.Pow(to / from, t);
        Place(metres);
        if (GameClock.Time >= began)
        {
            if (film != null) ScreenCapture.CaptureScreenshot(System.IO.Path.Combine(film, $"f{frame:0000}.png"));
            rows.AppendLine(string.Format(CultureInfo.InvariantCulture, "{0},{1:0.000},{2:0.0}", frame++, GameClock.Time - began, metres));
        }
        if (t >= 1f) Done = true;
    }

    void Place(float metres)
    {
        var cam = Camera.main;
        if (cam == null) return;
        var eye = at + way * metres + Vector3.up * over;
        cam.transform.SetPositionAndRotation(eye, Quaternion.LookRotation(at - eye));
        if (fov > 0f) cam.fieldOfView = fov;
    }
}
