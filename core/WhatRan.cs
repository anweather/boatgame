// Every core test project's (Tests.props links it, #625): with BOAT_WHAT_RAN=<file> set, the names of the types whose methods this process ran are written there as it ends, from the runtime's own word on each method it compiled or put into another, so tools/check/slow.mjs knows which files a long class's answer hangs on; without it nothing listens.
using System;
using System.Collections.Generic;
using System.Diagnostics.Tracing;
using System.IO;
using System.Linq;
using System.Runtime;
using System.Runtime.CompilerServices;
using System.Threading;
using NUnit.Framework;

[SetUpFixture]
public class WhatRan
{
    static Listener listening;

    [ModuleInitializer]
    internal static void Begin()
    {
        if (!string.IsNullOrEmpty(Environment.GetEnvironmentVariable("BOAT_WHAT_RAN"))) listening = new Listener();
    }

    public static string TypeOf(string methodNamespace)
    {
        var top = methodNamespace.Split('+', '`', '[')[0];
        return top.Substring(top.LastIndexOf('.') + 1);
    }

    [OneTimeTearDown]
    public void Write()
    {
        if (listening == null) return;
        listening.Settle();
        File.WriteAllText(Environment.GetEnvironmentVariable("BOAT_WHAT_RAN"), listening.Told());
    }

    sealed class Listener : EventListener
    {
        const EventKeywords Jit = (EventKeywords)0x10, Inlining = (EventKeywords)0x1000;

        readonly HashSet<string> types = new();
        long before, compiled, loads, heard;

        protected override void OnEventSourceCreated(EventSource source)
        {
            if (source.Name == "Microsoft-Windows-DotNETRuntime") Hear(source);
        }

        void Hear(EventSource source)
        {
            EnableEvents(source, EventLevel.Verbose, Jit | Inlining);
            before = JitInfo.GetCompiledMethodCount();
        }

        protected override void OnEventWritten(EventWrittenEventArgs e)
        {
            Interlocked.Increment(ref heard);
            bool load = e.EventName != null && e.EventName.StartsWith("MethodLoadVerbose"), inlined = e.EventName == "MethodJitInliningSucceeded";
            if (!load && !inlined) return;
            if (load) Interlocked.Increment(ref loads);
            int at = e.PayloadNames.IndexOf(load ? "MethodNamespace" : "InlineeNamespace");
            if (at < 0 || e.Payload[at] is not string name) return;
            lock (types) types.Add(TypeOf(name));
        }

        public void Settle()
        {
            compiled = JitInfo.GetCompiledMethodCount() - before;
            long was = -1;
            for (int looks = 0; looks < 20 && was != Interlocked.Read(ref heard); looks++)
            {
                was = Interlocked.Read(ref heard);
                Thread.Sleep(300);
            }
        }

        public string Told()
        {
            lock (types)
                return $"compiled {compiled}, heard {Interlocked.Read(ref loads)}\n" + string.Join("\n", types.OrderBy(t => t, StringComparer.Ordinal)) + "\n";
        }
    }
}
