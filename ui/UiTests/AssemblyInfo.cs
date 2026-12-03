// Fixtures run in parallel; each test owns its own browser, so there is no shared state.
[assembly: Parallelizable(ParallelScope.Fixtures)]
[assembly: LevelOfParallelism(3)]
