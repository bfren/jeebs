// Jeebs: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

using Jeebs.Services.Drawing;

namespace Jeebs.Services.Drivers.Drawing.Stb.ImageWrapper_Tests;

public class Save_Tests
{
	[Fact]
	public void Unsupported_Format__Throws_ArgumentOutOfRangeException__Writes_No_File()
	{
		// Arrange
		var path = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
		using var wrapper = new ImageWrapper(new byte[4], 1, 1);

		// Act
		void action() => wrapper.Save(path, ImageFormat.Unsupported);

		// Assert
		try
		{
			_ = Assert.Throws<ArgumentOutOfRangeException>(action);
			Assert.False(File.Exists(path));
		}
		finally
		{
			File.Delete(path);
		}
	}
}
