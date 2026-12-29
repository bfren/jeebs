// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System;
using System.Globalization;
using System.Linq;
using System.Text;
using Jeebs.Collections;
using Jeebs.Data;
using Jeebs.Data.Clients.MySql;
using Jeebs.Data.Enums;
using Jeebs.Data.Map;
using Jeebs.Data.Query;
using Jeebs.WordPress.CustomFields;
using Jeebs.WordPress.Entities.Ids;
using Jeebs.WordPress.Enums;

namespace Jeebs.WordPress.Query;

/// <inheritdoc cref="IQueryPostsPartsBuilder"/>
public sealed class PostsPartsBuilder : PartsBuilder<WpPostId>, IQueryPostsPartsBuilder
{
	/// <inheritdoc/>
	public override ITable Table =>
		T.Posts;

	/// <inheritdoc/>
	public override IColumn IdColumn =>
		new Column(T.Posts, T.Posts.Id, GetIdColumn(T.Posts));

	/// <summary>
	/// Internal creation only.
	/// </summary>
	/// <param name="schema">IWpDbSchema.</param>
	internal PostsPartsBuilder(IWpDbSchema schema) : base(schema) { }

	/// <summary>
	/// Internal creation only.
	/// </summary>
	/// <param name="extract">IExtract.</param>
	/// <param name="schema">IWpDbSchema.</param>
	internal PostsPartsBuilder(IExtract extract, IWpDbSchema schema) : base(extract, schema) { }

	/// <inheritdoc/>
	public Result<QueryParts> AddWhereType(QueryParts parts, PostType type) =>
		AddWhere(parts, T.Posts, p => p.Type, Compare.Equal, type);

	/// <inheritdoc/>
	public Result<QueryParts> AddWhereStatus(QueryParts parts, PostStatus status) =>
		AddWhere(parts, T.Posts, p => p.Status, Compare.Equal, status);

	/// <inheritdoc/>
	public Result<QueryParts> AddWhereNotProtected(QueryParts parts, PostType type) =>
		// LIKE, because MySQL ignores trailing spaces with =, so a password of only spaces would count as empty - #759
		AddWhere(
			parts, T.Posts, p => p.Password, Compare.Like, string.Empty
		)
		.Bind(
			// Ignore case, because MySQL does when it matches the type - #759
			x => string.Equals(type.ToString(), PostType.Revision.ToString(), StringComparison.OrdinalIgnoreCase)
				? AddWhereCustom(x, $"NOT {ParentIsProtected()}", new QueryParametersDictionary())
				: R.Wrap(x)
		);

	/// <inheritdoc/>
	public Result<QueryParts> AddWhereSearch(QueryParts parts, SearchPostField fields, Compare cmp, string? text)
	{
		// If there isn't any search text, don't do anything
		if (text is null)
		{
			return parts;
		}

		// Create clause
		var clause = new StringBuilder();

		// Trim search text
		var search = text.Trim();

		// Name of the search parameter
		var searchParameter = $"{GetParameterPrefix(parts)}search";

		// Get comparison operator - if it's LIKE and % has not already been added to the search string, add it
		var comparison = cmp.ToOperator();
		if (cmp == Compare.Like && !search.Contains('%', StringComparison.CurrentCulture))
		{
			search = $"%{search}%";
		}

		// Search title
		if ((fields & SearchPostField.Title) != 0)
		{
			_ = clause.Append(F.DisplayCulture, $"{__(T.Posts, p => p.Title)} {comparison} @{searchParameter}");
		}

		// Search slug
		if ((fields & SearchPostField.Slug) != 0)
		{
			if (clause.Length > 0)
			{
				_ = clause.Append(" OR ");
			}

			_ = clause.Append(F.DisplayCulture, $"{__(T.Posts, p => p.Slug)} {comparison} @{searchParameter}");
		}

		// Search content
		if ((fields & SearchPostField.Content) != 0)
		{
			if (clause.Length > 0)
			{
				_ = clause.Append(" OR ");
			}

			_ = clause.Append(F.DisplayCulture, $"{__(T.Posts, p => p.Content)} {comparison} @{searchParameter}");
		}

		// Search excerpt
		if ((fields & SearchPostField.Excerpt) != 0)
		{
			if (clause.Length > 0)
			{
				_ = clause.Append(" OR ");
			}

			_ = clause.Append(F.DisplayCulture, $"{__(T.Posts, p => p.Excerpt)} {comparison} @{searchParameter}");
		}

		// Return
		return AddWhereCustom(parts, clause.ToString(), new QueryParametersDictionary { { searchParameter, search } });
	}

