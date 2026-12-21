using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// A thing's first draw done off the screen a few renderers a frame (B529): each renderer under a root drawn once with
// every pass of its materials into a small target of its own, so its meshes and textures are sent to the graphics card
// and its shaders made ready before the camera first sees it; a great city's whole level, first drawn all at once as
// it came near, held the frame 90 ms on the card.
public static class FirstDraws
{
    public const int RenderersAFrame = 12;
    const int Side = 8;

    static RenderTexture target;
    static CommandBuffer commands;

    public sealed class Warming
    {
        readonly List<Renderer> renderers = new();
        int next;

        public int Drawn { get; private set; }
        public int Frames { get; private set; }
        public bool Done => next >= renderers.Count;

        public Warming(Transform under)
        {
            if (under == null) return;
            foreach (var r in under.GetComponentsInChildren<Renderer>(true))
                if (r is MeshRenderer && r.GetComponent<MeshFilter>() is { sharedMesh: not null }) renderers.Add(r);
        }

        public void Step(int most = RenderersAFrame)
        {
            if (Done) return;
            if (target == null)
            {
                target = new RenderTexture(Side, Side, 24, RenderTextureFormat.ARGBHalf) { name = "First draws", hideFlags = HideFlags.DontSave };
                target.Create();
            }
            commands ??= new CommandBuffer { name = "First draws" };
            commands.Clear();
            commands.SetRenderTarget(target);
            commands.ClearRenderTarget(true, true, Color.clear);
            int drawn = 0;
            while (next < renderers.Count && drawn < most)
            {
                var r = renderers[next++];
                if (r == null) continue;
                var materials = r.sharedMaterials;
                for (int m = 0; m < materials.Length; m++)
                {
                    var material = materials[m];
                    if (material == null) continue;
                    for (int p = 0; p < material.passCount; p++)
                        if (material.GetPassName(p) != "Meta") commands.DrawRenderer(r, material, m, p);
                }
                drawn++;
            }
            Graphics.ExecuteCommandBuffer(commands);
            Drawn += drawn;
            Frames++;
        }
    }
}
