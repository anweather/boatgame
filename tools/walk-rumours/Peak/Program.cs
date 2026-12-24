using System;
using System.IO;
using UnityEngine;

// Tells the far mountain's ground (the game's CloudPeakGround) as a square of heights for the page: whole metres, east then north from its south-west corner. Usage: peaktold <out.json> [metres a step] [steps a side].
public static class Program
{
    public static void Main(string[] args)
    {
        float step = args.Length > 1 ? float.Parse(args[1]) : 60f;
        int wide = args.Length > 2 ? int.Parse(args[2]) : 97;
        float half = (wide - 1) * step / 2f, top = 0f;
        var bytes = new byte[wide * wide * 2];
        for (int j = 0; j < wide; j++)
            for (int i = 0; i < wide; i++)
            {
                float h = CloudPeakGround.Natural(new Vector2(i * step - half, j * step - half));
                top = Mathf.Max(top, h);
                BitConverter.TryWriteBytes(bytes.AsSpan((j * wide + i) * 2), (short)Mathf.RoundToInt(h));
            }
        File.WriteAllText(args[0], $"{{\"step\":{step},\"wide\":{wide},\"heights\":\"{Convert.ToBase64String(bytes)}\"}}");
        Console.WriteLine($"peak: {top:0} m, {wide} by {wide} at {step:0} m");
    }
}
