# Jeebs.Services.Drivers.Drawing.Skia

Loads, resizes, crops and saves images using [SkiaSharp](https://github.com/mono/SkiaSharp).

## Install

```bash
dotnet add package Jeebs.Services.Drivers.Drawing.Skia --prerelease
```

This is a driver for [Jeebs.Services.Drawing](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Services.Drawing), which explains how to work with images. If you can't use native libraries, use [Jeebs.Services.Drivers.Drawing.Stb](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Services.Drivers.Drawing.Stb) instead.

## Usage

Register the driver, and take an `IImageDriver` where you need one:

```csharp
using Jeebs.Services.Drawing;
using Jeebs.Services.Drivers.Drawing.Skia;
using Microsoft.Extensions.DependencyInjection;

services.AddTransient<IImageDriver, ImageDriver>();
```

## Publishing

The native library for Linux is included. Publish with a runtime identifier, such as `dotnet publish -r linux-x64`. Without one, the native libraries for every platform are copied, which is about 470 MB.

## Links

- [All Jeebs packages](https://github.com/bfren/jeebs#packages)
- [Source code](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Services.Drivers.Drawing.Skia)
- [Changelog](https://github.com/bfren/jeebs/blob/main/CHANGELOG.md)
- [MIT licence](https://mit.bfren.dev/2013)
