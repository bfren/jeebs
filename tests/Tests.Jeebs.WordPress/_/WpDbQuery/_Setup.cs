// Jeebs: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Dapper;
using Jeebs.Config.Db;
using Jeebs.Config.WordPress;
using Jeebs.Logging;
using Jeebs.Testing.Databases;
using Jeebs.WordPress.Entities;
using Jeebs.WordPress.Entities.Ids;
using Jeebs.WordPress.Functions;
using Microsoft.Extensions.Options;
using MySqlConnector;

namespace Jeebs.WordPress.WpDbQuery_Tests;

/// <summary>
/// Uses a real MySQL server, because the password filter depends on how MySQL compares text - #794.
/// </summary>
public abstract class WpDbQuery_Setup(MySqlServer server)
{
	protected const string SpeakerKey = "speaker";

	protected const string FileKey = "file";

	protected static readonly DateTime PublishedOn =
		new(2026, 1, 2, 3, 4, 5);

	/// <summary>
	/// Copied from wp-admin/includes/schema.php, with the collation WordPress chooses on MySQL 5.6 and later.
	/// WordPress also turns off the SQL modes that reject its default dates.
	/// </summary>
	private const string CreateTables = """
		SET SESSION sql_mode = '';
		CREATE TABLE wp_postmeta (
			meta_id bigint(20) unsigned NOT NULL auto_increment,
			post_id bigint(20) unsigned NOT NULL default '0',
			meta_key varchar(255) default NULL,
			meta_value longtext,
			PRIMARY KEY  (meta_id),
			KEY post_id (post_id),
			KEY meta_key (meta_key(191))
		) DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_520_ci;
		CREATE TABLE wp_posts (
			ID bigint(20) unsigned NOT NULL auto_increment,
			post_author bigint(20) unsigned NOT NULL default '0',
			post_date datetime NOT NULL default '0000-00-00 00:00:00',
			post_date_gmt datetime NOT NULL default '0000-00-00 00:00:00',
			post_content longtext NOT NULL,
			post_title text NOT NULL,
			post_excerpt text NOT NULL,
			post_status varchar(20) NOT NULL default 'publish',
			comment_status varchar(20) NOT NULL default 'open',
			ping_status varchar(20) NOT NULL default 'open',
			post_password varchar(255) NOT NULL default '',
			post_name varchar(200) NOT NULL default '',
			to_ping text NOT NULL,
			pinged text NOT NULL,
			post_modified datetime NOT NULL default '0000-00-00 00:00:00',
			post_modified_gmt datetime NOT NULL default '0000-00-00 00:00:00',
			post_content_filtered longtext NOT NULL,
			post_parent bigint(20) unsigned NOT NULL default '0',
			guid varchar(255) NOT NULL default '',
			menu_order int(11) NOT NULL default '0',
			post_type varchar(20) NOT NULL default 'post',
			post_mime_type varchar(100) NOT NULL default '',
			comment_count bigint(20) NOT NULL default '0',
			PRIMARY KEY  (ID),
			KEY post_name (post_name(191)),
			KEY type_status_date (post_type,post_status,post_date,ID),
			KEY post_parent (post_parent),
			KEY post_author (post_author),
			KEY type_status_author (post_type,post_status,post_author)
		) DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_520_ci;
		""";

	protected sealed record class Ids(
		WpPostId Published,
		WpPostId Draft,
		WpPostId Protected,
		WpPostId ProtectedWithSpaces,
		WpPostId Attachment,
		WpPostId ProtectedAttachment,
		WpPostId Revision,
		WpPostId ProtectedRevision
	);

