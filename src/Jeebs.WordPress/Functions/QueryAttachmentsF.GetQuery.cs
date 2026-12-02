// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System.Linq;
using Jeebs.Collections;
using Jeebs.WordPress.Entities;
using Jeebs.WordPress.Entities.Ids;

namespace Jeebs.WordPress.Functions;

public static partial class QueryAttachmentsF
{
	/// <summary>
	/// Build custom query to return file attachments with URL from meta values.
	/// </summary>
	/// <param name="schema">IWpDbSchema.</param>
	/// <param name="fileIds">Attachment IDs.</param>
	/// <param name="virtualUploadsUrl">Virtual Uploads URL for building URLs.</param>
	internal static Result<string> GetQuery(IWpDbSchema schema, IImmutableList<WpPostId> fileIds, string virtualUploadsUrl)
	{
		// Check for empty list
		if (fileIds.Count == 0)
		{
			return NoFileIds();
		}

		// Build query
		return
			"SELECT " +
				$"`p`.`{schema.Posts.Id}` AS '{nameof(PostAttachment.Id)}', " +
				$"`p`.`{schema.Posts.Title}` AS '{nameof(PostAttachment.Title)}', " +
				$"`p`.`{schema.Posts.Excerpt}` AS '{nameof(PostAttachment.Description)}', " +
				$"`pm`.`{schema.PostsMeta.Value}` AS '{nameof(PostAttachment.UrlPath)}', " +
				$"CONCAT('{virtualUploadsUrl.EndWith('/')}', `pm`.`{schema.PostsMeta.Value}`) AS '{nameof(PostAttachment.Url)}' " +
			$"FROM `{schema.Posts}` AS `p` " +
				$"LEFT JOIN `{schema.PostsMeta}` AS `pm` ON `p`.`{schema.Posts.Id}` = `pm`.`{schema.PostsMeta.PostId}` " +
			$"WHERE `p`.`{schema.Posts.Id}` IN ({string.Join(',', fileIds.Select(x => x.Value))}) " +
				$"AND `pm`.`{schema.PostsMeta.Key}` = '{Constants.Attachment}';"
		;
	}

	[Failure("No File IDs were provided.")]
	private static partial Failure NoFileIds();
}
