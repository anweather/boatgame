// The way up to the plank walk on its page (brief 700): a flat stone at the water, and footholds hewn to and fro up the steep green shoulder to where the boards begin. Until the kit of steps (699) is there.
using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class ShoulderSteps
{
    const float Wide = 1.05f, Every = 0.4f;

    public readonly PlankPieces pieces = new() { stuff = PlankStuff.Stone, paint = new Color(0.5f, 0.47f, 0.42f), own = 0.5f };
    public readonly List<Vector3> way = new();
    public readonly Vector3 landing;
    readonly PlankLine line;
    readonly SeaCliff rock;

    public ShoulderSteps(PlankLine line, SeaCliff rock, PlankWalk walk, PlankFeet feet)
    {
        (this.line, this.rock) = (line, rock);
        float end = walk.Tread(0f), low = 0.75f, inner = OffAt(-8.6f, low);
        landing = line.Place(-8.6f, low, inner + 1.1f);
        feet.floors.Add(PlankFeet.Piece(line.Place(-10.4f, low, inner - 0.2f), line.Place(-6.9f, low, inner - 0.2f), line.Place(-6.9f, low, inner + 2.3f), line.Place(-10.4f, low, inner + 2.3f), true, true));
        Slab(-10.5f, -6.8f, low, inner - 1f, inner + 2.4f, 2.6f, 900);
        way.Add(landing);
        var nodes = new[] { new Vector2(-9.6f, low), new Vector2(-30f, 10.4f), new Vector2(-10.5f, 20f), new Vector2(-21f, 24.9f), new Vector2(0f, end) };
        int salt = 0;
        for (int k = 1; k < nodes.Length; k++)
        {
            Vector2 a = nodes[k - 1], b = nodes[k];
            int n = Mathf.RoundToInt(Mathf.Abs(b.x - a.x) / Every);
            float before = OffAt(a.x, a.y);
            for (int i = 0; i < n; i++)
            {
                float s0 = Mathf.Lerp(a.x, b.x, (float)i / n), s1 = Mathf.Lerp(a.x, b.x, (i + 1f) / n), y = Mathf.Lerp(a.y, b.y, (i + 1f) / n), m = (s0 + s1) * 0.5f, o = OffAt(m, y);
                if (k == nodes.Length - 1 && s1 > -4f) o = Mathf.Lerp(o, walk.Inner(0f), Mathf.Clamp01((s1 + 4f) / 3.6f));
                float from = Mathf.Min(s0, s1) - 0.03f, to = Mathf.Max(s0, s1) + 0.03f, oa = Mathf.Lerp(before, o, 0.5f), wide = i < 3 || i > n - 4 ? Wide + 0.5f : Wide;
                Slab(from, to, y, o - 0.7f, o + wide * (0.9f + 0.12f * Seeded.Unit(7, salt, 1)), 0.8f, salt++);
                feet.floors.Add(PlankFeet.Piece(line.Place(from, y, o + 0.12f), line.Place(to, y, o + 0.12f), line.Place(to, y, o + wide), line.Place(from, y, o + wide), true));
                way.Add(line.Place(m, y, o + 0.55f));
                before = o;
            }
        }
    }

    public float OffAt(float s, float y)
    {
        float sum = 0f;
        for (int k = -4; k <= 4; k++)
        {
            float most = -99f;
            for (float up = 0.1f; up < 1.9f; up += 0.3f) most = Mathf.Max(most, rock.Face(s + k * 0.3f, y + up) - 0.25f * up);
            sum += most;
        }
        return sum / 9f;
    }

    void Slab(float from, float to, float y, float inner, float outer, float deep, int salt)
    {
        float j(int n) => 0.07f * (Seeded.Unit(700, salt, n) - 0.5f);
        Vector3 q(float s, float up, float off) => line.Place(s, up, off);
        pieces.own = Seeded.Unit(700, salt, 20);
        float low = y - deep, foot = Mathf.Min(outer - 0.1f, rock.Face((from + to) * 0.5f, low) + 0.1f);
        pieces.Block(new[] { q(from, low, inner - 0.4f), q(to, low, inner - 0.4f), q(to, low, Mathf.Max(foot, inner - 0.2f)), q(from, low, Mathf.Max(foot, inner - 0.2f)) }, new[] { q(from, y, inner), q(to, y, inner), q(to + j(1), y - 0.012f, outer + j(2)), q(from + j(3), y - 0.02f, outer + j(4)) });
    }
}
