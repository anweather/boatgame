// Things joined two by two into groups: Join says two are together, Of gives the one number all of a group share.
internal sealed class JoinedGroups
{
    readonly int[] parent;

    public JoinedGroups(int count)
    {
        parent = new int[count];
        for (int i = 0; i < count; i++) parent[i] = i;
    }

    public int Of(int i)
    {
        while (parent[i] != i) i = parent[i] = parent[parent[i]];
        return i;
    }

    public void Join(int i, int j) => parent[Of(i)] = Of(j);
}
