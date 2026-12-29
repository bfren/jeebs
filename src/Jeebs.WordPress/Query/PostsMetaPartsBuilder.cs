// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System.Linq;
using Jeebs.Collections;
using Jeebs.Data.Enums;
using Jeebs.Data.Map;
using Jeebs.Data.Query;
using Jeebs.WordPress.Entities.Ids;

namespace Jeebs.WordPress.Query;

/// <inheritdoc cref="IQueryPostsMetaPartsBuilder"/>
public sealed class PostsMetaPartsBuilder : PartsBuilder<WpPostMetaId>, IQueryPostsMetaPartsBuilder
{
	/// <inheritdoc/>
	public override ITable Table =>
		T.PostsMeta;

	/// <inheritdoc/>
	public override IColumn IdColumn =>
		new Column(T.PostsMeta, T.PostsMeta.Id, GetIdColumn(T.PostsMeta));

	/// <summary>
	/// Internal creation only.
	/// </summary>
	/// <param name="schema">IWpDbSchema.</param>
	internal PostsMetaPartsBuilder(IWpDbSchema schema) : base(schema) { }

	/// <summary>
	/// Internal creation only.
	/// </summary>
	/// <param name="extract">IExtract.</param>
	/// <param name="schema">IWpDbSchema.</param>
	internal PostsMetaPartsBuilder(IExtract extract, IWpDbSchema schema) : base(extract, schema) { }

	/// <inheritdoc/>
	public Result<QueryParts> AddWherePostId(QueryParts parts, WpPostId? postId, IImmutableList<WpPostId> postIds)
	{
		// Add Post ID EQUAL
		if (postId is WpPostId id and { Value: > 0 })
		{
			return AddWhere(parts, T.PostsMeta, p => p.PostId, Compare.Equal, id.Value);
		}

		// Add Post ID IN
		else if (postIds.Count > 0)
		{
			var postIdValues = postIds.Select(p => p.Value);
			return AddWhere(parts, T.PostsMeta, p => p.PostId, Compare.In, postIdValues);
		}

		// Return
		return parts;
	}

	/// <inheritdoc/>
	public Result<QueryParts> AddWhereKey(QueryParts parts, string? key)
	{
		// Add Key
		if (!string.IsNullOrEmpty(key))
		{
			return AddWhere(parts, T.PostsMeta, p => p.Key, Compare.Equal, key);
		}

		// Return
		return parts;
	}

	/// <inheritdoc/>
	public Result<QueryParts> AddWhereNotProtected(QueryParts parts) =>
		// Check the parent of a revision, because a revision has no password but can hold a copy of the meta - #782
		// LIKE, because MySQL ignores trailing spaces with =, so a password of only spaces would count as empty - #759
		AddWhereCustom(
			parts,
			$"NOT EXISTS (SELECT 1 FROM {__(T.Posts)} " +
			$"WHERE {__(T.Posts, p => p.Id)} = {__(T.PostsMeta, pm => pm.PostId)} " +
			$"AND ({__(T.Posts, p => p.Password)} NOT LIKE '' " +
			$"OR ({__(T.Posts, p => p.Type)} = 'revision' AND EXISTS (SELECT 1 FROM {__(T.Posts)} AS `parent` " +
			$"WHERE `parent`.`{T.Posts.Id}` = {__(T.Posts, p => p.ParentId)} " +
			$"AND `parent`.`{T.Posts.Password}` NOT LIKE ''))))",
			new QueryParametersDictionary()
		);
}
