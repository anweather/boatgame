// The Editor's NUnit (Unity's own, 3.5) has no NonParallelizable, which the core's test projects read (T104: a fixture that cannot run beside another): a stand-in, here only, so the same test files build in both; the Editor's runner runs a test at a time anyway.
namespace NUnit.Framework
{
    [System.AttributeUsage(System.AttributeTargets.Class | System.AttributeTargets.Method | System.AttributeTargets.Assembly, AllowMultiple = false, Inherited = false)]
    public sealed class NonParallelizableAttribute : System.Attribute
    {
    }
}
