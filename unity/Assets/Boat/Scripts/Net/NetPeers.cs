using Unity.Netcode;
using UnityEngine;

// The session face's numbers (R22, World/Peers): whether this machine plays together, hosts and how many are in the session, read from Netcode's NetworkManager and handed to the game before the first scene loads.
public sealed class NetPeers : IPeers
{
    static NetworkManager Net => NetworkManager.Singleton;

    public bool Together => Net != null && Net.IsListening;
    public bool Hosting => Net != null && Net.IsServer;
    public int Count => Net != null ? Net.ConnectedClientsIds.Count : 1;
    public void TakeBoatsBack() => NetDomains.TakeAllBack();
    public void TakeBoatBack(Transform boat) => NetDomains.TakeBack(boat);
    public void LetBoatsGo() => NetDomains.LetGo();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Fill() => Peers.Net = new NetPeers();
}
