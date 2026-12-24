using UnityEngine;

// The raft one builds first, as a plain rule (cut from Castaway, so that the page of the first ten minutes asks the same file): six logs, of which some lie in the frame already, laid from the outside in, then the mast, which finds no place before the last log is in. Where a log's place is in the frame's own metres, what the frame takes now, and when she is whole. Castaway keeps where things lie and draws them.
public sealed class RaftBuilding
{
    public const int Logs = 6, AtStart = 2;
    static readonly int[] FromOutside = { 0, 5, 1, 4, 2, 3 };

    public int LogsPlaced { get; private set; }
    public bool MastPlaced { get; private set; }

    public RaftBuilding(int laid = AtStart) => LogsPlaced = laid;

    public bool LogsAllIn => LogsPlaced >= Logs;
    public bool Whole => LogsAllIn && MastPlaced;

    public static float Across(int log, float thick) => (FromOutside[log] - (Logs - 1) * 0.5f) * thick;

    public static Vector3 SocketAt(float thick, float mastForward) => new Vector3(0f, thick * 0.5f, mastForward);

    public bool ShowsWhatIsMissing(bool carries, bool fromTheFirstLog, int laidAtFirst) => !Whole && (carries ? !LogsAllIn || fromTheFirstLog : fromTheFirstLog && LogsPlaced > laidAtFirst);

    public bool Takes(LooseKind kind) => kind == LooseKind.Log ? !LogsAllIn : kind == LooseKind.Mast && LogsAllIn;

    public bool Lay(LooseKind kind)
    {
        if (!Takes(kind)) return false;
        if (kind == LooseKind.Log) LogsPlaced++;
        else MastPlaced = true;
        return true;
    }

    public void Set(int logs, bool mast)
    {
        LogsPlaced = logs;
        MastPlaced = mast;
    }
}
