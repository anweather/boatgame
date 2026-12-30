// Every place's own list may be the first the game asks for (a scene that opens in one town): each is begun first in a copy of the code of its own, where a list that asks PlaceList back would find itself unmade.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Loader;
using NUnit.Framework;

public class PlacesBegunFirstTests
{
    sealed class OwnCopy : AssemblyLoadContext
    {
        readonly string folder = Path.GetDirectoryName(typeof(MadePlace).Assembly.Location);

        public OwnCopy() : base(true) { }

        protected override Assembly Load(AssemblyName name)
        {
            string file = Path.Combine(folder, name.Name + ".dll");
            return File.Exists(file) ? LoadFromAssemblyPath(file) : null;
        }
    }

    static IEnumerable<string> Lists() => typeof(MadePlace).Assembly.GetTypes()
        .Where(t => t.GetField("Places", BindingFlags.Public | BindingFlags.Static)?.FieldType == typeof(MadePlace[])).Select(t => t.FullName);

    [TestCaseSource(nameof(Lists))]
    public void APlacesListMayBeTheFirstOneBegun(string list)
    {
        var copy = new OwnCopy();
        var type = copy.LoadFromAssemblyPath(typeof(MadePlace).Assembly.Location).GetType(list, true);
        Assert.DoesNotThrow(() => RuntimeHelpers.RunClassConstructor(type.TypeHandle));
        copy.Unload();
    }
}
