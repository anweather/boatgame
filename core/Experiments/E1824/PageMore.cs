using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// What the castle town's page needs beside the shapes (#1824): its waters as strips, the places one may look from, and what each step of its growing is called.
static class PageMore
{
    sealed record Place(string name, float[] at, float yaw, float pitch, bool fly, int? hour, float? fov);

    static Place Stand(string name, float x, float z, float yaw, float pitch, int hour, float high = float.NaN) => new(name, new[] { x, float.IsNaN(high) ? 0f : high, z }, yaw, pitch, false, hour, null);

    static Place Fly(string name, float x, float y, float z, float yaw, float pitch, int hour, float fov = 62f) => new(name, new[] { x, y, z }, yaw, pitch, true, hour, fov);

    public static object Of(CastlePlan plan) => new { waters = Waters(plan), places = Places(plan), steps = Steps };

    static readonly string[] Steps =
    {
        "Before anybody came: pines from the bay to the cliff.",
        "A lord cleared the headland, cut a ditch across it and built over the ocean.",
        "The road down to his ships, broad in its bends for a loaded cart, and a quay at its foot.",
        "The town grew along the road, and its alleys behind it.",
        "It had outgrown itself, and built a wall.",
        "Fields to the south, where the haul was short. The forest starts where the slope or the haul grew too much.",
    };

    static Place[] Places(CastlePlan plan)
    {
        return new[]
        {
            Fly("From the ocean", -690f, 3f, -250f, 57f, 11f, 2, 52f),
            Fly("From the bay", 742f, 2.4f, 96f, -99f, 5f, 0, 42f),
            Fly("From above", 330f, 300f, -480f, -32f, -31f, 1, 50f),
            Stand("The quay", 485.6f, -24f, 164f, 5f, 0),
            Stand("The dock gate", 357f, -35f, -52f, 10f, 0),
            Stand("The market", 192f, 6f, -80f, 3f, 1),
            Stand("The High Street", 60.6f, -39.8f, -122f, 5f, 0),
            Stand("An alley", 47f, -59.5f, -114f, 5f, 1),
            Stand("Before the castle", -92f, 27f, -106f, 9f, 1),
            Stand("The castle's court", -168f, -3f, -90f, 11f, 1),
            Stand("The archers' line", -168.6f, -67.5f, -122f, 1f, 1),
            Stand("The stables", -224f, 60f, 4f, 4f, 1),
            Stand("The double stair", -357.4f, 1f, -91f, 16f, 1, 87.35f),
            Stand("The roof", -338f, 5f, -78f, 14f, 1, 119.35f),
            Stand("The castle's garden", -372f, 113f, 180f, 11f, 1),
            Stand("In the wood", 20f, 262f, 40f, 6f, 1),
            Stand("The fields and the windmill", 70f, -240f, -105f, 6f, 1),
            Fly("The foot of the cliff", -505f, 5f, -150f, 58f, 17f, 1),
            Stand("On the town's wall", -40f, 125.6f, 82f, -5f, 1, 76f),
            Stand("The market in the evening", 192f, 6f, -80f, 3f, 2),
        };
    }

    static List<List<float[][]>> Waters(CastlePlan plan)
    {
        var all = new List<List<float[][]>>();
        var stream = plan.land.stream;
        var line = new List<float[][]>();
        for (float t = 0f; t < stream.Length; t += 4f)
        {
            Vector2 at = stream.At(t), side = CastleLine.Left(stream.WayAbout(t, 4f)) * 2.6f;
            float y = plan.ground.StreamTop(t);
            float falls = t > 4f && plan.ground.StreamTop(t - 4f) - y > 0.7f ? 2f : 1f;
            line.Add(new[] { new[] { at.x + side.x, at.y + side.y, y, falls }, new[] { at.x - side.x, at.y - side.y, y, falls } });
        }
        all.Add(line);
        var moat = new List<float[][]>();
        var wall = plan.townWall;
        float near = plan.recipe.town.thick * 0.5f + 0.6f, far = near + plan.recipe.town.ditch + 1.6f;
        for (float t = 0f; t < wall.Length; t += 2f)
        {
            Vector2 at = wall.At(t);
            if (!CastleGround.WetSide(plan.recipe, at)) continue;
            Vector2 outward = CastleLine.Left(wall.WayAbout(t, 9f));
            if (plan.InTown(at + outward * 4f)) outward = -outward;
            moat.Add(new[] { new[] { at.x + outward.x * near, at.y + outward.y * near, plan.recipe.town.water, 1f }, new[] { at.x + outward.x * far, at.y + outward.y * far, plan.recipe.town.water, 1f } });
        }
        all.Add(moat);
        return all;
    }
}
