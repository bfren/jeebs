// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

namespace Jeebs.Services.Drawing.Geometry;

/// <summary>
/// Rectangle.
/// </summary>
/// <param name="X">X co-ordinate.</param>
/// <param name="Y">Y co-ordinate.</param>
/// <param name="Width">Rectangle width.</param>
/// <param name="Height">Rectangle height.</param>
public readonly record struct Rectangle(int X, int Y, int Width, int Height)
{
	/// <summary>
	/// Gets the ratio of Width / Height.
	/// </summary>
	public double Ratio =>
		(double)Width / Height;
}
