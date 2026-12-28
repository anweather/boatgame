// A chafed line as the save keeps it (in the world's module, as FreakWaves.Met is, so the save names it) and the keeper shares it (B512, D23): the boat by her name, the mast its sheet works, how far it is worn through (1 frayed), whether it has parted and how many knots it holds.
[System.Serializable]
public struct ChafeSaved
{
    public string boat;
    public int mast;
    public float chafe;
    public bool parted;
    public int knots;
}
