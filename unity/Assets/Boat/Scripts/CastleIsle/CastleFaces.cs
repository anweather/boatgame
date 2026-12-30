using System.Collections.Generic;

// What whoever shows the castle island asks of it (#1823): what is built on it by name, its waters, and what is firm to walk on and to walk into.
public interface ICastleBuilt
{
    IReadOnlyList<(string name, CastleShape shape)> Built { get; }
    IReadOnlyList<(string name, CastleShape shape)> Waters { get; }
    IEnumerable<CastleSolid> Solids();
}
