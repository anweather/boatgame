// The fresh water of a worn gorge for whoever stands or falls in it (#203): its level over a place in the island's own metres, and how it draws them along: down the stream, round and out under the falls.
using UnityEngine;

public static class GorgeWading
{
    public const float Draws = 0.55f, Under = 1.1f, Over = 0.05f;

    public static bool At(GorgeRock rock, Vector3 at, out float level, out Vector3 flow)
    {
        level = 0f;
        flow = Vector3.zero;
        if (!rock.InHole(at.x, at.z) || !rock.solid.Where(at.x, at.z, out float s, out float n) || s < 0.5f || s > rock.line.Length - 2f || Mathf.Abs(n) > 15f) return false;
        level = rock.line.Water(s);
        if (rock.TopAt(at.x, at.z, level + 0.4f) > level - Over) return false;
        var step = rock.line.steps[Mathf.Clamp((int)s, 0, rock.line.Length - 1)];
        float ds = s - GorgeLine.PoolAt, off = Mathf.Sqrt(ds * ds + n * n), still = Mathf.Max(GorgeLine.Hump(s, rock.line.LowerFrom - 6f, rock.line.LowerTo + 6f), Mathf.Clamp01(1.3f - off / GorgeLine.PoolRound));
        flow = new Vector3(step.down.x, 0f, step.down.y) * (Draws * Mathf.Lerp(1f, 0.15f, Mathf.Clamp01(still * 2f)));
        if (off > 4.5f || off < 0.01f) return true;
        var middle = rock.line.Place(GorgeLine.PoolAt, 0f, 0f);
        flow += new Vector3(at.x - middle.x, 0f, at.z - middle.z).normalized * (Under * (1f - off / 4.5f));
        return true;
    }
}
