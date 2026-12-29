// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System.Threading.Tasks;
using Jeebs.Auth.Data.Entities;
using Jeebs.Auth.Data.Ids;
using Jeebs.Data.Common;
using Jeebs.Logging;

namespace Jeebs.Auth.Data;

/// <inheritdoc cref="IAuthRoleRepository"/>
public sealed class AuthRoleRepository : Repository<AuthRoleEntity, AuthRoleId>, IAuthRoleRepository
{
	/// <summary>
	/// Gets the IAuthDb.
	/// </summary>
	private new IAuthDb Db { get; init; }

	/// <summary>
	/// Inject dependencies.
	/// </summary>
	/// <param name="db">IAuthDb.</param>
	/// <param name="log">ILog.</param>
	public AuthRoleRepository(IAuthDb db, ILog<AuthRoleRepository> log) : base(db, log) =>
		Db = db;

	/// <inheritdoc/>
	public Task<Result<AuthRoleId>> CreateAsync(string name) =>
		CreateAsync(new AuthRoleEntity { Name = name });

	/// <inheritdoc/>
	/// <remarks>
	/// The role's user/role relationships are deleted as well, but only if the role is.
	/// </remarks>
	public override Task<Result<bool>> DeleteAsync<TModel>(TModel model, IUnitOfWork unitOfWork) =>
		// the role goes first: an old version deletes nothing and returns false, so its relationships must stay
		base.DeleteAsync(model, unitOfWork).BindAsync(deleted => deleted switch
		{
			true =>
				Db.DeleteUserRolesAsync(Db.UserRole.RoleId, model, unitOfWork).MapAsync(_ => true),

			false =>
				R.False.AsTask()
		});
}
