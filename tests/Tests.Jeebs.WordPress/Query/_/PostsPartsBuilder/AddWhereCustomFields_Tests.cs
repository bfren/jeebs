// Jeebs: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Jeebs.Collections;
using Jeebs.Data;
using Jeebs.Data.Clients.MySql;
using Jeebs.Data.Common;
using Jeebs.Data.Enums;
using Jeebs.Data.Map;
using Jeebs.Data.Query.QueryPartsBuilder_Tests;
using Jeebs.Functions;
using Jeebs.WordPress.CustomFields;
using Jeebs.WordPress.Entities.Ids;
using Microsoft.Extensions.Logging;
using Wrap.Linq;
using static Jeebs.WordPress.Query.PostsPartsBuilder_Tests.Setup;

namespace Jeebs.WordPress.Query.PostsPartsBuilder_Tests;

public class AddWhereCustomFields_Tests : QueryPartsBuilder_Tests<PostsPartsBuilder, WpPostId>
{
	protected override PostsPartsBuilder GetConfiguredBuilder(IExtract extract) =>
		GetBuilder(extract);

	[Fact]
	public void No_CustomFields_Does_Nothing()
	{
		// Arrange
		var (builder, v) = Setup();

		// Act
		var result = builder.AddWhereCustomFields(v.Parts, Substitute.For<IImmutableList<(ICustomField, Compare, object)>>());

		// Assert
		var ok = result.AssertOk();
		Assert.Same(v.Parts, ok);
	}

	public static TheoryData<Compare> Single_CustomField_Adds_Where_Clause_Data() =>
		GetCompareValues();

	[Theory]
	[MemberData(nameof(Single_CustomField_Adds_Where_Clause_Data))]
	public void Single_CustomField_Adds_Where_Clause(Compare input)
	{
		// Arrange
		var (builder, v) = Setup();

		var key = Rnd.Str;
		object value = Rnd.Str;

		var field = Substitute.For<ICustomField>();
		field.Key.Returns(key);

		var customFields = ListF.Create((field, input, value));

		var p = builder.TTest.Posts.ToString();
		var pm = builder.TTest.PostsMeta.ToString();

		// Act
		var result = builder.AddWhereCustomFields(v.Parts, customFields);

		// Assert
		var ok = result.AssertOk();
		var (clause, _) = Assert.Single(ok.WhereCustom);
		Assert.Equal("(" +
			$"SELECT COUNT(1) FROM `{pm}` " +
			$"WHERE `{pm}`.`post_id` = `{p}`.`ID` " +
			$"AND `{pm}`.`meta_key` = @f0_customField0_Key " +
			$"AND `{pm}`.`meta_value` {input.ToOperator()} @f0_customField0_Value" +
			") >= 1",
			clause
		);
	}

	[Fact]
	public void Single_CustomField_Adds_Parameters()
	{
		// Arrange
		var (builder, v) = Setup();

		var key = Rnd.Str;
		object value = Rnd.Str;

		var field = Substitute.For<ICustomField>();
		field.Key.Returns(key);

		var customFields = ListF.Create((field, Compare.Equal, value));

		// Act
		var result = builder.AddWhereCustomFields(v.Parts, customFields);

		// Assert
		var ok = result.AssertOk();
		var (_, parameters) = Assert.Single(ok.WhereCustom);
		Assert.Collection(parameters,
			y =>
			{
				Assert.Equal("@f0_customField0_Key", y.Key);
				Assert.Equal(key, y.Value);
			},
			y =>
			{
				Assert.Equal("@f0_customField0_Value", y.Key);
				Assert.Equal(value, y.Value.AssertSome());
			}
		);
	}

