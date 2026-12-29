using System.Collections.Generic;

// The island an ask sends a crew to as its token shows it (#1568, SendsOut.Shows): which way it lies from home, its shore as the crew's chart has it (none when the chart has not got it), and its name if somebody has told them it.
public sealed class TokenPlace
{
    public readonly float bearing;
    public readonly List<CoastStroke> outline;
    public readonly string name;

    public TokenPlace(float bearing, List<CoastStroke> outline, string name)
    {
        this.bearing = bearing;
        this.outline = outline;
        this.name = name;
    }
}
