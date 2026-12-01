using EuroBridge.Gateway.Repository.IntegrationTests;

// One PostgreSQL container for all tests. Tests run one at a time because the outbox tests claim every pending row.
[assembly: AssemblyFixture(typeof(PostgresFixture))]
[assembly: CollectionBehavior(DisableTestParallelization = true)]
