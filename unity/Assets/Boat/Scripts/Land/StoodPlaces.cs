using System.Collections.Generic;
using UnityEngine;

// Where the plants of one shape stand as the graphics card draws them many at a time: the places gathered for this eye, sent to the card only when they changed or outgrew what it holds, whether any of them is fading and, where their shade is cast, the box they stand in. An island's plants drawn many kinds in one call lie in a buffer those kinds share (PlantsTogetherShown holds it), sent and counted here all the same. Every stand (the beach's, the flora's, the islands', the forest's) draws from these.
public sealed class StoodPlaces
{
    static readonly int TreesId = Shader.PropertyToID("_Trees");
    const int PlaceBytes = 64;

    public static long DrawnBytes { get; private set; }
    public static long UploadedBytes { get; private set; }

    public readonly List<Matrix4x4> places;
    GraphicsBuffer buffer;

    public MaterialPropertyBlock Block { get; private set; }
    public bool Fades { get; private set; }
    public bool Known => buffer != null;
    public Bounds Box { get; private set; }

    public StoodPlaces(List<Matrix4x4> places = null) => this.places = places ?? new List<Matrix4x4>();

    public static StoodPlaces[] Many(int count)
    {
        var all = new StoodPlaces[count];
        for (int k = 0; k < count; k++) all[k] = new StoodPlaces();
        return all;
    }

    public static StoodPlaces[] Of(List<Matrix4x4>[] lists) => System.Array.ConvertAll(lists, places => new StoodPlaces(places));

    public bool Sent(bool changed, Mesh boxed = null, bool? fades = null)
    {
        if (buffer == null || buffer.count < places.Count)
        {
            buffer?.Release();
            buffer = new GraphicsBuffer(GraphicsBuffer.Target.Structured, Mathf.NextPowerOfTwo(places.Count), PlaceBytes);
            changed = true;
        }
        SentInto(buffer, 0, changed, fades ?? changed && TreeLevels.AnyFades(places));
        if (changed && boxed != null) Box = CutLeavesStood.Box(places, boxed);
        Block ??= new MaterialPropertyBlock();
        Block.SetBuffer(TreesId, buffer);
        return changed;
    }

    public void SentInto(GraphicsBuffer card, int from, bool changed, bool fades)
    {
        long bytes = places.Count * (long)PlaceBytes;
        DrawnBytes += bytes;
        if (!changed) return;
        card.SetData(places, 0, from, places.Count);
        Fades = fades;
        UploadedBytes += bytes;
    }

    public void Release()
    {
        buffer?.Release();
        buffer = null;
    }
}
