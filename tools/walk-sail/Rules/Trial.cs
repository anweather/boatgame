using System.Collections.Generic;
using UnityEngine;

// The same wind, sea and helm for some minutes, for .NET and the page to run and be held against each other: she begins off the cay, two aboard, and is steered by a mark that moves from side to side of the way home, her sheet hauled and eased by numbers of the clock. All gives where she is, how she is turned and how she goes, ten times a second.
public static class Trial
{
    public static List<float> All(float[] told, float seconds) => All(told, seconds, false, Afloat.Asks);

    public static List<float> Ashore(float[] told, float seconds) => All(told, seconds, true, Afloat.Asks);

    public static List<float> Asked(float[] told, float seconds, int every) => All(told, seconds, false, every % 10, every > 10 ? 1f : 0.5f);

    static List<float> All(float[] told, float seconds, bool shoals, int every, float longer = 1f)
    {
        var she = Afloat.Told(told);
        she.boat.sea.every = every;
        if (shoals)
        {
            var from = new Vector2(she.boat.body.position.x, she.boat.body.position.z);
            she.bedAt = at => -0.25f - 0.03f * (at - from).magnitude + 0.5f * Mathf.Sin(at.x * 0.11f);
            for (int k = 0; k < 12; k++) she.posts.Add(new Vector3(from.x - 9f - k, from.y - 14f + k, 0.2f));
        }
        var hand = she.Aboard(new Vector3(0f, 0f, -1.4f));
        hand.HasTiller = true;
        she.Aboard(new Vector3(0.6f, 0f, 0.4f));
        she.boat.step.Sail.SheetParted = false;
        var all = new List<float>();
        float step = Afloat.Step * longer;
        int steps = Mathf.RoundToInt(seconds / step), told_ = Mathf.RoundToInt(0.1f / step);
        for (int i = 0; i < steps; i++)
        {
            float t = i * step;
            var body = she.boat.body;
            float way = she.boat.Yaw, mark = Mathf.Atan2(she.weather.windToward.x, she.weather.windToward.y) * Mathf.Rad2Deg + 65f * Mathf.Sin(t * 0.021f) + 25f * Mathf.Sin(t * 0.13f);
            float wants = Mathf.Clamp(Mathf.DeltaAngle(way, mark) * 0.9f - body.angularVelocity.y * 40f, -30f, 30f);
            hand.Steer = Mathf.Clamp((wants - she.boat.step.Rudder.set) / 6f, -1f, 1f);
            she.Sheeted(Mathf.Clamp((60f + 25f * Mathf.Sin(t * 0.05f) - she.boat.step.Sail.sheet) / 5f, -1f, 1f), step);
            she.Tick(step);
            if (i % told_ != told_ - 1) continue;
            Put(all, body.position);
            all.Add(body.rotation.x);
            all.Add(body.rotation.y);
            all.Add(body.rotation.z);
            all.Add(body.rotation.w);
            Put(all, body.velocity);
            Put(all, body.angularVelocity);
            all.Add(she.boat.step.Sail.Boom);
            all.Add(she.boat.step.Rudder.angle);
            all.Add(she.gust);
        }
        return all;
    }

    static void Put(List<float> all, Vector3 v)
    {
        all.Add(v.x);
        all.Add(v.y);
        all.Add(v.z);
    }
}
