using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// The renderers whose shade is dropped while it is too small to be seen from where the eye is (#1647, ThinShade): only those that threw one when they were taken in, each put back as the eye comes near.
public sealed class ThinShades
{
    readonly List<(Renderer drawn, float thick, float longest)> all = new();
    readonly HashSet<Renderer> known = new();

    public void Take(IEnumerable<Renderer> some)
    {
        all.RemoveAll(s => s.drawn == null);
        known.RemoveWhere(r => r == null);
        foreach (var r in some)
        {
            if (r is not MeshRenderer || r.shadowCastingMode != ShadowCastingMode.On || !known.Add(r)) continue;
            var size = Vector3.Scale(r.localBounds.size, r.transform.lossyScale);
            all.Add((r, ThinShade.Thick(size), ThinShade.Longest(size)));
        }
    }

    public void Look(Vector3 eye)
    {
        bool low = Settings.LowDetail;
        foreach (var (r, thick, longest) in all)
        {
            if (r == null) continue;
            bool now = r.shadowCastingMode != ShadowCastingMode.Off, throws = ThinShade.Throws(thick, longest, StandIns.Seen((r.bounds.center - eye).magnitude, low), now);
            if (throws != now) r.shadowCastingMode = throws ? ShadowCastingMode.On : ShadowCastingMode.Off;
        }
    }
}
