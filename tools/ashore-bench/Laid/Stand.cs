// One kind of thing standing on the island for the bench to draw: its shapes from near to far, each to its distance, its tint, how the ground's shade falls on its foot, whether it casts a shadow, and where each stands.
using System.Collections.Generic;
using UnityEngine;

public enum StandBy { Other, Palms, Forest, Plants, Flora, Own }

public sealed class Stand
{
    public const int OwnSheet = 9;

    public string name;
    public readonly List<(ForestShapes.Shape shape, float to)> levels = new();
    public Vector4 tint = FloraPalette.ShaderTint(null);
    public float undersides, foot = 0.35f;
    public Vector3? near;
    public int? eye;
    public bool leafed, shadow, alike, barked;
    public StandBy by;
    public int trunk, more;
    public (float lets, float wax, bool twoFaced) leaves;
    public Vector4? palm;
    public readonly List<Matrix4x4> places = new();

    public Stand(string name, params (ForestShapes.Shape shape, float to)[] levels)
    {
        this.name = name;
        this.levels.AddRange(levels);
    }
}