	/// <inheritdoc/>
	public Result<QueryParts> AddWherePublishedFrom(QueryParts parts, DateTime? fromDate)
	{
		// Add From (use start of the day)
		if (fromDate is DateTime fromBase)
		{
			var start = fromBase.StartOfDay().ToMySqlString();
			return AddWhere(parts, T.Posts, p => p.PublishedOn, Compare.MoreThanOrEqual, start);
		}

		// Return
		return parts;
	}

	/// <inheritdoc/>
	public Result<QueryParts> AddWherePublishedTo(QueryParts parts, DateTime? toDate)
	{
		// Add To (use end of the day)
		if (toDate is DateTime toBase)
		{
			var end = toBase.EndOfDay().ToMySqlString();
			return AddWhere(parts, T.Posts, p => p.PublishedOn, Compare.LessThanOrEqual, end);
		}

		// Return
		return parts;
	}

	/// <inheritdoc/>
	public Result<QueryParts> AddWhereParentId(QueryParts parts, WpPostId? parentId)
	{
		// Add Parent ID
		if (parentId is WpPostId id and { Value: > 0 })
		{
			return AddWhere(parts, T.Posts, p => p.ParentId, Compare.Equal, id.Value);
		}

		// Return
		return parts;
	}

	/// <inheritdoc/>
	public Result<QueryParts> AddWhereTaxonomies(QueryParts parts, IImmutableList<(Taxonomy taxonomy, WpTermId id)> taxonomies)
	{
		// If there aren't any, don't do anything
		if (taxonomies.Count == 0)
		{
			return parts;
		}

		// Setup variables
		var taxonomyWhere = new StringBuilder();
		var prefix = GetParameterPrefix(parts);
		var taxonomyNameIndex = 0;
		var taxonomyParameters = new QueryParametersDictionary();

		// Group taxonomies by taxonomy name
		var grouped = from t in taxonomies
					  group t by t.taxonomy into g
					  select new
					  {
						  Name = g.Key,
						  Ids = g.Select(x => x.id.Value).Distinct().ToList() // a repeated ID would never match the count
					  };

		// Add each taxonomy
		foreach (var taxonomy in grouped)
		{
			// Add AND if this is not the first conditional clause
			if (taxonomyWhere.Length > 0)
			{
				_ = taxonomyWhere.Append(" AND ");
			}

			// Name of the taxonomy parameter
			var taxonomyNameParameter = $"@{prefix}taxonomy{taxonomyNameIndex}";
			taxonomyParameters.Add(taxonomyNameParameter, taxonomy.Name);

			// Add SQL commands to lookup taxonomy terms
			var subQuery = new StringBuilder(
				"SELECT COUNT(1) " +
				$"FROM {__(T.TermRelationships)} " +
				$"INNER JOIN {__(T.TermTaxonomies)} ON {__(T.TermRelationships, tr => tr.TermTaxonomyId)} = {__(T.TermTaxonomies, tx => tx.Id)} " +
				$"WHERE {__(T.TermTaxonomies, tx => tx.Taxonomy)} = {taxonomyNameParameter} " +
				$"AND {__(T.TermRelationships, tr => tr.PostId)} = {__(T.Posts, p => p.Id)} " +
				$"AND {__(T.TermTaxonomies, tx => tx.TermId)} IN ("
			);

			// Add the terms for this taxonomy
			var taxonomyIdIndex = 0;
			foreach (var taxonomyId in taxonomy.Ids)
			{
				// Add a comma if this is not the first term
				if (taxonomyIdIndex > 0)
				{
					_ = subQuery.Append(", ");
				}

				// Add the term parameter and reference
				var taxonomyIdParameter = $"{taxonomyNameParameter}_{taxonomyIdIndex}";

				_ = subQuery.Append(taxonomyIdParameter);
				taxonomyParameters.Add(taxonomyIdParameter, taxonomyId);

				// Increase taxonomy term index
				taxonomyIdIndex++;
			}

			// Close IN function
			_ = subQuery.Append(')');

			// Add to sub-query, matching the number of terms
			_ = taxonomyWhere.Append(F.DisplayCulture, $"({subQuery}) = {taxonomy.Ids.Count}");

			// Increase taxonomy name index
			taxonomyNameIndex++;
		}

		// Add to main WHERE clause
		return AddWhereCustom(parts, taxonomyWhere.ToString(), taxonomyParameters);
	}

