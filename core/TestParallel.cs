// Every core test project's (Tests.props links it, T104): fixtures side by side, a fixture to a thread; a test that cannot share says so with [NonParallelizable] and why (docs/work/test-projects.md).
using NUnit.Framework;

[assembly: Parallelizable(ParallelScope.Fixtures)]
[assembly: LevelOfParallelism(1)]
