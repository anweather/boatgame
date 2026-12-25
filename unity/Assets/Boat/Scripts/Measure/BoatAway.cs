using System.Globalization;
using System.Text;
using UnityEngine;

// A boat sent away from a still eye for a film of her stand-ins (F48, tools/measure/boats/standins.mjs): cast off and held kinematic, she runs straight out along a way from From to To metres off the eye over Seconds, headed HeadedOff degrees off it so she is seen from her quarter, held at From for Settles seconds first while her sails swing to her new heading, her distance growing by the same share each frame so every line is crossed as slowly, her sails as they were; the eye 3 m over the sea looks at her middle, its field of view narrowed as she goes so she keeps about Keep of the picture's height (the stand-ins' lines are metres, BoatStandIns follows the view). Each frame's distance and the level her lines give it go in Rows.
[DefaultExecutionOrder(150)]
public class BoatAway : MonoBehaviour
{
    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

    public const float EyeOver = 3f, Keep = 0.35f, Widest = 60f, Narrowest = 0.5f, HeadedOff = 50f, Settles = 4f;

    Boat boat;
    Vector3 eye;
    Vector2 way;
    float from, to, seconds, began, tall, level;
    int frame;
    readonly StringBuilder rows = new StringBuilder("frame,time,metres,fov,level\n");

    public bool Done { get; private set; }
    public string Rows => rows.ToString();

    public static BoatAway Send(Boat boat, Vector2 eyeAt, Vector2 way, float from, float to, float seconds, float tall)
    {
        var away = new GameObject("Boat away").AddComponent<BoatAway>();
        var sea = SeaInScene.Handed;
        away.boat = boat;
        away.level = sea.Here ? sea.Level : 0f;
        away.eye = new Vector3(eyeAt.x, away.level + EyeOver, eyeAt.y);
        away.way = way.normalized;
        away.from = from;
        away.to = to;
        away.seconds = seconds;
        away.tall = tall;
        away.began = GameClock.Time + Settles;
        boat.Afloat.HeldBy = null;
        boat.Afloat.ShowTie(null, 0f);
        away.Place(from);
        return away;
    }

    void LateUpdate()
    {
        using var cost = Cost.Of("BoatAway.LateUpdate");
        if (boat == null || Done) return;
        float t = Mathf.Clamp01((GameClock.Time - began) / seconds);
        float metres = from * Mathf.Pow(to / from, t);
        Place(metres);
        var cam = Camera.main;
        if (cam != null)
        {
            var middle = boat.transform.position + Vector3.up * tall * 0.4f;
            cam.transform.SetPositionAndRotation(eye, Quaternion.LookRotation(middle - eye));
            cam.fieldOfView = Mathf.Clamp(2f * Mathf.Atan(tall / Keep * 0.5f / metres) * Mathf.Rad2Deg, Narrowest, Widest);
            string drawn = metres < BoatLevels.WholeTo ? "whole" : metres < BoatLevels.PlainTo ? "plain" : metres < BoatLevels.BlockTo ? "block" : "far";
            if (GameClock.Time >= began) rows.AppendLine(string.Format(CultureInfo.InvariantCulture, "{0},{1:0.000},{2:0.0},{3:0.000},{4}", frame++, GameClock.Time - began, metres, cam.fieldOfView, drawn));
        }
        if (t >= 1f) Done = true;
    }

    void Place(float metres)
    {
        var at = new Vector2(eye.x, eye.z) + way * metres;
        var p = new Vector3(at.x, boat.transform.position.y, at.y);
        var turn = Quaternion.Euler(0f, HeadedOff, 0f) * Quaternion.LookRotation(new Vector3(way.x, 0f, way.y), Vector3.up);
        if (boat.Body != null)
        {
            boat.Body.isKinematic = true;
            boat.Body.position = p;
            boat.Body.rotation = turn;
        }
        boat.transform.SetPositionAndRotation(p, turn);
    }
}
