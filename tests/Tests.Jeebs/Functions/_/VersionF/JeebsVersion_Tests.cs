// Jeebs: Unit Tests
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2013

namespace Jeebs.Functions.VersionF_Tests;

public class JeebsVersion_Tests
{
	[Fact]
	public async Task Matches_Version_File_Without_Newline_Or_Commit()
	{
		// Arrange
		using var stream = typeof(JeebsVersion_Tests).Assembly.GetManifestResourceStream("Jeebs.Version")!;
		using var reader = new StreamReader(stream);
		var expected = (await reader.ReadToEndAsync(TestContext.Current.CancellationToken)).Trim();

		// Act
		var result = VersionF.JeebsVersion;

		// Assert
		Assert.Equal(expected, result);
	}
}
