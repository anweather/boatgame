using UnityEngine;

// An island whose walls are laid in layers, as its rock (CutCliffs), its pieces (CutChunks) and its far shape (CutFar) ask it: the solid, what the height map holds of it, its top, the tone of each layer, and where the rock is wanted fine. For the islands cut in two (brief 421) and the tilted islands (brief 441).
public interface ILayeredIsle
{
    float Half { get; }
    float Highest { get; }
    CliffLook Look { get; }
    float Rock(Vector3 p);
    float Rock(Vector3 p, float inside);
    float Ground(Vector2 p);
    float Ground(Vector2 p, float inside);
    float TopAt(Vector2 p);
    float Lumps(float x, float y, float z, int salt);
    float Tone(Vector3 p);
    float Soil(Vector3 p);
    float Shaded(Vector3 p);
    bool Bare(Vector2 p, float room);
    bool Walled(Vector2 p, float ground, float top);
    bool Fine(Vector3 middle, float round);
    bool Finer(Vector2 middle, float round);
}
