using System;
using System.IO;
using System.Runtime.InteropServices;

// Runs the thousand steps in .NET and writes every number's four bytes. Usage: same <out.bin>
File.WriteAllBytes(args[0], MemoryMarshal.AsBytes(new ReadOnlySpan<float>(Thousand.All().ToArray())).ToArray());
