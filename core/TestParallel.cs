// Every core test project's (Tests.props links it, T104): fixtures side by side, a fixture to a thread; a test that cannot share says so with [NonParallelizable] and why (docs/work/test-projects.md). A project whose fixtures share nothing sets BoatFixturesAtOnce (T107: the boats').
using NUnit.Framework;

[assembly: Parallelizable(ParallelScope.Fixtures)]
#if BOAT_FIXTURES_AT_ONCE
[assembly: LevelOfParallelism(4)]
#else
[assembly: LevelOfParallelism(1)]
#endif
