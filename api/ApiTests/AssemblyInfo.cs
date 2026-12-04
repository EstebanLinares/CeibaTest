// Fixtures run in parallel; every test creates and cleans up its own bookings.
[assembly: Parallelizable(ParallelScope.Fixtures)]
