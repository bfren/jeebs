// Jeebs: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System.Data;
using Jeebs.Auth.Data.Entities;
using Jeebs.Auth.Data.Tables;
using Jeebs.Data.Common;

namespace Jeebs.Auth.Data.AuthDbExtensions_Tests;

public class DeleteUserRolesAsync_Tests
{
	[Fact]
	public async Task Uses_Client_To_Escape_Query__Executes_With_Model_And_UnitOfWork()
	{
		// Arrange
		var table = new AuthUserRoleTable();
		var client = Substitute.For<IAuthDbClient>();
		client.Escape(table).Returns("[table]");
		client.Escape(table.RoleId).Returns("[column]");
		client.GetParamRef("Id").Returns("$Id");
		var db = Substitute.For<IAuthDb>();
		db.Client.Returns(client);
		db.UserRole.Returns(table);
		var role = new AuthRoleEntity();
		var unitOfWork = Substitute.For<IUnitOfWork>();

		// Act
		_ = await db.DeleteUserRolesAsync(table.RoleId, role, unitOfWork);

		// Assert
		await db.Received(1).ExecuteAsync(
			"DELETE FROM [table] WHERE [column] = $Id", role, CommandType.Text, unitOfWork
		);
	}
}
