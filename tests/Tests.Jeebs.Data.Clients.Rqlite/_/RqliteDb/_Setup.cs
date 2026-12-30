// Jeebs: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Jeebs.Config.Db;
using Jeebs.Data.Map;
using Jeebs.Data.Repository;
using Jeebs.Logging;
using Jeebs.Testing.Databases;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Rqlite.Client;
using Wrap.Json;

namespace Jeebs.Data.Clients.Rqlite.RqliteDb_Tests;

/// <summary>
/// Uses a real server, set up as the package's README says - #803. A server has only one database, so these tests
/// share a table, and the collection stops them running at the same time.
/// </summary>
[Collection(nameof(RqliteDb_Setup))]
public abstract class RqliteDb_Setup(RqliteServer server) : DataSetup
{
	protected override async Task<(IDb db, IRepository<Book, BookId> books)> SetupAsync()
	{
		var name = Rnd.Str;
		var services = new ServiceCollection();
		_ = services.AddLogging();
		_ = services.AddSingleton<IConfiguration>(new ConfigurationBuilder()
			.AddInMemoryCollection([new($"Rqlite:Clients:{name}:BaseAddress", await server.GetAddressAsync())])
			.Build()
		);
		_ = services.AddRqlite();

		var factory = services.BuildServiceProvider().GetRequiredService<IRqliteClientFactory>();
		var config = Options.Create(new DbConfig
		{
			Connections = new() { [name] = new() { ConnectionString = name } }
		});

		var db = new TestDb(factory, new RqliteDbClient(), config, Substitute.For<ILog>(), name);
		_ = (await db.ExecuteAsync("DROP TABLE IF EXISTS books", null)).Unwrap();
		_ = (await db.ExecuteAsync(
			"CREATE TABLE books (" +
			"book_id INTEGER PRIMARY KEY, book_version INTEGER NOT NULL DEFAULT 0, " +
			"book_title TEXT NOT NULL, book_pages INTEGER NOT NULL)",
			null
		)).Unwrap();

		return (db, new BookRepository(db, Substitute.For<ILog<BookRepository>>()));
	}

	public sealed class TestDb : RqliteDb
	{
		public TestDb(
			IRqliteClientFactory factory, IDbClient client, IOptions<DbConfig> config, ILog log, string name
		) : base(factory, client, config, log, name)
		{
			// a copy, because every factory shares the default options, which are read-only once used
			factory.JsonOptions = new(factory.JsonOptions);
			factory.JsonOptions.Converters.AddWrapConverters();
			Map<Book>.To<BookTable>();
		}
	}

	public sealed class BookRepository(TestDb db, ILog<BookRepository> log) : Repository<Book, BookId>(db, log);
}
