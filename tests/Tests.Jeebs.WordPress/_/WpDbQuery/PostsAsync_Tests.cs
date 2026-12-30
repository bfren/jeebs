// Jeebs: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Jeebs.Collections;
using Jeebs.Data.Enums;
using Jeebs.Testing.Databases;
using Jeebs.WordPress.CustomFields;
using Jeebs.WordPress.Entities;
using Jeebs.WordPress.Entities.Ids;
using Jeebs.WordPress.Enums;
using Jeebs.WordPress.Query;

namespace Jeebs.WordPress.WpDbQuery_Tests;

public class PostsAsync_Tests(MySqlServer server) : WpDbQuery_Setup(server)
{
	private static async Task<WpPostId[]> GetIdsAsync(IWpDb db, GetPostsOptions opt) =>
		[.. (await db.Query.PostsAsync<PostModel>(opt)).Unwrap().Select(x => x.Id).OrderBy(x => x.Value)];

	[Fact]
	public async Task Default_Options__Returns_Only_Published_Without_Password()
	{
		// Arrange
		var (db, ids) = await SetupAsync();

		// Act
		var result = await db.Query.PostsAsync<PostModel>(opt => opt);

		// Assert
		var post = Assert.Single(result.Unwrap());
		Assert.Equal(ids.Published, post.Id);
		Assert.Equal("published", post.Title);
		Assert.Equal(PublishedOn, post.PublishedOn);
	}

	[Fact]
	public async Task With_Page__Counts_Only_Published_Without_Password()
	{
		// Arrange
		var (db, ids) = await SetupAsync();

		// Act
		var result = await db.Query.PostsAsync<PostModel>(1, opt => opt);

		// Assert
		var page = result.Unwrap();
		Assert.Equal(ids.Published, Assert.Single(page).Id);
		Assert.Equal(1UL, page.Values.Items);
	}

	[Fact]
	public async Task Status_Is_Draft__Returns_Draft()
	{
		// Arrange
		var (db, ids) = await SetupAsync();

		// Act
		var result = await GetIdsAsync(db, opt => opt with { Status = PostStatus.Draft });

		// Assert
		Assert.Equal([ids.Draft], result);
	}

	[Fact]
	public async Task Include_Protected__Returns_Protected_With_Their_Passwords()
	{
		// Arrange
		var (db, ids) = await SetupAsync();

		// Act
		var result = await db.Query.PostsAsync<PostModel>(opt => opt with { IncludeProtected = true });

		// Assert
		var passwords = result.Unwrap().ToDictionary(x => x.Id, x => x.Password);
		Assert.Equal(3, passwords.Count);
		Assert.Equal(string.Empty, passwords[ids.Published]);
		Assert.Equal("secret", passwords[ids.Protected]);
		Assert.Equal("  ", passwords[ids.ProtectedWithSpaces]);
	}

	[Theory]
	[InlineData("revision")]
	[InlineData("Revision")] // MySQL ignores case when it matches the type
	public async Task Type_Is_Revision__Leaves_Out_Revision_Of_Protected_Post(string type)
	{
		// Arrange
		var (db, ids) = await SetupAsync();

		// Act
		var result = await GetIdsAsync(db, opt => opt with
		{
			Type = new PostType(type),
			Status = PostStatus.Inherit
		});

		// Assert
		Assert.Equal([ids.Revision], result);
	}

	[Fact]
	public async Task Type_Is_Revision__Include_Protected__Returns_Revision_Of_Protected_Post()
	{
		// Arrange
		var (db, ids) = await SetupAsync();

		// Act
		var result = await GetIdsAsync(db, opt => opt with
		{
			Type = PostType.Revision,
			Status = PostStatus.Inherit,
			IncludeProtected = true
		});

		// Assert
		Assert.Equal([ids.Revision, ids.ProtectedRevision], result);
	}

