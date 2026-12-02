// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

namespace Jeebs.Services.Drawing.Geometry;

/// <summary>
/// Size.
/// </summary>
/// <param name="Width">Width.</param>
/// <param name="Height">Height.</param>
public readonly record struct Size(int Width, int Height)
{
	/// <summary>
	/// Gets a rectangle of the current <see cref="Width"/> and <see cref="Height"/>.
	/// </summary>
	public Rectangle AsRectangle =>
		new(0, 0, Width, Height);

	/// <summary>
	/// Gets the ratio of Width / Height.
	/// </summary>
	public double Ratio =>
		(double)Width / Height;
}