	/// <summary>
	/// Create the tables and one post of each kind. Each has its title as its 'speaker' custom field, and the
	/// published and protected posts have an attachment as their 'file' custom field. The draft and the published
	/// post's attachment have a zero GMT date, as WordPress can leave on a draft - #796.
	/// </summary>
	/// <param name="settings">Added to the end of the connection string.</param>
	protected async Task<(IWpDb db, Ids ids)> SetupAsync(string settings = "")
	{
		var connectionString = await server.CreateDatabaseAsync();
		await using var connection = new MySqlConnection(connectionString);
		await connection.OpenAsync();
		_ = await connection.ExecuteAsync(CreateTables);

		async Task AddMetaAsync(WpPostId id, string key, string value) =>
			_ = await connection.ExecuteAsync(
				"INSERT INTO wp_postmeta (post_id, meta_key, meta_value) VALUES (@id, @key, @value)",
				new { id = id.Value, key, value }
			);

		async Task<WpPostId> AddPostAsync(
			string title, string type, string status, string password = "", WpPostId? parent = null
		)
		{
			var id = WpPostId.Wrap(await connection.ExecuteScalarAsync<ulong>(
				"INSERT INTO wp_posts " +
				"(post_title, post_type, post_status, post_password, post_parent, post_date, post_date_gmt, " +
				"post_modified, post_modified_gmt, post_content, post_excerpt, " +
				"to_ping, pinged, post_content_filtered) " +
				"VALUES (@title, @type, @status, @password, @parent, @date, @date, @date, @date, '', '', '', '', ''); " +
				"SELECT LAST_INSERT_ID();",
				new { title, type, status, password, parent = parent?.Value ?? 0, date = PublishedOn }
			));
			await AddMetaAsync(id, SpeakerKey, title);
			return id;
		}

		var published = await AddPostAsync("published", "post", "publish");
		var draft = await AddPostAsync("draft", "post", "draft");
		var withPassword = await AddPostAsync("protected", "post", "publish", "secret");
		var withSpaces = await AddPostAsync("spaces", "post", "publish", "  ");
		var ids = new Ids(
			published,
			draft,
			withPassword,
			withSpaces,
			await AddPostAsync("attachment", "attachment", "inherit", parent: published),
			await AddPostAsync("protected attachment", "attachment", "inherit", "secret", withPassword),
			await AddPostAsync("revision", "revision", "inherit", parent: published),
			await AddPostAsync("protected revision", "revision", "inherit", parent: withPassword)
		);

		_ = await connection.ExecuteAsync(
			"UPDATE wp_posts SET post_date_gmt = '0000-00-00 00:00:00' WHERE ID IN (@draft, @attachment)",
			new { draft = ids.Draft.Value, attachment = ids.Attachment.Value }
		);

		await AddMetaAsync(ids.Attachment, Constants.Attachment, "2026/01/open.pdf");
		await AddMetaAsync(ids.ProtectedAttachment, Constants.Attachment, "2026/01/secret.pdf");
		await AddMetaAsync(ids.Published, FileKey, ids.Attachment.Value.ToString());
		await AddMetaAsync(ids.Protected, FileKey, ids.ProtectedAttachment.Value.ToString());

		var name = Rnd.Str;
		var dbConfig = Options.Create(new DbConfig
		{
			Default = name,
			Connections = new() { [name] = new() { ConnectionString = $"{connectionString};{settings}" } }
		});
		var wpConfig = new WpConfig { Db = name, TablePrefix = "wp_" };

		var client = DbF.CreateClient();
		var db = new WpDb<Comment, CommentMeta, Link, Opt, Post, PostMeta, Term, TermMeta,
			TermRelationship, TermTaxonomy, User, UserMeta>(
			client, dbConfig, wpConfig, Substitute.For<ILog>()
		);

		// Dapper's handlers are global, and WpDb skips these if Constructor_Tests has added the others with a fake client
		client.TypeMap(m => m.AddIdTypeHandlers());

		return (db, ids);
	}

	public sealed record class Comment : WpCommentEntity;
	public sealed record class CommentMeta : WpCommentMetaEntity;
	public sealed record class Link : WpLinkEntity;
	public sealed record class Opt : WpOptionEntity;
	public sealed record class Post : WpPostEntity;
	public sealed record class PostMeta : WpPostMetaEntity;
	public sealed record class Term : WpTermEntity;
	public sealed record class TermMeta : WpTermMetaEntity;
	public sealed record class TermRelationship : WpTermRelationshipEntity;
	public sealed record class TermTaxonomy : WpTermTaxonomyEntity;
	public sealed record class User : WpUserEntity;
	public sealed record class UserMeta : WpUserMetaEntity;
}
