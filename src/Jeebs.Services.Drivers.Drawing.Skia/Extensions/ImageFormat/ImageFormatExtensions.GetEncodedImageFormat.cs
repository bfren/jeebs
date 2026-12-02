// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Jeebs.Services.Drawing;
using SkiaSharp;

namespace Jeebs.Services.Drivers.Drawing.Skia;

public static partial class ImageFormatExtensions
{
	/// <summary>
	/// Return the <see cref="SKEncodedImageFormat"/> equivalent of an <see cref="ImageFormat"/>.
	/// </summary>
	/// <param name="this">ImageFormat.</param>
	/// <exception cref="UnsupportedImageFormatException"></exception>
	public static SKEncodedImageFormat GetEncodedImageFormat(this ImageFormat @this) =>
		@this switch
		{
			ImageFormat.Jpeg =>
				SKEncodedImageFormat.Jpeg,

			ImageFormat.Png =>
				SKEncodedImageFormat.Png,

			_ =>
				throw new UnsupportedImageFormatException($"{@this} is not a supported image format.")
		};
}
