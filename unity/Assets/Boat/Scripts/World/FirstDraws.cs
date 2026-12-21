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

    public static string Globals()
    {
        var globals = new System.Text.StringBuilder();
        foreach (var k in Shader.enabledGlobalKeywords) globals.Append(k.name).Append(' ');
        return globals.ToString().TrimEnd();
    }

    public static double Ready(Material material, Mesh mesh, string[] on = null, string[] off = null)
    {
        if (material == null || mesh == null) return 0.0;
        Target();
        commands.Clear();
        commands.SetRenderTarget(target);
        commands.ClearRenderTarget(true, true, Color.clear);
        var was = new List<(GlobalKeyword key, bool enabled)>();
        foreach (var name in on ?? System.Array.Empty<string>()) Set(name, true, was);
        foreach (var name in off ?? System.Array.Empty<string>()) Set(name, false, was);
        for (int p = 0; p < material.passCount; p++)
            if (material.GetPassName(p) != "Meta") commands.DrawMesh(mesh, Matrix4x4.identity, material, 0, p);
        foreach (var (key, enabled) in was)
            if (enabled) commands.EnableKeyword(key);
            else commands.DisableKeyword(key);
        long from = GameClock.Ticks;
        Graphics.ExecuteCommandBuffer(commands);
        return (GameClock.Ticks - from) * 1000.0 / GameClock.TicksASecond;
    }

    static void Set(string name, bool enabled, List<(GlobalKeyword, bool)> was)
    {
        var key = GlobalKeyword.Create(name);
        was.Add((key, Shader.IsKeywordEnabled(key)));
        if (enabled) commands.EnableKeyword(key);
        else commands.DisableKeyword(key);
    }

    public static readonly (string[] on, string[] off)[] MainShadows =
    {
        (new[] { "_MAIN_LIGHT_SHADOWS_CASCADE", "_SHADOWS_SOFT" }, new[] { "_MAIN_LIGHT_SHADOWS" }),
        (new[] { "_MAIN_LIGHT_SHADOWS_CASCADE" }, new[] { "_MAIN_LIGHT_SHADOWS", "_SHADOWS_SOFT" }),
        (new[] { "_MAIN_LIGHT_SHADOWS", "_SHADOWS_SOFT" }, new[] { "_MAIN_LIGHT_SHADOWS_CASCADE" }),
        (new[] { "_MAIN_LIGHT_SHADOWS" }, new[] { "_MAIN_LIGHT_SHADOWS_CASCADE", "_SHADOWS_SOFT" }),
    };

    static void Target()
    {
        if (target == null)
        {
            target = new RenderTexture(Side, Side, 24, RenderTextureFormat.ARGBHalf) { name = "First draws", hideFlags = HideFlags.DontSave };
            target.Create();
        }
        commands ??= new CommandBuffer { name = "First draws" };
    }

    public sealed class Warming
    {
        readonly List<Renderer> renderers = new();
        int next;

        public int Drawn { get; private set; }
        public double SlowestMs { get; private set; }
        public string Slowest { get; private set; } = "";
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
            Target();
            commands.Clear();
            commands.SetRenderTarget(target);
            commands.ClearRenderTarget(true, true, Color.clear);
            int drawn = 0;
            var names = new System.Text.StringBuilder();
            while (next < renderers.Count && drawn < most)
            {
                var r = renderers[next++];
                if (r == null) continue;
                var materials = r.sharedMaterials;
                for (int m = 0; m < materials.Length; m++)
                {
                    var material = materials[m];
                    if (material == null) continue;
                    names.Append(material.shader.name).Append(' ').Append(material.name).Append(" [").Append(string.Join(" ", material.shaderKeywords)).Append("]; ");
                    for (int p = 0; p < material.passCount; p++)
                        if (material.GetPassName(p) != "Meta") commands.DrawRenderer(r, material, m, p);
                }
                drawn++;
            }
            long from = GameClock.Ticks;
            Graphics.ExecuteCommandBuffer(commands);
            double ms = (GameClock.Ticks - from) * 1000.0 / GameClock.TicksASecond;
            if (ms > SlowestMs)
            {
                SlowestMs = ms;
                Slowest = names.Append(" globals [").Append(Globals()).Append(']').ToString();
            }
            Drawn += drawn;
            Frames++;
        }
    }
}
