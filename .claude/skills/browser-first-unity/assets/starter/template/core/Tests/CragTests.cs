using System.Collections.Generic;
using __Game__.Rules;
using UnityEngine;
using Xunit;

// The rock one sees and the rock one stands on are the same rock, and its stair can be walked to the top.
public static class CragRun
{
    public static List<float> Numbers()
    {
        var said = new List<float>();
        var rock = Crag.Make(Places.Crag);
        foreach (var c in rock.shape.corners)
        {
            said.Add(c.x);
            said.Add(c.y);
            said.Add(c.z);
        }
        foreach (var c in rock.shape.colours) said.Add(c.r + c.g * 10f + c.b * 100f);
        foreach (int i in rock.shape.triangles) said.Add(i);
        return said;
    }
}

public class CragTests
{
    [Fact]
    public void What_is_seen_is_what_is_stood_on()
    {
        var rock = Crag.Make(Places.Crag);
        int flat = 0;
        for (int i = 0; i < rock.shape.triangles.Count; i += 3)
        {
            Vector3 a = rock.shape.corners[rock.shape.triangles[i]], b = rock.shape.corners[rock.shape.triangles[i + 1]], c = rock.shape.corners[rock.shape.triangles[i + 2]];
            if (Vector3.Cross(b - a, c - a).normalized.y < 0.999f) continue;
            var middle = (a + b + c) / 3f;
            Assert.Equal(middle.y, Crag.Height(rock, Places.Crag + middle), 3);
            flat++;
        }
        Assert.True(flat > 20);
    }

    [Fact]
    public void One_can_walk_up_it()
    {
        var rock = Crag.Make(Places.Crag);
        float far = Crag.Core + Crag.StairWide * 0.5f, turned = Crag.BeginsAt - 5f;
        var s = Walker.Make(Places.Crag + Shape.Way(turned) * far);
        for (int i = 0; i < 60 * 60 && s.at.y < Crag.Tall; i++)
        {
            var from = s.at - Places.Crag;
            var to = Shape.Way(Mathf.Atan2(from.x, from.z) * Mathf.Rad2Deg + 12f) * far - from;
            Walker.Step(s, new Vector2(to.x, to.z).normalized * 0.5f, false, at => Crag.Height(rock, at), 1f / 60f);
        }
        Assert.Equal(Crag.Tall, s.at.y, 3);
    }
}
