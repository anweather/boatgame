// What a village's day was laid for: which day, how what it waits for stood then (a bridge drawn up), and the pace the weather goes by. A friend who joins, or a crew that sends a storm on, has another pace from then, and with it other showers: laid again, or two friends in one village see its people run in from two different rains until the next morning.
public readonly struct DayAsked
{
    readonly int day, stamp;
    readonly PaceSettings pace;

    public DayAsked(int day, int stamp, PaceSettings pace) => (this.day, this.stamp, this.pace) = (day, stamp, pace);

    public bool Is(int day, int stamp, PaceSettings pace) => this.day == day && this.stamp == stamp && this.pace.Equals(pace);
}
