using UnityEngine;

// A fire's recipe baked into a loop of frames (X37): its flow warmed up, then each frame's heat, soot and motion kept, and the last frames of a longer run blended into the first so the loop runs on without a jump. Heat is 0..1 of the recipe's HeatTop, its contrast sharpened by the recipe (X41), soot 0..1, both faded to nothing at the frame's top and (but for a tiling fire) its sides so no frame bleeds into the next, motion the frame's drift to the next frame in frames.
public sealed class FireFrames
{
    public readonly int Count, Size;
    public readonly float[][] Heat, Soot, MoveX, MoveY;

    public FireFrames(int count, int size)
    {
        Count = count;
        Size = size;
        Heat = new float[count][];
        Soot = new float[count][];
        MoveX = new float[count][];
        MoveY = new float[count][];
    }

    public float Difference(int a, int b)
    {
        double sum = 0;
        var x = Heat[a];
        var y = Heat[b];
        for (int i = 0; i < x.Length; i++) sum += Mathf.Abs(x[i] - y[i]);
        return (float)(sum / x.Length);
    }

    public float MeanStep()
    {
        double sum = 0;
        for (int i = 0; i + 1 < Count; i++) sum += Difference(i, i + 1);
        return (float)(sum / (Count - 1));
    }

    public static FireFrames Bake(FireRecipe recipe)
    {
        var flow = new FireFlow(recipe);
        int warm = Mathf.RoundToInt(recipe.WarmSeconds / recipe.FrameSeconds);
        for (int i = 0; i < warm; i++) flow.Frame();
        int count = recipe.Frames, blend = Mathf.Clamp(recipe.BlendFrames, 0, count);
        var run = new FireFrames(count + blend, flow.N);
        for (int f = 0; f < count + blend; f++)
        {
            Keep(flow, run, f);
            flow.Frame();
        }
        var loop = new FireFrames(count, flow.N);
        for (int f = 0; f < count; f++)
        {
            if (f >= blend)
            {
                loop.Heat[f] = run.Heat[f];
                loop.Soot[f] = run.Soot[f];
                loop.MoveX[f] = run.MoveX[f];
                loop.MoveY[f] = run.MoveY[f];
                continue;
            }
            float w = (float)f / blend;
            loop.Heat[f] = Mix(run.Heat[count + f], run.Heat[f], w);
            loop.Soot[f] = Mix(run.Soot[count + f], run.Soot[f], w);
            loop.MoveX[f] = Mix(run.MoveX[count + f], run.MoveX[f], w);
            loop.MoveY[f] = Mix(run.MoveY[count + f], run.MoveY[f], w);
        }
        return loop;
    }

    static void Keep(FireFlow flow, FireFrames into, int f)
    {
        int c = flow.N * flow.N;
        float top = 1f / flow.Recipe.HeatTop, move = flow.Recipe.FrameSeconds;
        var heat = new float[c];
        var soot = new float[c];
        var mx = new float[c];
        var my = new float[c];
        for (int i = 0; i < c; i++)
        {
            float border = Border(flow, i % flow.N, i / flow.N);
            heat[i] = flow.Recipe.Shaped(flow.HeatField[i] * top) * border;
            soot[i] = Mathf.Clamp(flow.SootField[i], 0f, 1f) * border;
            mx[i] = flow.U[i] * move;
            my[i] = flow.V[i] * move;
        }
        into.Heat[f] = heat;
        into.Soot[f] = soot;
        into.MoveX[f] = mx;
        into.MoveY[f] = my;
    }

    public static float Border(FireFlow flow, int x, int y)
    {
        int n = flow.N, band = Mathf.Max(1, n / 12);
        float top = Mathf.Clamp((float)(n - 1 - y) / band, 0f, 1f);
        float side = flow.Recipe.Tiles ? 1f : Mathf.Clamp((float)Mathf.Min(x, n - 1 - x) / band, 0f, 1f);
        float edge = top * side;
        return edge * edge * (3f - 2f * edge);
    }

    static float[] Mix(float[] a, float[] b, float w)
    {
        var m = new float[a.Length];
        for (int i = 0; i < a.Length; i++) m[i] = a[i] + (b[i] - a[i]) * w;
        return m;
    }
}
