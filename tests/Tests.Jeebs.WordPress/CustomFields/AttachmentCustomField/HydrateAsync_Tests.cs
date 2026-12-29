// Jeebs: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Jeebs.Data.Common;
using Jeebs.WordPress.Query;
using Attachment = Jeebs.WordPress.CustomFields.AttachmentCustomField.Attachment;

namespace Jeebs.WordPress.CustomFields.AttachmentCustomField_Tests;

public class HydrateAsync_Tests
{
	[Fact]
	public async Task Meta_Does_Not_Contain_Key_IsRequired_True_Returns_None_With_MetaKeyNotFoundMsg()
	{
		// Arrange
		var db = Substitute.For<IWpDb>();
		var unitOfWork = Substitute.For<IUnitOfWork>();
		var meta = new MetaDictionary { { Rnd.Str, Rnd.Str } };
		var key = Rnd.Str;
		var field = new TestCustomField(Substitute.For<IQueryPosts>(), key);

		// Act
		var result = await field.HydrateAsync(db, unitOfWork, meta, true);

		// Assert
		_ = result.AssertFailure("Meta Key '{Key}' not found for Custom Field '{Type}'.",
			key, nameof(TestCustomField)
		);
	}

	[Fact]
	public async Task Meta_Does_Not_Contain_Key_IsRequired_False_Returns_False_Option()
	{
		// Arrange
		var db = Substitute.For<IWpDb>();
		var unitOfWork = Substitute.For<IUnitOfWork>();
		var meta = new MetaDictionary { { Rnd.Str, Rnd.Str } };
		var field = new TestCustomField(Substitute.For<IQueryPosts>(), Rnd.Str);

		// Act
		var result = await field.HydrateAsync(db, unitOfWork, meta, false);

		// Assert
		result.AssertFalse();
	}

	[Fact]
	public async Task Meta_Contains_Key_Multiple_Terms_Found_Returns_None_With_MultipleTermsFoundMsg()
	{
		// Arrange
		var a0 = new Attachment();
		var a1 = new Attachment();
		var attachments = new[] { a0, a1 };

		var db = Substitute.For<IWpDb>();
		var unitOfWork = Substitute.For<IUnitOfWork>();

		var key = Rnd.Str;
		var value = Rnd.Lng;
		var meta = new MetaDictionary { { key, value.ToString() } };

		var queryPosts = Substitute.For<IQueryPosts>();
		queryPosts.ExecuteAsync<Attachment>(db, unitOfWork, Arg.Any<GetPostsOptions>()).Returns(attachments);

		var field = new TestCustomField(queryPosts, key);

		// Act
		var result = await field.HydrateAsync(db, unitOfWork, meta, true);

		// Assert
		_ = result.AssertFailure("Unable to get single '{ValueStr}': Cannot get single value from a list with multiple values.",
			value.ToString()
		);
	}

	[Fact]
	public async Task Meta_Contains_Key_Single_Item_Found_Sets_ValueObj_Returns_True()
	{
		// Arrange
		var attachment = new Attachment();
		var attachments = new[] { attachment };

		var db = Substitute.For<IWpDb>();
		var unitOfWork = Substitute.For<IUnitOfWork>();

		var key = Rnd.Str;
		var meta = new MetaDictionary { { key, Rnd.Lng.ToString() } };

		var queryPosts = Substitute.For<IQueryPosts>();
		queryPosts.ExecuteAsync<Attachment>(db, unitOfWork, Arg.Any<GetPostsOptions>()).Returns(attachments);

		var field = new TestCustomField(queryPosts, key);

		// Act
		var result = await field.HydrateAsync(db, unitOfWork, meta, true);

		// Assert
		result.AssertTrue();
		Assert.Same(attachment, field.ValueObj);
	}

	[Fact]
	public async Task Meta_Contains_Key_Single_Item_Found_Sets_ValueObj_Properties_Returns_True()
	{
		// Arrange
		var attachment = new Attachment();
		var urlPath = Rnd.Str;
		attachment.Meta.Add(Constants.Attachment, urlPath);
		var info = Rnd.Str;
		attachment.Meta.Add(Constants.AttachmentMetadata, "s:6:\"" + info + "\";");
		var attachments = new[] { attachment };

		var db = Substitute.For<IWpDb>();
		var unitOfWork = Substitute.For<IUnitOfWork>();

		var key = Rnd.Str;
		var meta = new MetaDictionary { { key, Rnd.Lng.ToString() } };

		var queryPosts = Substitute.For<IQueryPosts>();
		queryPosts.ExecuteAsync<Attachment>(db, unitOfWork, Arg.Any<GetPostsOptions>()).Returns(attachments);

		var field = new TestCustomField(queryPosts, key);

		// Act
		var result = await field.HydrateAsync(db, unitOfWork, meta, true);

		// Assert
		result.AssertTrue();
		Assert.Equal(urlPath, field.ValueObj.UrlPath);
		Assert.Contains(info, field.ValueObj.Info);
	}

	[Fact]
	public async Task Meta_Contains_Key_Includes_Protected_Attachments()
	{
		// Arrange
		var db = Substitute.For<IWpDb>();
		var unitOfWork = Substitute.For<IUnitOfWork>();

		var key = Rnd.Str;
		var meta = new MetaDictionary { { key, Rnd.Lng.ToString() } };

		GetPostsOptions? getOptions = null;
		var queryPosts = Substitute.For<IQueryPosts>();
		queryPosts.ExecuteAsync<Attachment>(db, unitOfWork, Arg.Do<GetPostsOptions>(x => getOptions = x))
			.Returns(new[] { new Attachment() });

		var field = new TestCustomField(queryPosts, key);

		// Act
		await field.HydrateAsync(db, unitOfWork, meta, true);

		// Assert
		Assert.NotNull(getOptions);
		Assert.True(getOptions(new PostsOptions(new WpDbSchema(Rnd.Str))).IncludeProtected);
	}

	public class TestCustomField(IQueryPosts queryPosts, string key) : AttachmentCustomField(queryPosts, key);
}
