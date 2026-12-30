using System.Collections.Generic;

// The island an ask sends a crew to as its token shows it (#1568, SendsOut.Shows): which way it lies from home, its shore as the crew's chart has it (none when the chart has not got it), its name if somebody has told them it, and the sign it shows over the sea, when the ask is a question about that.
public sealed class TokenPlace
{
    public readonly float bearing;
    public readonly List<CoastStroke> outline;
    public readonly string name;
    public readonly ShoreSign sign;

    public string Drawn
    {
        get
        {
            var drawn = new System.Text.StringBuilder(name);
            if (outline == null) return drawn.Append("bird").ToString();
            foreach (var s in outline) drawn.Append(s.known >= Charted.Aloft ? '1' : '0');
            return drawn.ToString();
        }
    }

    public TokenPlace(float bearing, List<CoastStroke> outline, string name, ShoreSign sign)
    {
        this.sign = sign;
        this.bearing = bearing;
        this.outline = outline;
        this.name = name;
    }
}
