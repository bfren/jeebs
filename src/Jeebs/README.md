# Jeebs

The core Jeebs library: logging and configuration types, immutable and paged lists, and helper functions. Every other Jeebs package except `Jeebs.Config` builds on it.

## Install

```bash
dotnet add package Jeebs --prerelease
```

Methods that can fail return `Result<T>` or `Maybe<T>` from [Wrap](https://github.com/bfren/wrap), not an exception or `null`.

## What's in it

| Namespace | Contents |
| --- | --- |
| `Jeebs` | Extension methods for strings, dates and results, and types such as `DateRange`, `Enumerated` and `MimeType` |
| `Jeebs.Collections` | `ImmutableList<T>`, `PagedList<T>` and `EnumeratedList<T>` |
| `Jeebs.Config` | Classes that hold the settings in `jeebsconfig.json` |
| `Jeebs.Functions` | Static helpers, such as `JsonF`, `EnumF`, `DateTimeF` and `TypeF` |
| `Jeebs.Logging` | `ILog` and `ILog<T>`, which the other packages log through |

## Examples

Change the case or form of a string:

```csharp
using Jeebs;

Console.WriteLine("number of doughnuts".ToPascalCase()); // NumberOfDoughnuts
Console.WriteLine("number of doughnuts".ToKebabCase());  // number-of-doughnuts
Console.WriteLine("doughnut".Pluralise(3));              // doughnuts
```

Convert to and from JSON:

```csharp
using Jeebs.Functions;
using Wrap.Extensions;

var json = JsonF.Serialise(new { Name = "Ben", Age = 42 }).UnwrapOr(JsonF.Empty);
Console.WriteLine(json); // {"name":"Ben","age":42}

var numbers = JsonF.Deserialise<int[]>("not json");
Console.WriteLine(numbers.Match(
	fOk: x => $"Read {x.Length} numbers.",
	fFail: _ => "That wasn't a list of numbers."
));
```

Split a list into pages:

```csharp
using Jeebs.Collections;

var page = Enumerable.Range(1, 95).ToPagedList(page: 2);
Console.WriteLine(page.Count);        // 10
Console.WriteLine(page.Values.Pages); // 10
```

Log through `ILog<T>`, which [Jeebs.Apps](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Apps) registers for you:

```csharp
using Jeebs.Logging;

public sealed class Greeter(ILog<Greeter> log)
{
	public void Greet(string name) =>
		log.Inf("Hello, {Name}!", name);
}
```

## Links

- [All Jeebs packages](https://github.com/bfren/jeebs#packages)
- [Source code](https://github.com/bfren/jeebs/tree/main/src/Jeebs)
- [Changelog](https://github.com/bfren/jeebs/blob/main/CHANGELOG.md)
- [MIT licence](https://mit.bfren.dev/2013)
