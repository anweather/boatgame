using System;
using UnityEngine;

// How an island runs at a moment of the world's clock (#1748): the rain of the last hours at five places of it, so that a storm whose edge crosses the island wets one side of it, and from it a row for every thin fall (how plain it is, how wide) and every stream (how brown, how deep, how fast, how loud), and the brown fan before each mouth. Worked out off the main thread; the same for whoever asks for the same moment.
public sealed class RunOffNow
{
    public const int Places = 5, Rows = RunOffGround.MostFalls + RunOffGround.MostStreams;
    public const float Aside = 0.55f;

    readonly RunOffGround ground;
    readonly Vector2[] places = new Vector2[Places];
    readonly int[] placeOf = new int[Rows];
    readonly RainPast[] pasts = new RainPast[Places];

    public readonly Vector4[] rows = new Vector4[Rows];
    public readonly Fan[] fans;
    public bool Falls { get; private set; }
    public bool Streams { get; private set; }

    public RunOffNow(RunOffGround ground, float reach)
    {
        this.ground = ground;
        fans = new Fan[ground.streams.Count];
        for (int k = 1; k < Places; k++) places[k] = new Vector2(Mathf.Sin(k * Mathf.PI / 2f), Mathf.Cos(k * Mathf.PI / 2f)) * (reach * Aside);
        for (int k = 0; k < ground.falls.Count; k++) placeOf[k] = Nearest(ground.falls[k].drains.middle);
        for (int k = 0; k < ground.streams.Count; k++) placeOf[RunOffGround.MostFalls + k] = Nearest(ground.streams[k].drains.middle);
    }

    int Nearest(Vector2 p)
    {
        int best = 0;
        for (int k = 1; k < Places; k++)
            if ((places[k] - p).sqrMagnitude < (places[best] - p).sqrMagnitude) best = k;
        return best;
    }

    public void At(double now, Func<Vector2, double, float> rain)
    {
        for (int k = 0; k < Places; k++)
        {
            var at = places[k];
            pasts[k] = RainPast.At(now, t => rain(at, t), pasts[k]);
        }
        Falls = Streams = false;
        for (int k = 0; k < ground.falls.Count; k++)
        {
            float flow = RunOff.Flow(ground.falls[k].drains, pasts[placeOf[k]], now), shown = RunOff.Shown(flow);
            rows[k] = new Vector4(shown, RunOff.Wide(flow), 0f, 0f);
            Falls |= shown > 0f;
        }
        for (int k = 0; k < ground.streams.Count; k++)
        {
            int row = RunOffGround.MostFalls + k;
            var s = ground.streams[k];
            var past = pasts[placeOf[row]];
            float flow = RunOff.Flow(s.drains, past, now), times = RunOff.Times(flow, s.drains.drains), wide = 2f * s.half[^1], brown = RunOff.Brown(times);
            rows[row] = new Vector4(brown, RunOff.Depth(flow, wide, s.slope), Mathf.Min(RunOff.Speed(flow, wide, s.slope), 4f), RunOff.Rumble(flow, times));
            fans[k] = RunOff.FanOf(s.drains, past, now);
            Streams |= brown > 0f;
        }
    }
}
