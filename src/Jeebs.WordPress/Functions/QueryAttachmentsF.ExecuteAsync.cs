// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Jeebs.Data.Common;
using Jeebs.WordPress.Entities;
using Jeebs.WordPress.Query;

namespace Jeebs.WordPress.Functions;

public static partial class QueryAttachmentsF
{
	/// <summary>
	/// Get attached files.
	/// </summary>
	/// <typeparam name="T"></typeparam>
	/// <param name="db">IWpDb.</param>
	/// <param name="unitOfWork">IUnitOfWork.</param>
	/// <param name="opt">Function to return query options.</param>
	internal static Task<Result<IEnumerable<T>>> ExecuteAsync<T>(IWpDb db, IUnitOfWork unitOfWork, GetAttachmentsOptions opt)
		where T : IPostAttachment =>
		R.Try(
			() => opt(new AttachmentsOptions()),
			ErrorGettingAttachmentsOptions
		)
		.Bind(
			x => GetQuery(db.Schema, x.Ids, db.WpConfig.VirtualUploadsUrl)
		)
		.BindAsync(
			x => db.QueryAsync<T>(x, null, System.Data.CommandType.Text, unitOfWork)
		);

	[Failure("Error getting query attachments options.")]
	private static partial Failure ErrorGettingAttachmentsOptions(Exception e);
}
