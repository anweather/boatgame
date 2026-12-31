using System.Collections.Generic;
using UnityEngine;

// The castle island as it stands near by, to whoever lights it (#1823): what everything on it hangs from while it is laid (nothing before and after), where its lamps are on it, and how dark it is there, nought to one, by which its windows and lanterns glow.
public interface ICastleStanding
{
    Transform Root { get; }
    List<Vector3> Lamps { get; }
    void Darkens(float dark);
}
