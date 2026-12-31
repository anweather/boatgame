// What the game would hand over of what stands at one eye (#1766, #1770): the bench draws every far tree in its far form, the game a card of two triangles once a tree is past its own line (TreePictures, TreeLevels.OwnFar), and a kind's cards in one draw. The triangles and draws of each kind so, for the bench's words beside a picture.
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public sealed class Played
{
    const float PicturedFrom = 900f, Card = 2f;
    readonly Dictionary<string, float[]> byKind = new();
    readonly Dictionary<Stand, float> lines = new();
    readonly HashSet<(string, int)> drawn = new();

    float LineOf(Stand stand)
    {
        if (lines.TryGetValue(stand, out float known)) return known;
        bool pictured = stand.shadow && stand.levels.Count == 3 && stand.levels[2].to >= PicturedFrom && stand.levels[1].shape.Cut;
        return lines[stand] = pictured ? TreeLevels.OwnFar(stand.levels[1].shape.verts.Max(v => v.y)) : float.MaxValue;
    }

    public void Add(Stand stand, int level, float away, float tall)
    {
        string kind = stand.name.Split(' ')[0];
        if (!byKind.TryGetValue(kind, out var of)) byKind[kind] = of = new float[3];
        bool card = away > LineOf(stand) * tall;
        of[0] += card ? Card : stand.levels[level].shape.Tris;
        if (card) of[2]++;
        if (drawn.Add((stand.name, card ? 3 : level))) of[1]++;
    }

    public string Json() => "{" + string.Join(",", byKind.OrderByDescending(k => k.Value[0]).Select(k => $"\"{k.Key}\":[{k.Value[0]:0},{k.Value[1]:0},{k.Value[2]:0}]")) + "}";
}