	/// <inheritdoc/>
	public Result<QueryParts> AddWhereCustomFields(QueryParts parts, IImmutableList<(ICustomField, Compare, object)> customFields)
	{
		// If there aren't any, don't do anything
		if (customFields.Count == 0)
		{
			return parts;
		}

		// Setup variables
		var customFieldWhere = new StringBuilder();
		var prefix = GetParameterPrefix(parts);
		var customFieldIndex = 0;
		var customFieldParameters = new QueryParametersDictionary();

		// Add each custom field
		foreach (var (field, cmp, value) in customFields)
		{
			// Ensure there is a search value
			var customFieldSearch = value.ToString();
			if (customFieldSearch is null)
			{
				continue;
			}

			// Add AND if this is not the first conditional clause
			if (customFieldWhere.Length > 0)
			{
				_ = customFieldWhere.Append(" AND ");
			}

			// Get comparison operator - if it's LIKE and % has not already been added to the search string, add it
			var customFieldComparison = cmp.ToOperator();
			if (cmp == Compare.Like && !customFieldSearch.Contains('%', StringComparison.CurrentCulture))
			{
				customFieldSearch = $"%{customFieldSearch}%";
			}

			// Name of the custom field parameter
			var customFieldKeyParameter = $"@{prefix}customField{customFieldIndex}_Key";
			var customFieldValueParameter = $"@{prefix}customField{customFieldIndex}_Value";
			customFieldParameters.Add(customFieldKeyParameter, field.Key);
			customFieldParameters.Add(customFieldValueParameter, customFieldSearch);

			// Add SQL commands to lookup custom field
			var subQuery = new StringBuilder(
				"SELECT COUNT(1) " +
				$"FROM {__(T.PostsMeta)} " +
				$"WHERE {__(T.PostsMeta, pm => pm.PostId)} = {__(T.Posts, p => p.Id)} " +
				$"AND {__(T.PostsMeta, pm => pm.Key)} = {customFieldKeyParameter} " +
				$"AND {__(T.PostsMeta, pm => pm.Value)} {customFieldComparison} {customFieldValueParameter}"
			);

			// Add sub query to where - a post may have more than one matching row for the same key
			_ = customFieldWhere.Append(F.DisplayCulture, $"({subQuery}) >= 1");

			// Increase custom field index
			customFieldIndex++;
		}

		// If every value was null there is nothing to add - treat it the same as an empty list
		if (customFieldWhere.Length == 0)
		{
			return parts;
		}

		// Add to main WHERE clause
		return AddWhereCustom(parts, customFieldWhere.ToString(), customFieldParameters);
	}

	/// <summary>
	/// Return a prefix for the parameter names of the next custom filter, as a query fails if two filters share a
	/// name, and these methods can be called more than once (#758).
	/// </summary>
	/// <param name="parts">QueryParts.</param>
	private static string GetParameterPrefix(QueryParts parts) =>
		string.Create(CultureInfo.InvariantCulture, $"f{parts.WhereCustom.Count}_");
}