	[Fact]
	public void Multiple_CustomFields_Adds_Where_Clause()
	{
		// Arrange
		var (builder, v) = Setup();

		var k0 = Rnd.Str;
		object v0 = Rnd.Str;
		var f0 = Substitute.For<ICustomField>();
		f0.Key.Returns(k0);

		var k1 = Rnd.Str;
		object v1 = Rnd.Str;
		var f1 = Substitute.For<ICustomField>();
		f1.Key.Returns(k1);

		var customFields = ListF.Create((f0, Compare.Equal, v0), (f0, Compare.Equal, v1));

		var p = builder.TTest.Posts.ToString();
		var pm = builder.TTest.PostsMeta.ToString();

		// Act
		var result = builder.AddWhereCustomFields(v.Parts, customFields);

		// Assert
		var ok = result.AssertOk();
		var (clause, _) = Assert.Single(ok.WhereCustom);
		Assert.Equal("(" +
			$"SELECT COUNT(1) FROM `{pm}` " +
			$"WHERE `{pm}`.`post_id` = `{p}`.`ID` " +
			$"AND `{pm}`.`meta_key` = @f0_customField0_Key " +
			$"AND `{pm}`.`meta_value` = @f0_customField0_Value" +
			") >= 1 AND (" +
			$"SELECT COUNT(1) FROM `{pm}` " +
			$"WHERE `{pm}`.`post_id` = `{p}`.`ID` " +
			$"AND `{pm}`.`meta_key` = @f0_customField1_Key " +
			$"AND `{pm}`.`meta_value` = @f0_customField1_Value" +
			") >= 1",
			clause
		);
	}

	[Fact]
	public void CustomField_With_Null_Value_Is_Skipped_Without_Stray_And()
	{
		// Arrange
		var (builder, v) = Setup();
		var f0 = Substitute.For<ICustomField>();
		f0.Key.Returns(Rnd.Str);
		var f1 = Substitute.For<ICustomField>();
		f1.Key.Returns(Rnd.Str);
		var customFields = ListF.Create((f0, Compare.Equal, (object)Rnd.Str), (f1, Compare.Equal, new NullString()));

		// Act
		var result = builder.AddWhereCustomFields(v.Parts, customFields);

		// Assert
		var ok = result.AssertOk();
		var (clause, _) = Assert.Single(ok.WhereCustom);
		Assert.EndsWith(") >= 1", clause);
		Assert.DoesNotContain(" AND (", clause);
	}

	[Fact]
	public void All_CustomField_Values_Null_Does_Nothing()
	{
		// Arrange
		var (builder, v) = Setup();
		var f0 = Substitute.For<ICustomField>();
		var customFields = ListF.Create((f0, Compare.Equal, (object)new NullString()));

		// Act
		var result = builder.AddWhereCustomFields(v.Parts, customFields);

		// Assert
		var ok = result.AssertOk();
		Assert.Same(v.Parts, ok);
	}

	private sealed class NullString
	{
		public override string? ToString() =>
			null;
	}

	[Fact]
	public void Multiple_CustomFields_Adds_Parameters()
	{
		// Arrange
		var (builder, v) = Setup();

		var k0 = Rnd.Str;
		object v0 = Rnd.Str;
		var f0 = Substitute.For<ICustomField>();
		f0.Key.Returns(k0);

		var k1 = Rnd.Str;
		object v1 = Rnd.Str;
		var f1 = Substitute.For<ICustomField>();
		f1.Key.Returns(k1);

		var customFields = ListF.Create((f0, Compare.Equal, v0), (f1, Compare.Equal, v1));

		// Act
		var result = builder.AddWhereCustomFields(v.Parts, customFields);

		// Assert
		var ok = result.AssertOk();
		var (_, parameters) = Assert.Single(ok.WhereCustom);
		Assert.Collection(parameters,
			y =>
			{
				Assert.Equal("@f0_customField0_Key", y.Key);
				Assert.Equal(k0, y.Value);
			},
			y =>
			{
				Assert.Equal("@f0_customField0_Value", y.Key);
				Assert.Equal(v0, y.Value.AssertSome());
			},
			y =>
			{
				Assert.Equal("@f0_customField1_Key", y.Key);
				Assert.Equal(k1, y.Value);
			},
			y =>
			{
				Assert.Equal("@f0_customField1_Value", y.Key);
				Assert.Equal(v1, y.Value.AssertSome());
			}
		);
	}

	// GetQuery fails if two filters share a parameter name, and callers can't change the names used here (#758)
	[Fact]
	public void Called_Twice__Uses_Different_Parameter_Names()
	{
		// Arrange
		var (builder, v) = Setup();
		var field = Substitute.For<ICustomField>();
		field.Key.Returns(Rnd.Str);
		var customFields = ListF.Create((field, Compare.Equal, (object)Rnd.Str));

		// Act
		var result =
			from once in builder.AddWhereCustomFields(v.Parts, customFields)
			from twice in builder.AddWhereCustomFields(once, customFields)
			from query in new MySqlDbClient(Substitute.For<IAdapter>(), Substitute.For<ILoggerFactory>()).GetQuery(twice)
			select query.param;

		// Assert
		var param = result.AssertOk();
		Assert.Equal(4, param.Count);
	}
}
