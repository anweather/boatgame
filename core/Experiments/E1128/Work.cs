// The processor seconds this program has spent on all its threads: what an island's making costs the machine, whatever the cores share it.
public static class Work
{
    public static double Seconds() => System.Diagnostics.Process.GetCurrentProcess().TotalProcessorTime.TotalSeconds;
}
