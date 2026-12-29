using System;
using System.Collections.Generic;

// What is wrong in a recipe, told with its lines, so that who wrote it can mend it.
public sealed class RecipeMistake : Exception
{
    public readonly IReadOnlyList<string> all;

    public RecipeMistake(string file, IReadOnlyList<string> all) : base($"{file}: " + string.Join("\n" + file + ": ", all)) => this.all = all;
}
