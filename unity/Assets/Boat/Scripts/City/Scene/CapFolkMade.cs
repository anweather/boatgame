using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The people of the town in the caps at one hour made off the main thread as plain shapes (CapFolkLaid), for CapFolkShown to draw: those who stand, sit and work in one lot, and each who walks (CapStroll) as so many steps of one stride; those who would come too near a film's eye left out.
public sealed class CapFolkMade
{
    public const int Phases = 12;

    public sealed class CapFolkWalker
    {
        public CapStroll stroll;
        public CapFolkLaid[] steps;
    }

    public readonly CapFolkLaid still;
    public readonly List<CapFolk> standing = new();
    public readonly List<(List<CapFolk> folk, CapFolkLaid laid)> parties = new();
    public readonly List<CapFolkWalker> walkers = new();

    public CapFolkMade(CapFolkLaid still, IEnumerable<CapFolk> standing, IEnumerable<CapFolkWalker> walkers)
    {
        this.still = still;
        this.standing.AddRange(standing);
        this.walkers.AddRange(walkers);
        Part();
    }

    public CapFolkMade(IEnumerable<CapFolk> folk, IReadOnlyList<Vector4> eyes = null)
    {
        foreach (var f in CapCompany.Gathered(folk.ToList(), CapLanding.Plan))
        {
            var stroll = CapStroll.Of(f, CapLanding.Plan);
            if (!CapFolkLaid.Clear(f, stroll, eyes)) continue;
            if (stroll == null) standing.Add(f);
            else walkers.Add(new CapFolkWalker { stroll = stroll, steps = new CapFolkLaid[Phases] });
        }
        LowWork.For(0, walkers.Count * Phases, i =>
        {
            var f = walkers[i / Phases].stroll.folk;
            int k = i % Phases;
            walkers[i / Phases].steps[k] = new CapFolkLaid(new[] { new CapFolk(Vector3.zero, 0f, f.pose, f.child, f.number) }, 2f * Mathf.PI * k / Phases);
        });
        still = new CapFolkLaid(standing, float.NaN);
        Part();
    }

    void Part()
    {
        var all = CapNights.PartiesOf(standing);
        var laid = new CapFolkLaid[all.Count];
        LowWork.For(0, laid.Length, i => laid[i] = new CapFolkLaid(all[i], float.NaN));
        for (int i = 0; i < laid.Length; i++) parties.Add((all[i], laid[i]));
    }
}
