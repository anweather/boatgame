// A boat's keepings as they travel (#1407): BoatKeepings and whether her runner has written them yet, copied as plain memory.
using Unity.Netcode;

public struct NetKeepings : INetworkSerializeByMemcpy, System.IEquatable<NetKeepings>
{
    public BoatKeepings kept;
    public bool written;

    public bool Equals(NetKeepings o) => written == o.written && kept.Equals(o.kept);
}
