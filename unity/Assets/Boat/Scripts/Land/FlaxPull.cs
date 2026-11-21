using Unity.Netcode;

// A bundle pulled from a stand of flax (B09): the island, the stand and when; shared byte for byte and kept in a save.
[System.Serializable]
public struct FlaxPull : INetworkSerializeByMemcpy, System.IEquatable<FlaxPull>
{
    public long island;
    public int stand;
    public double at;

    public bool Equals(FlaxPull o) => island == o.island && stand == o.stand && at == o.at;
}
