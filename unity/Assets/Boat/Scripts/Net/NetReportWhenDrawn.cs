using Unity.Netcode;
using UnityEngine;

// Writes this machine's report (NetReport, -net-report) once a frame's boats and players stand where that frame draws them, after every other LateUpdate: a boat run elsewhere is moved after Update, so a report written in Update set this frame's shared clock beside the last frame's raft, and after a stop of a second had her metres from where she was drawn (#1772).
[DefaultExecutionOrder(1000)]
public class NetReportWhenDrawn : MonoBehaviour
{
    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;

    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

    [System.NonSerialized] public string file;

    float next;
    double writtenHalf = double.NaN;

    void LateUpdate()
    {
        using var cost = Cost.Of("NetReportWhenDrawn.LateUpdate");
        var session = NetSession.Instance;
        var net = NetworkManager.Singleton;
        if (file == null || session == null || net == null) return;
        double half = System.Math.Floor(GameClock.Now * 2.0);
        if (GameClock.RealSeconds < next && !(GameClock.Multiplier > 1f && half != writtenHalf)) return;
        next = GameClock.RealSeconds + session.ReportsEvery;
        writtenHalf = half;
        NetReport.Write(file, net, theSky, theSea);
    }
}
