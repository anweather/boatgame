using System.Collections.Generic;
using UnityEngine;

// A piece of indoor furniture as a kit offers it: its name and kind, its forms with their sizes and what each tells, where one stands, sits, kneels or lies to use it, and how much height it wants.
public enum KitUsePose { Stand, Sit, Kneel, Lie }

public readonly struct KitUse
{
    public readonly Vector3 at, from;
    public readonly float facing;
    public readonly KitUsePose pose;
    public readonly string piece;

    public KitUse(Vector3 at, Vector3 from, float facing, KitUsePose pose, string piece)
    {
        this.at = at;
        this.from = from;
        this.facing = facing;
        this.pose = pose;
        this.piece = piece;
    }
}

public sealed class IndoorPiece
{
    public readonly string name, kind, tells;
    public readonly KitUsePose pose;
    public readonly bool backed;
    public readonly float above;
    public readonly Vector3[] forms;
    public readonly string[] formTells;
    public readonly System.Action<KitRecipe, int> make;

    public IndoorPiece(string name, string kind, KitUsePose pose, bool backed, float above, Vector3[] forms, string[] formTells, System.Action<KitRecipe, int> make, string tells)
    {
        this.name = name;
        this.kind = kind;
        this.pose = pose;
        this.backed = backed;
        this.above = above;
        this.forms = forms;
        this.formTells = formTells;
        this.make = make;
        this.tells = tells;
    }

    public int Forms => forms.Length;

    readonly Dictionary<int, float> high = new();

    public float High(int form)
    {
        form = ((form % forms.Length) + forms.Length) % forms.Length;
        lock (high)
        {
            if (high.TryGetValue(form, out float h)) return h;
            BoneFurniture.Make(name, form).Footprint(out _, out var hi);
            return high[form] = hi.y;
        }
    }

    public float Clear(int form) => Mathf.Max(High(form), above);
}
