// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System;
using Jeebs.Data.Map;

namespace Jeebs.Data.Query.Exceptions;

/// <inheritdoc cref="QueryBuilderException{TTable}"/>
public class UnableToGetColumnFromExpressionException<TTable> : QueryBuilderException<TTable>
	where TTable : ITable
{
	/// <inheritdoc/>
	public UnableToGetColumnFromExpressionException() { }

	/// <inheritdoc/>
	public UnableToGetColumnFromExpressionException(string message) : base(message) { }

	/// <inheritdoc/>
	public UnableToGetColumnFromExpressionException(string message, Exception inner) : base(message, inner) { }
}
