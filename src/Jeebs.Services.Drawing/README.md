# Jeebs.Services.Drawing

Interfaces for loading, resizing, cropping and saving images, without tying your code to one image library.

## Install

```bash
dotnet add package Jeebs.Services.Drawing --prerelease
```

This package can't read an image by itself. Install a driver, which brings this package with it:

| Driver | Choose it for |
| --- | --- |
| [Jeebs.Services.Drivers.Drawing.Skia](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Services.Drivers.Drawing.Skia) | SkiaSharp, which uses native libraries |
| [Jeebs.Services.Drivers.Drawing.Stb](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Services.Drivers.Drawing.Stb) | Managed code only, with no native libraries to publish |

## Usage

Take an `IImageDriver` in your class. This one makes a 200 x 200 thumbnail:

```csharp
using Jeebs.Services.Drawing;
using Wrap;
using Wrap.Extensions;

public sealed class Thumbnails(IImageDriver driver)
{
	public Result<byte[]> Create(string path) =>
		driver.FromFile(path)
			.Bind(image => { using (image) { return image.ApplyMask(200, 200); } })
			.Bind(thumb => { using (thumb) { return thumb.ToJpegByteArray(); } });
}
```

- `ApplyMask` resizes the image to fill the size you ask for, and crops what doesn't fit, so it is never stretched. Set the width or height to 0 to work it out from the other and keep the whole image.
- Dispose every image, including the one `ApplyMask` returns, to free its memory.
- Images can be saved as JPEG or PNG.
- If the sizes come from a user, check them first: a very large size uses a lot of memory.

## Links

- [All Jeebs packages](https://github.com/bfren/jeebs#packages)
- [Source code](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Services.Drawing)
- [Changelog](https://github.com/bfren/jeebs/blob/main/CHANGELOG.md)
- [MIT licence](https://mit.bfren.dev/2013)
