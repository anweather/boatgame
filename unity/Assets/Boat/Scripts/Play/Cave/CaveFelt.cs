using UnityEngine;

// What a narrow place does to whoever goes into it, before the walls touch them: how close it is a step or two ahead, how fast and how shallow the breath goes, how much the view draws in, how the head turns with the shoulders. Numbers only; the page and the game make breath and view of them.
public sealed class CaveFelt
{
    public const float Calm = 12f, Tightest = 27f, DrawsIn = 7f, Rolls = 7f;

    public float close, breaths = Calm, breath, loud, draws, roll, scrapes, cold;
    float ahead;

    public void Step(float dt, CaveBody body, Vector3 look, bool dark, float weary)
    {
        float near = Ahead(body, look);
        ahead += (near - ahead) * (1f - Mathf.Exp(-dt * (near > ahead ? 3f : 0.8f)));
        float here = Mathf.Max(body.turned * 0.8f, Mathf.Clamp01((CaveBody.Bent - body.tall) / (CaveBody.Bent - CaveBody.Least)));
        close = Mathf.Max(ahead * 0.75f, here);
        cold += ((body.Wet ? Mathf.Clamp01(0.4f + body.Depth) : 0f) - cold) * (1f - Mathf.Exp(-dt * (body.Wet ? 5f : 0.3f)));
        float want = Mathf.Lerp(Calm, Tightest, Mathf.Clamp01(close * 0.8f + cold * 0.4f + weary * 0.5f + (dark ? 0.25f : 0f)));
        breaths += (want - breaths) * (1f - Mathf.Exp(-dt * 0.9f));
        breath = Mathf.Repeat(breath + breaths / 60f * dt, 1f);
        loud = Mathf.Clamp01(0.12f + 0.75f * close + 0.3f * weary + 0.3f * cold);
        draws += (close * DrawsIn - draws) * (1f - Mathf.Exp(-dt * 2f));
        float leads = body.rightFree > body.leftFree ? 1f : -1f;
        roll += (body.turned * Rolls * leads - roll) * (1f - Mathf.Exp(-dt * 2.5f));
        float goes = dt > 0f ? body.went / dt : 0f;
        scrapes = Mathf.Clamp01(goes) * Mathf.Max(body.turned, body.tall < CaveBody.Knees ? 1f : 0f);
    }

    public float Breathes => breath < 0.4f ? Mathf.Sin(breath / 0.4f * Mathf.PI * 0.5f) : Mathf.Cos((breath - 0.4f) / 0.6f * Mathf.PI * 0.5f);

    static float Ahead(CaveBody b, Vector3 look)
    {
        var flat = new Vector3(look.x, 0f, look.z);
        if (flat.sqrMagnitude < 1e-4f) return 0f;
        flat = flat.normalized;
        var side = new Vector3(flat.z, 0f, -flat.x);
        float most = 0f;
        b.Forget();
        for (int i = 1; i <= 2; i++)
        {
            var from = b.Chest;
            float open = b.skin.Free(from, flat, i * 0.8f);
            if (open < i * 0.8f - 0.05f && i > 1) break;
            var p = from + flat * Mathf.Max(0f, open - 0.05f);
            float wide = b.skin.Free(p, side, 0.8f) + b.skin.Free(p, new Vector3(-side.x, 0f, -side.z), 0.8f), high = b.skin.Free(p, Vector3.up, 1.2f) + b.skin.Free(p, Vector3.down, 1.4f);
            most = Mathf.Max(most, Mathf.Max(Mathf.Clamp01((1.1f - wide) / 0.75f), Mathf.Clamp01((1.7f - high) / 1.3f)));
        }
        b.Forget();
        return most;
    }
}
