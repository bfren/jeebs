// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System.Collections.Generic;
using System.Reflection;
using System.Threading.Tasks;
using Jeebs.Data.Common;
using Jeebs.WordPress.CustomFields;
using Jeebs.WordPress.Entities.Ids;

namespace Jeebs.WordPress.Functions;

public static partial class QueryPostsF
{
	/// <summary>
	/// Hydrate the custom fields for the list of posts.
	/// </summary>
	/// <typeparam name="TList">List type.</typeparam>
	/// <typeparam name="TModel">Model type.</typeparam>
	/// <param name="db">IWpDb.</param>
	/// <param name="unitOfWork">IUnitOfWork.</param>
	/// <param name="posts">Posts.</param>
	/// <param name="meta">Meta property.</param>
	/// <param name="fields">Custom Fields.</param>
	internal static async Task<Result<TList>> HydrateAsync<TList, TModel>(
		IWpDb db,
		IUnitOfWork unitOfWork,
		TList posts,
		Meta<TModel> meta,
		List<PropertyInfo> fields
	)
		where TList : IEnumerable<TModel>
		where TModel : IWithId<WpPostId, ulong>
	{
		// Hydrate all custom fields for all posts - one at a time, so an attachment or term field runs its own
		// queries for every post. Batching them means changing ICustomField to hydrate many posts at once, which
		// isn't worth it while the query cache is on: revisit if it is turned off or a page is slow - #677
		foreach (var post in posts)
		{
			// Get meta
			if (meta.Get(post) is Some<MetaDictionary>(var metaDict))
			{
				// Add each custom field
				foreach (var info in fields)
				{
					// Whether or not the field is required
					var required = info.GetValue(post) is not null;

					// Get custom field
					if (GetCustomField(post, info) is ICustomField customField)
					{
						// Hydrate the field
						var result = await customField.HydrateAsync(db, unitOfWork, metaDict, required);

						// If it failed and it's required, return Fail
						if (result is Failure f && required)
						{
							return f;
						}

						// Set the value
						if (result.IsTrue())
						{
							info.SetValue(post, customField);
						}
					}
				}
			}
		}

		return posts;
	}
}
