using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using Xunit;

// Runs every class whose name ends in Run and writes its numbers down, bit by bit, for tools/check.mjs to hold the page's own against.
public class Numbers
{
    [Fact]
    public void Every_run_says_its_numbers()
    {
        string to = Environment.GetEnvironmentVariable("NUMBERS_TO");
        foreach (var type in typeof(Numbers).Assembly.GetTypes().Where(t => t.Name.EndsWith("Run")))
        {
            var said = (List<float>)type.GetMethod("Numbers").Invoke(null, null);
            Assert.NotEmpty(said);
            if (to != null) File.WriteAllBytes(Path.Combine(to, type.Name + ".bin"), MemoryMarshal.AsBytes(new ReadOnlySpan<float>(said.ToArray())).ToArray());
        }
    }
}
