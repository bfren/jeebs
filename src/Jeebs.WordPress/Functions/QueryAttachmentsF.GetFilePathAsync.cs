// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System;
using System.Threading.Tasks;
using Jeebs.Data.Common;
using Jeebs.Functions;
using Jeebs.WordPress.Entities;
using Jeebs.WordPress.Entities.Ids;

namespace Jeebs.WordPress.Functions;

public static partial class QueryAttachmentsF
{
	/// <summary>
	/// Get the filesystem path to the specified Attachment.
	/// </summary>
	/// <param name="db">IWpDb.</param>
	/// <param name="unitOfWork">IUnitOfWork.</param>
	/// <param name="fileId">File (Post) ID.</param>
	internal static Task<Result<string>> GetFilePathAsync(IWpDb db, IUnitOfWork unitOfWork, WpPostId fileId) =>
		ExecuteAsync<Attachment>(
			db, unitOfWork, opt => opt with { Ids = ListF.Create(fileId) }
		)
		.GetSingleAsync(
			x => x.Value<Attachment>(),
			(msg, args) => R.Fail("Unable to get attachment for File {Id}: " + msg, [fileId.Value, .. args])
				.WithContext(nameof(QueryAttachmentsF), nameof(GetFilePathAsync))
		)
		.MapAsync(
			x => x.GetFilePath(db.WpConfig.UploadsPath),
			e => ErrorGettingFilePath(fileId.Value, e)
		);

	internal sealed record class Attachment : PostAttachment;

	[Failure("Error getting attachment path for File {Id}.")]
	private static partial Failure ErrorGettingFilePath(object? id, Exception e);
}
