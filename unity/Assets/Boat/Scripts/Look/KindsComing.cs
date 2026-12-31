// An island's kinds of plants as each first comes into the picture (brief 638): one new kind a picture, with all its forms, for a first drawing makes a buffer, a material and a shader's form ready, and all kinds at once held a picture for a tenth of a second. A kind that has been drawn never waits again, so that nothing is missed as one form goes over to another.
public sealed class KindsComing
{
    const int Nobody = -1;

    int fresh = Nobody;
    bool allAtOnce;

    public void Begins(bool allAtOnce) => (fresh, this.allAtOnce) = (Nobody, allAtOnce);

    public bool May(int kind, bool known)
    {
        if (allAtOnce || known || fresh == kind) return true;
        if (fresh != Nobody) return false;
        fresh = kind;
        return true;
    }
}
