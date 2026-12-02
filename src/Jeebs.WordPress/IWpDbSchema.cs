// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Jeebs.WordPress.Tables;

namespace Jeebs.WordPress;

/// <summary>
/// WordPress Database schema.
/// </summary>
public interface IWpDbSchema
{
	/// <summary>
	/// Gets the comment table.
	/// </summary>
	CommentsTable Comments { get; }

	/// <summary>
	/// Gets the comment meta table.
	/// </summary>
	CommentsMetaTable CommentsMeta { get; }

	/// <summary>
	/// Gets the link table.
	/// </summary>
	LinksTable Links { get; }

	/// <summary>
	/// Gets the option table.
	/// </summary>
	OptionsTable Options { get; }

	/// <summary>
	/// Gets the post table.
	/// </summary>
	PostsTable Posts { get; }

	/// <summary>
	/// Gets the post meta table.
	/// </summary>
	PostsMetaTable PostsMeta { get; }

	/// <summary>
	/// Gets the term table.
	/// </summary>
	TermsTable Terms { get; }

	/// <summary>
	/// Gets the term meta table.
	/// </summary>
	TermsMetaTable TermsMeta { get; }

	/// <summary>
	/// Gets the term relationship table.
	/// </summary>
	TermRelationshipsTable TermRelationships { get; }

	/// <summary>
	/// Gets the term taxonomy table.
	/// </summary>
	TermTaxonomiesTable TermTaxonomies { get; }

	/// <summary>
	/// Gets the user table.
	/// </summary>
	UsersTable Users { get; }

	/// <summary>
	/// Gets the user meta table.
	/// </summary>
	UsersMetaTable UsersMeta { get; }
}
