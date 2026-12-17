// The tell-tales drawn (E1175): six short lines on a boat's first sail, laid each time its cloth is shaped from TellTales' sums, eased as a yarn takes a moment to lift; made only with -tell-tales, so without it nothing is made or drawn.
using UnityEngine;

public sealed class TellTaleYarns
{
    public const float Width = 0.012f, Eases = 0.15f;

    public static bool Shown => CommandLine.Has("-tell-tales");

    readonly LineRenderer[] lines = new LineRenderer[TellTales.Yarns];
    readonly Vector3[] points = new Vector3[TellTales.Yarns * TellTales.Points];
    readonly Vector3[] one = new Vector3[TellTales.Points];
    float windward, lee;

    public TellTaleYarns(Transform cloth, Material wool)
    {
        for (int i = 0; i < lines.Length; i++)
        {
            var go = new GameObject("Tell-tale " + (i + 1));
            go.transform.SetParent(cloth, false);
            var line = go.AddComponent<LineRenderer>();
            line.sharedMaterial = wool;
            line.widthMultiplier = Width;
            line.positionCount = TellTales.Points;
            line.useWorldSpace = false;
            line.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            lines[i] = line;
        }
    }

    public void Hide()
    {
        foreach (var line in lines) line.enabled = false;
    }

    public void Show(Vector3[] cloth, Sail sail, float fill, Transform clothAt, Vector3 boatForward, float time, float dt)
    {
        if (sail.set < 0.01f)
        {
            Hide();
            return;
        }
        windward = SailShape.Eased(windward, TellTales.WindwardLift(sail.AngleOfAttack), dt, Eases);
        lee = SailShape.Eased(lee, TellTales.LeeLift(sail.AngleOfAttack), dt, Eases);
        int middle = SailShape.Up / 2 * (SailShape.Across + 1);
        bool luffAtStart = Vector3.Dot(clothAt.TransformDirection(cloth[middle] - cloth[middle + SailShape.Across]), boatForward) >= 0f;
        TellTales.All(cloth, points, luffAtStart, fill >= 0f ? 1f : -1f, windward, lee, TellTales.Flow(sail.ApparentWind.magnitude), time);
        for (int i = 0; i < lines.Length; i++)
        {
            System.Array.Copy(points, i * TellTales.Points, one, 0, TellTales.Points);
            lines[i].SetPositions(one);
            lines[i].enabled = true;
        }
    }
}
