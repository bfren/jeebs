// Jeebs: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Jeebs.Config.Db;
using Jeebs.Data.Adapters.Dapper;
using Jeebs.Data.Map;
using Jeebs.Data.Repository;
using Jeebs.Logging;
using Jeebs.Testing.Databases;

namespace Jeebs.Data.Clients.SqlServer.SqlServerDb_Tests;

/// <summary>
/// Uses a real server, because comparing the SQL text can't show whether the database accepts it - #803.
/// </summary>
public abstract class SqlServerDb_Setup(MsSqlServer server) : DataSetup
{
	protected override async Task<(IDb db, IRepository<Book, BookId> books)> SetupAsync()
	{
		var config = new DbConnectionConfig { ConnectionString = await server.CreateDatabaseAsync() };
		var client = new SqlServerDbClient(DapperAdapter.DefaultInstance);
		client.TypeMap(m => m.AddIdTypeHandlers());

		var db = new TestDb(client, config, Substitute.For<ILog>());
		_ = (await db.ExecuteAsync(
			"CREATE TABLE books (" +
			"book_id BIGINT IDENTITY(1,1) PRIMARY KEY, book_version BIGINT NOT NULL DEFAULT 0, " +
			"book_title NVARCHAR(100) NOT NULL, book_pages INT NOT NULL)",
			null
		)).Unwrap();

		return (db, new BookRepository(db, Substitute.For<ILog<BookRepository>>()));
	}

	public sealed class TestDb : Common.Db
	{
		public TestDb(Common.IDbClient client, DbConnectionConfig config, ILog log) : base(client, config, log) =>
			Map<Book>.To<BookTable>();
	}

	public sealed class BookRepository(TestDb db, ILog<BookRepository> log) :
		Common.Repository<Book, BookId>(db, log);
}