	[Fact]
	public async Task Type_Is_Attachment__Leaves_Out_Protected_Attachment()
	{
		// Arrange
		var (db, ids) = await SetupAsync();

		// Act
		var result = await GetIdsAsync(db, opt => opt with
		{
			Type = PostType.Attachment,
			Status = PostStatus.Inherit
		});

		// Assert
		Assert.Equal([ids.Attachment], result);
	}

	[Theory]
	[InlineData("published", true)]
	[InlineData("protected", false)]
	[InlineData("draft", false)]
	public async Task Filter_By_Custom_Field__Returns_Only_Published_Without_Password(string speaker, bool found)
	{
		// Arrange
		var (db, ids) = await SetupAsync();

		// Act
		var result = await GetIdsAsync(db, opt => opt with
		{
			CustomFields = new ImmutableList<(ICustomField, Compare, object)>(
				[(new SpeakerField(), Compare.Equal, speaker)]
			)
		});

		// Assert
		WpPostId[] expected = found ? [ids.Published] : [];
		Assert.Equal(expected, result);
	}

	[Fact]
	public async Task Hydrates_Custom_Fields__Loads_File_Even_If_Protected()
	{
		// Arrange
		var (db, ids) = await SetupAsync();

		// Act
		var result = await db.Query.PostsAsync<PostWithFieldsModel>(opt => opt with { IncludeProtected = true });

		// Assert
		var posts = result.Unwrap().ToDictionary(x => x.Id);
		Assert.Equal("published", posts[ids.Published].Speaker?.ValueObj);
		Assert.Equal("2026/01/open.pdf", posts[ids.Published].File?.ValueObj.UrlPath);
		Assert.Equal("protected", posts[ids.Protected].Speaker?.ValueObj);
		Assert.Equal("2026/01/secret.pdf", posts[ids.Protected].File?.ValueObj.UrlPath);
		Assert.Null(posts[ids.ProtectedWithSpaces].File);
	}

	[Theory]
	[InlineData("")]
	[InlineData("AllowZeroDateTime=True")] // reading a zero date fails if ConvertZeroDateTime is on as well
	public async Task Date_Is_Zero__Returns_MinValue(string settings)
	{
		// Arrange
		var (db, ids) = await SetupAsync(settings);

		// Act
		var result = await db.Query.PostsAsync<PostWithDatesModel>(opt => opt with { Status = PostStatus.Draft });

		// Assert
		var post = Assert.Single(result.Unwrap());
		Assert.Equal(ids.Draft, post.Id);
		Assert.Equal(PublishedOn, post.PublishedOn);
		Assert.Equal(DateTime.MinValue, post.PublishedOnGmt);
	}

	[Fact]
	public async Task Attachment_Date_Is_Zero__Custom_Field_Has_File()
	{
		// Arrange
		var (db, _) = await SetupAsync();

		// Act
		var result = await db.Query.PostsAsync<PostWithFieldsModel>(opt => opt);

		// Assert
		var file = Assert.Single(result.Unwrap()).File;
		Assert.NotNull(file);
		Assert.Equal("2026/01/open.pdf", file.ValueObj.UrlPath);
		Assert.Equal(DateTime.MinValue, file.ValueObj.PublishedOnGmt);
	}

	public sealed record class PostWithDatesModel : WpPostEntityWithId
	{
		public DateTime PublishedOn { get; init; }

		public DateTime PublishedOnGmt { get; init; }
	}

	public sealed record class PostModel : WpPostEntityWithId
	{
		public string Title { get; init; } = string.Empty;

		public DateTime PublishedOn { get; init; }

		public string Password { get; init; } = string.Empty;
	}

	public sealed record class PostWithFieldsModel : WpPostEntityWithId
	{
		public MetaDictionary Meta { get; init; } = [];

		public SpeakerField? Speaker { get; init; }

		public PostFileField? File { get; init; }
	}

	public sealed class SpeakerField() : TextCustomField(SpeakerKey);

	public sealed class PostFileField() : FileCustomField(FileKey);
}
