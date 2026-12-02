// Jeebs: Rapid Application Development for .NET
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using System;

namespace Jeebs.Services.Drawing;

/// <summary>
/// Image wrapper - dispose it to free the image memory.
/// </summary>
public interface IImageWrapper : IDisposable
{
	/// <summary>
	/// Gets the image width.
	/// </summary>
	int Width { get; }

	/// <summary>
	/// Gets the image height.
	/// </summary>
	int Height { get; }

	/// <summary>
	/// Save image to the hard drive as a JPEG.
	/// </summary>
	/// <param name="path">Absolute path.</param>
	void Save(string path);

	/// <summary>
	/// Save image to the hard drive.
	/// </summary>
	/// <param name="path">Absolute path.</param>
	/// <param name="format">Image format.</param>
	void Save(string path, ImageFormat format);

	/// <summary>
	/// Return image as a JPEG byte array with quality 80.
	/// </summary>
	Result<byte[]> ToJpegByteArray();

	/// <summary>
	/// Return image as a JPEG byte array.
	/// </summary>
	/// <param name="quality">Image quality (0 - 100).</param>
	Result<byte[]> ToJpegByteArray(int quality);

	/// <summary>
	/// Return image as a PNG byte array.
	/// </summary>
	Result<byte[]> ToPngByteArray();

	/// <summary>
	/// Return image as a PNG byte array.
	/// </summary>
	/// <param name="quality">Image quality (0 - 100) - PNG is lossless, so the Skia and Stb drivers ignore it.</param>
	Result<byte[]> ToPngByteArray(int quality);

	/// <summary>
	/// Resize and crop an image to fill a mask of specified width and height.
	/// </summary>
	/// <param name="width">Mask width.</param>
	/// <param name="height">Mask height.</param>
	Result<IImageWrapper> ApplyMask(int width, int height);
}
