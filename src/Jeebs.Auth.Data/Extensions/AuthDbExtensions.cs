// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System.Data;
using System.Threading.Tasks;
using Jeebs.Data.Common;

namespace Jeebs.Auth.Data;

/// <summary>
/// Extension methods for <see cref="IAuthDb"/> objects.
/// </summary>
internal static class AuthDbExtensions
{
	/// <summary>
	/// Delete every user/role relationship whose <paramref name="column"/> holds the ID of
	/// <paramref name="model"/>.
	/// </summary>
	/// <typeparam name="TModel">User or role model type.</typeparam>
	/// <param name="db">IAuthDb.</param>
	/// <param name="column">Name of the user role table's user ID or role ID column.</param>
	/// <param name="model">User or role whose relationships will be deleted.</param>
	/// <param name="unitOfWork">Unit of Work.</param>
	/// <returns>True if any relationships were deleted, false if there were none, or a failure.</returns>
	internal static Task<Result<bool>> DeleteUserRolesAsync<TModel>(
		this IAuthDb db,
		string column,
		TModel model,
		IUnitOfWork unitOfWork
	)
		where TModel : IWithId =>
		db.ExecuteAsync(
			$"DELETE FROM {db.Client.Escape(db.UserRole)} " +
			$"WHERE {db.Client.Escape(column)} = {db.Client.GetParamRef(nameof(IWithId.Id))}",
			model,
			CommandType.Text,
			unitOfWork
		);
}
