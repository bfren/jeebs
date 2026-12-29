# Jeebs.Services.Drivers.Drawing.Stb

Loads, resizes, crops and saves images in managed code, with no native libraries, using [StbImageSharp](https://github.com/StbSharp/StbImageSharp) and [StbImageWriteSharp](https://github.com/StbSharp/StbImageWriteSharp).

## Install

```bash
dotnet add package Jeebs.Services.Drivers.Drawing.Stb --prerelease
```

This is a driver for [Jeebs.Services.Drawing](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Services.Drawing), which explains how to work with images. The alternative is [Jeebs.Services.Drivers.Drawing.Skia](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Services.Drivers.Drawing.Skia), which uses SkiaSharp.

## Usage

Register the driver, and take an `IImageDriver` where you need one:

```csharp
using Jeebs.Services.Drawing;
using Jeebs.Services.Drivers.Drawing.Stb;
using Microsoft.Extensions.DependencyInjection;

services.AddTransient<IImageDriver, ImageDriver>();
```

## Good to know

- Photos are turned the right way up, using the orientation the camera saved in the file.
- The quality setting only affects JPEG images. It is ignored for PNG.

## Links

- [All Jeebs packages](https://github.com/bfren/jeebs#packages)
- [Source code](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Services.Drivers.Drawing.Stb)
- [Changelog](https://github.com/bfren/jeebs/blob/main/CHANGELOG.md)
- [MIT licence](https://mit.bfren.dev/2013)
