// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System.Collections.Generic;
using System.Threading.Tasks;
using Jeebs.Data.Common;
using Jeebs.WordPress.Entities.Ids;

namespace Jeebs.WordPress.Query;

/// <summary>
/// Query Terms - to enable testing of static functions.
/// </summary>
public interface IQueryTerms
{
	/// <summary>
	/// Execute Terms query.
	/// </summary>
	/// <typeparam name="T">Return Model type.</typeparam>
	/// <param name="db">IWpDb.</param>
	/// <param name="unitOfWork">IUnitOfWork.</param>
	/// <param name="opt">Function to return query options.</param>
	Task<Result<IEnumerable<T>>> ExecuteAsync<T>(IWpDb db, IUnitOfWork unitOfWork, GetTermsOptions opt)
		where T : IWithId<WpTermId, ulong>;
}
