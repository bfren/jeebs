// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System.Threading.Tasks;
using Jeebs.Data.Common;

namespace Jeebs.WordPress.CustomFields;

/// <summary>
/// Represents a CustomField, which are stored in the post_meta table.
/// </summary>
public interface ICustomField
{
	/// <summary>
	/// Gets the custom field key.
	/// </summary>
	string Key { get; }

	/// <summary>
	/// Hydrate this Custom Field using <see cref="IWpDb"/>, and <see cref="MetaDictionary"/>.
	/// </summary>
	/// <param name="db">IWpDb.</param>
	/// <param name="unitOfWork">IUnitOfWork.</param>
	/// <param name="meta">Meta Dictionary.</param>
	/// <param name="isRequired">Whether or not the field is required.</param>
	Task<Result<bool>> HydrateAsync(IWpDb db, IUnitOfWork unitOfWork, MetaDictionary meta, bool isRequired);
}

/// <inheritdoc/>
/// <typeparam name="T">Value type.</typeparam>
public interface ICustomField<out T> : ICustomField
{
	/// <summary>
	/// Gets the custom field value.
	/// </summary>
	T ValueObj { get; }
}
