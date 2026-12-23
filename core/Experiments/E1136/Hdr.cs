// A Radiance .hdr picture read into linear colours (#1136), row by row from the top, for the measured skies.
using System;
using System.IO;
using UnityEngine;

public static class Hdr
{
    public static Vector3[] Read(string file, out int width, out int height)
    {
        var b = File.ReadAllBytes(file);
        int at = 0;
        string Line()
        {
            int from = at;
            while (b[at] != '\n') at++;
            return System.Text.Encoding.ASCII.GetString(b, from, at++ - from);
        }
        while (Line().Length > 0) { }
        var size = Line().Split(' ');
        if (size[0] != "-Y" || size[2] != "+X") throw new InvalidDataException($"{file}: rows laid as {string.Join(' ', size)}");
        height = int.Parse(size[1]);
        width = int.Parse(size[3]);
        var got = new Vector3[width * height];
        var row = new byte[width * 4];
        for (int y = 0; y < height; y++)
        {
            if (b[at] != 2 || b[at + 1] != 2 || (b[at + 2] << 8 | b[at + 3]) != width) throw new InvalidDataException($"{file}: a row not packed by channel");
            at += 4;
            for (int c = 0; c < 4; c++)
                for (int x = 0; x < width;)
                {
                    int n = b[at++];
                    if (n > 128)
                    {
                        byte v = b[at++];
                        for (n -= 128; n > 0; n--) row[c * width + x++] = v;
                    }
                    else
                        for (; n > 0; n--) row[c * width + x++] = b[at++];
                }
            for (int x = 0; x < width; x++)
            {
                int e = row[3 * width + x];
                float by = e == 0 ? 0f : (float)Math.Pow(2.0, e - 136);
                got[y * width + x] = new Vector3(row[x] * by, row[width + x] * by, row[2 * width + x] * by);
            }
        }
        return got;
    }
}
