// Jeebs: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Jeebs.Testing.Databases;
using Jeebs.WordPress.Entities;
using Jeebs.WordPress.Entities.Ids;
using Jeebs.WordPress.Enums;
using Jeebs.WordPress.Query;

namespace Jeebs.WordPress.WpDbQuery_Tests;

public class PostsMetaAsync_Tests(MySqlServer server) : WpDbQuery_Setup(server)
{
	// every post has this key, so the posts it is returned for are the ones the options let through
	private static async Task<WpPostId[]> GetPostIdsAsync(IWpDb db, GetPostsMetaOptions opt) =>
		[.. (await db.Query.PostsMetaAsync<PostMetaModel>(x => opt(x) with { Key = SpeakerKey }))
			.Unwrap().Select(x => x.PostId).OrderBy(x => x.Value)];

	[Fact]
	public async Task Default_Options__Returns_Only_Published_Without_Password()
	{
		// Arrange
		var (db, ids) = await SetupAsync();

		// Act
		var result = await GetPostIdsAsync(db, opt => opt);

		// Assert
		Assert.Equal([ids.Published], result);
	}

	[Fact]
	public async Task Default_Options__Protected_Post_Id__Returns_Nothing()
	{
		// Arrange
		var (db, ids) = await SetupAsync();

		// Act
		var result = await GetPostIdsAsync(db, opt => opt with { PostId = ids.Protected });

		// Assert
		Assert.Empty(result);
	}

	[Fact]
	public async Task Status_Is_Draft__Returns_Draft()
	{
		// Arrange
		var (db, ids) = await SetupAsync();

		// Act
		var result = await GetPostIdsAsync(db, opt => opt with { Status = PostStatus.Draft });

		// Assert
		Assert.Equal([ids.Draft], result);
	}

	[Fact]
	public async Task Status_Is_None__Returns_Any_Status__Leaves_Out_Protected_And_Their_Revisions()
	{
		// Arrange
		var (db, ids) = await SetupAsync();

		// Act
		var result = await GetPostIdsAsync(db, opt => opt with { Status = M.None });

		// Assert
		Assert.Equal([ids.Published, ids.Draft, ids.Attachment, ids.Revision], result);
	}

	[Fact]
	public async Task Status_Is_None__Include_Protected__Returns_Everything()
	{
		// Arrange
		var (db, ids) = await SetupAsync();

		// Act
		var result = await GetPostIdsAsync(db, opt => opt with { Status = M.None, IncludeProtected = true });

		// Assert
		Assert.Equal(
			[
				ids.Published, ids.Draft, ids.Protected, ids.ProtectedWithSpaces,
				ids.Attachment, ids.ProtectedAttachment, ids.Revision, ids.ProtectedRevision
			],
			result
		);
	}

	public sealed record class PostMetaModel : WpPostMetaEntityWithId
	{
		public WpPostId PostId { get; init; } = new();
	}
}
