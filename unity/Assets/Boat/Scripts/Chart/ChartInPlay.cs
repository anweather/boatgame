using System;
using System.Collections.Generic;
using UnityEngine;

// The crew's chart as this machine has it, for whoever may know of a chart and not of the player who holds it (#1569): the chart now (Now; a load or the host's word makes it another), and who holds one up before their eyes and where they stand (Held), both filled by the crew's chart in play; and the marks handed in to be drawn on it in red (Asked), another list whenever they are others, read by the sheet. With nobody to fill it there is none.
public sealed class ChartInPlay
{
    public static readonly ChartInPlay Here = new();

    public Func<Chart> Now;
    public Func<IEnumerable<(int who, Vector3 feet)>> Held;
    public IReadOnlyList<AskedMark> Asked;
}
