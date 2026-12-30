// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Jeebs.Config.Db;
using Jeebs.Config.WordPress;
using Jeebs.Data.Adapters.Dapper;
using Jeebs.Data.Adapters.Dapper.TypeHandlers;
using Jeebs.Data.Common;
using Jeebs.Data.Map;
using Jeebs.Logging;
using Jeebs.WordPress.Entities;
using Jeebs.WordPress.Enums;
using Jeebs.WordPress.TypeHandlers;
using Microsoft.Extensions.Options;
using MySqlConnector;

namespace Jeebs.WordPress;

/// <inheritdoc cref="IWpDb"/>
/// <remarks>
/// Each WordPress instance creates its own (AddWordPressInstance registers the instance as scoped).
/// </remarks>
/// <typeparam name="TC">WpCommentEntity.</typeparam>
/// <typeparam name="TCm">WpCommentMetaEntity.</typeparam>
/// <typeparam name="TL">WpLinkEntity.</typeparam>
/// <typeparam name="TO">WpOptionEntity.</typeparam>
/// <typeparam name="TP">WpPostEntity.</typeparam>
/// <typeparam name="TPm">WpPostMetaEntity.</typeparam>
/// <typeparam name="TT">WpTermEntity.</typeparam>
/// <typeparam name="TTm">WpTermMetaEntity.</typeparam>
/// <typeparam name="TTr">WpTermRelationshipEntity.</typeparam>
/// <typeparam name="TTt">WpTermTaxonomyEntity.</typeparam>
/// <typeparam name="TU">WpUserEntity.</typeparam>
/// <typeparam name="TUm">WpUserMetaEntity.</typeparam>
public sealed class WpDb<TC, TCm, TL, TO, TP, TPm, TT, TTm, TTr, TTt, TU, TUm> : Db, IWpDb
	where TC : WpCommentEntity
	where TCm : WpCommentMetaEntity
	where TL : WpLinkEntity
	where TO : WpOptionEntity
	where TP : WpPostEntity
	where TPm : WpPostMetaEntity
	where TT : WpTermEntity
	where TTm : WpTermMetaEntity
	where TTr : WpTermRelationshipEntity
	where TTt : WpTermTaxonomyEntity
	where TU : WpUserEntity
	where TUm : WpUserMetaEntity
{
	/// <inheritdoc/>
	public WpConfig WpConfig { get; private init; }

	/// <inheritdoc/>
	public IWpDbQuery Query { get; private init; }

	/// <inheritdoc/>
	public IWpDbSchema Schema { get; private init; }

	/// <summary>
	/// Build the schema, map entity types to tables and add WordPress type handlers.
	/// </summary>
	/// <param name="client">Database client.</param>
	/// <param name="dbConfig">Database configuration.</param>
	/// <param name="wpConfig">WordPress configuration.</param>
	/// <param name="log">ILog.</param>
	public WpDb(IDbClient client, IOptions<DbConfig> dbConfig, IOptions<WpConfig> wpConfig, ILog log) :
		base(client, GetConfig(dbConfig.Value, wpConfig.Value.Db), log)
	{
		// Log WordPress config
		WpConfig = wpConfig.Value;
		log.Vrb("WordPress Config: {@WpConfig}", WpConfig);

		// Create query object
		Query = new WpDbQuery(this, log.ForContext<IWpDbQuery>());

		// Create schema
		Schema = new WpDbSchema(WpConfig.TablePrefix);

		// Map entities to tables
		_ = Map<TC>.To(Schema.Comments);
		_ = Map<TCm>.To(Schema.CommentsMeta);
		_ = Map<TL>.To(Schema.Links);
		_ = Map<TO>.To(Schema.Options);
		_ = Map<TP>.To(Schema.Posts);
		_ = Map<TPm>.To(Schema.PostsMeta);
		_ = Map<TT>.To(Schema.Terms);
		_ = Map<TTm>.To(Schema.TermsMeta);
		_ = Map<TTr>.To(Schema.TermRelationships);
		_ = Map<TTt>.To(Schema.TermTaxonomies);
		_ = Map<TU>.To(Schema.Users);
		_ = Map<TUm>.To(Schema.UsersMeta);

		// Add type handlers - without resetting them first, because Dapper's handlers are global and that would
		// delete the ones other databases in the app have added - #647
		client.TypeMap(m =>
		{
			// Not WpPostId, as other databases add a handler for every ID type, and then these would be skipped - #783
			if (!m.HasTypeHandler<PostStatus>())
			{
				m.AddTypeHandler(new BooleanTypeHandler());
				m.AddTypeHandler(new CommentTypeTypeHandler());
				m.AddTypeHandler(new MimeTypeTypeHandler());
				m.AddTypeHandler(new PostStatusTypeHandler());
				m.AddTypeHandler(new PostTypeTypeHandler());
				m.AddTypeHandler(new TaxonomyTypeHandler());
				m.AddIdTypeHandlers();
			}
		});
	}

	/// <summary>
	/// Get the connection, set to read a zero date (<c>0000-00-00 00:00:00</c>, which WordPress can leave on a draft)
	/// as <see cref="System.DateTime.MinValue"/>, because otherwise the whole query fails - #796.
	/// </summary>
	/// <param name="config">Database configuration.</param>
	/// <param name="name">Connection name.</param>
	private static DbConnectionConfig GetConfig(DbConfig config, string name)
	{
		var connection = config.GetConnection(name).Unwrap();
		var builder = new MySqlConnectionStringBuilder(connection.ConnectionString)
		{
			AllowZeroDateTime = false, // reading a zero date still fails if both are on
			ConvertZeroDateTime = true
		};
		return connection with { ConnectionString = builder.ConnectionString };
	}
}
