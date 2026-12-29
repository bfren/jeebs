// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System.Threading.Tasks;
using Jeebs.Auth.Data.Entities;
using Jeebs.Auth.Data.Ids;
using Jeebs.Data.Common;

namespace Jeebs.Auth.Data;

/// <summary>
/// Auth Role Repository.
/// </summary>
/// <remarks>
/// Deleting a role also deletes its user/role relationships, in the same unit of work.
/// </remarks>
public interface IAuthRoleRepository : IRepository<AuthRoleEntity, AuthRoleId>
{
	/// <summary>
	/// Create a new Role.
	/// </summary>
	/// <param name="name">Role name.</param>
	/// <returns>New Role ID.</returns>
	Task<Result<AuthRoleId>> CreateAsync(string name);
}
