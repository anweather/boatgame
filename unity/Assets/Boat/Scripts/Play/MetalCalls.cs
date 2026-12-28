using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using UnityEngine;
using UnityEngine.Rendering;

// The few calls of the Mac's driver the game makes by itself (DriverTextsFed, DriverTextsTaken), through Objective-C's own library: the device, a text compiled, a function of it with its numbers set, and an answer of the driver's stood in for. Only where Here says so; on any other machine nothing of it is called.
public static class MetalCalls
{
    const string ObjC = "/usr/lib/libobjc.A.dylib", Metal = "/System/Library/Frameworks/Metal.framework/Metal";
    const long Utf8 = 4;

    [DllImport(ObjC)] static extern IntPtr objc_getClass(string name);
    [DllImport(ObjC)] static extern IntPtr sel_registerName(string name);
    [DllImport(ObjC)] static extern IntPtr object_getClass(IntPtr of);
    [DllImport(ObjC)] static extern IntPtr class_getInstanceMethod(IntPtr of, IntPtr selector);
    [DllImport(ObjC)] static extern IntPtr method_setImplementation(IntPtr method, IntPtr with);
    [DllImport(ObjC)] static extern IntPtr objc_autoreleasePoolPush();
    [DllImport(ObjC)] static extern void objc_autoreleasePoolPop(IntPtr pool);
    [DllImport(ObjC, EntryPoint = "objc_msgSend")] static extern IntPtr Send(IntPtr to, IntPtr selector);
    [DllImport(ObjC, EntryPoint = "objc_msgSend")] static extern IntPtr Send(IntPtr to, IntPtr selector, IntPtr with);
    [DllImport(ObjC, EntryPoint = "objc_msgSend")] static extern IntPtr Send(IntPtr to, IntPtr selector, IntPtr with, IntPtr and);
    [DllImport(ObjC, EntryPoint = "objc_msgSend")] static extern IntPtr Send(IntPtr to, IntPtr selector, IntPtr with, IntPtr and, ref IntPtr error);
    [DllImport(ObjC, EntryPoint = "objc_msgSend")] static extern IntPtr SendBytes(IntPtr to, IntPtr selector, byte[] bytes, IntPtr length, IntPtr encoding);
    [DllImport(ObjC, EntryPoint = "objc_msgSend")] static extern void SendYes(IntPtr to, IntPtr selector, byte yes);
    [DllImport(ObjC, EntryPoint = "objc_msgSend")] static extern void SendNumber(IntPtr to, IntPtr selector, ref uint value, IntPtr type, IntPtr index);
    [DllImport(Metal)] static extern IntPtr MTLCreateSystemDefaultDevice();

    public static readonly ThreadLocal<bool> OwnThread = new();

    public static bool Here => Application.platform == RuntimePlatform.OSXPlayer && SystemInfo.graphicsDeviceType == GraphicsDeviceType.Metal;

    static IntPtr Named(string selector) => sel_registerName(selector);

    static IntPtr New(string kind) => Send(Send(objc_getClass(kind), Named("alloc")), Named("init"));

    public static IntPtr Device() => MTLCreateSystemDefaultDevice();

    public static void Release(IntPtr thing) => Send(thing, Named("release"));

    public static void ManyAtOnce(IntPtr device)
    {
        var selector = Named("setShouldMaximizeConcurrentCompilation:");
        if (class_getInstanceMethod(object_getClass(device), selector) != IntPtr.Zero) SendYes(device, selector, 1);
    }

    public static IDisposable Pool() => new Pooled(objc_autoreleasePoolPush());

    sealed class Pooled : IDisposable
    {
        readonly IntPtr pool;

        public Pooled(IntPtr pool) => this.pool = pool;

        public void Dispose() => objc_autoreleasePoolPop(pool);
    }

    static IntPtr Words(byte[] utf8) => SendBytes(Send(objc_getClass("NSString"), Named("alloc")), Named("initWithBytes:length:encoding:"), utf8, new IntPtr(utf8.Length), new IntPtr(Utf8));

    public static IntPtr Settings(DriverTexts of)
    {
        var settings = New("MTLCompileOptions");
        SendYes(settings, Named("setPreserveInvariance:"), (byte)(of.invariant ? 1 : 0));
        var macros = New("NSMutableDictionary");
        foreach (var m in of.macros)
        {
            var name = Words(Encoding.UTF8.GetBytes(m.Key));
            Send(macros, Named("setObject:forKey:"), Send(objc_getClass("NSNumber"), Named("numberWithInteger:"), new IntPtr(m.Value)), name);
            Release(name);
        }
        Send(settings, Named("setPreprocessorMacros:"), macros);
        Release(macros);
        return settings;
    }

    public static IntPtr Compiled(IntPtr device, byte[] text, IntPtr settings)
    {
        var words = Words(text);
        IntPtr error = IntPtr.Zero;
        var library = Send(device, Named("newLibraryWithSource:options:error:"), words, settings, ref error);
        Release(words);
        return library;
    }

    public static bool Function(IntPtr library, DriverFunction f)
    {
        var numbers = New("MTLFunctionConstantValues");
        foreach (var (index, type, value) in f.set)
        {
            uint held = value;
            SendNumber(numbers, Named("setConstantValue:type:atIndex:"), ref held, new IntPtr(type), new IntPtr(index));
        }
        var name = Words(Encoding.UTF8.GetBytes(f.name));
        IntPtr error = IntPtr.Zero;
        var made = Send(library, Named("newFunctionWithName:constantValues:error:"), name, numbers, ref error);
        if (made != IntPtr.Zero) Release(made);
        Release(name);
        Release(numbers);
        return made != IntPtr.Zero;
    }

    public static byte[] BytesOf(IntPtr words)
    {
        var data = Send(words, Named("dataUsingEncoding:"), new IntPtr(Utf8));
        var bytes = new byte[(long)Send(data, Named("length"))];
        if (bytes.Length > 0) Marshal.Copy(Send(data, Named("bytes")), bytes, 0, bytes.Length);
        return bytes;
    }

    public static string Told(IntPtr thing) => thing == IntPtr.Zero ? "" : Encoding.UTF8.GetString(BytesOf(Send(thing, Named("description"))));

    public static (bool invariant, List<KeyValuePair<string, int>> macros) ToldSettings(IntPtr settings)
    {
        var macros = new List<KeyValuePair<string, int>>();
        if (settings == IntPtr.Zero) return (false, macros);
        foreach (System.Text.RegularExpressions.Match m in System.Text.RegularExpressions.Regex.Matches(Told(Send(settings, Named("preprocessorMacros"))), @"""?(\w+)""? = (-?\d+);"))
            macros.Add(new KeyValuePair<string, int>(m.Groups[1].Value, int.Parse(m.Groups[2].Value)));
        macros.Sort((a, b) => string.CompareOrdinal(a.Key, b.Key));
        return (((long)Send(settings, Named("preserveInvariance")) & 1) != 0, macros);
    }

    public delegate IntPtr Made(IntPtr self, IntPtr selector, IntPtr first, IntPtr second, IntPtr error);

    public static Made InPlaceOf(IntPtr kind, string selector, Made stands)
    {
        var method = class_getInstanceMethod(kind, Named(selector));
        if (method == IntPtr.Zero) return null;
        return Marshal.GetDelegateForFunctionPointer<Made>(method_setImplementation(method, Marshal.GetFunctionPointerForDelegate(stands)));
    }

    public static IntPtr KindOf(IntPtr thing) => object_getClass(thing);
}
