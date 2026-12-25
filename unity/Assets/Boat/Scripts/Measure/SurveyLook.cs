using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

// What a survey's island is drawn as at a frame of its film (T130, IslandSurvey, ViewTaker): whether it is raised and built, which of its ground's two steps of detail shows, whether its ground carries its layers and, for a generated island, its own look, whether its far shape is drawn, and the plan's step of detail when it is not raised, whether the eye is still arriving (T131) and whether every island near is built (Islands.Ready); a line of state.csv a frame.
public static class SurveyLook
{
    public const string Head = "frame,raised,built,shown,near,far,layers,madeLook,farShape,detail,raisedNear,notBuilt,arriving,ready";

    static readonly int MadeLookId = Shader.PropertyToID("_MadeLook"), LayersId = Shader.PropertyToID("_GroundLayers");
    static readonly MaterialPropertyBlock block = new();
    static readonly List<IslandPlan> plans = new();

    public static string Line(int frame, bool arriving, SurveyStop stop, int worldSeed, Vector3 eye)
    {
        var islands = Islands.Instance;
        RaisedIsland mine = null;
        int raisedNear = 0, notBuilt = 0;
        if (islands != null)
            foreach (var b in islands.Raised)
            {
                if (World.Distance(b.plan.centre, stop.centre) < 5f) mine = b;
                if (World.Distance(b.plan.centre, new Vector2(eye.x, eye.z)) > 6000f) continue;
                raisedNear++;
                if (b.root == null || b.raising != null || b.later != null || !b.solid) notBuilt++;
            }
        IslandPlan plan = mine?.plan;
        if (plan == null)
        {
            plans.Clear();
            IslandPlan.Near(worldSeed, stop.centre, 10f, plans);
            foreach (var p in plans)
                if (World.Distance(p.centre, stop.centre) < 5f) plan = p;
        }
        bool built = mine != null && mine.root != null && mine.raising == null && mine.later == null && mine.solid;
        bool shown = mine != null && mine.shown && mine.parts != null;
        bool layers = false, madeLook = plan != null && plan.made == null;
        if (mine != null && mine.ground != null)
        {
            mine.ground.GetPropertyBlock(block);
            layers = block.GetTexture(LayersId) != null;
            if (plan.made != null) madeLook = block.GetFloat(MadeLookId) > 0.5f;
        }
        bool drawnFar = plan != null && FarShapes.DrewLast(new IslandSeen(plan), out _);
        string B(bool b) => b ? "1" : "0";
        return string.Join(",", frame.ToString(CultureInfo.InvariantCulture), B(mine != null), B(built), B(shown), B(Visible(mine?.near)), B(Visible(mine?.far)), B(layers), B(madeLook), B(drawnFar),
            plan == null ? "-1" : plan.Detail.ToString(CultureInfo.InvariantCulture), raisedNear.ToString(CultureInfo.InvariantCulture), notBuilt.ToString(CultureInfo.InvariantCulture), B(arriving), B(islands == null || islands.Ready));
    }

    static bool Visible(List<Renderer> parts)
    {
        if (parts == null) return false;
        foreach (var r in parts)
            if (r != null && r.isVisible) return true;
        return false;
    }
}
