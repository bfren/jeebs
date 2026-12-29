# Jeebs.Cqrs

A small implementation of CQRS (Command Query Responsibility Segregation): commands that change something and queries that return something, each with its own handler, sent through one dispatcher.

## Install

```bash
dotnet add package Jeebs.Cqrs --prerelease
```

Handlers return `Result<T>` from [Wrap](https://github.com/bfren/wrap), so a failure is a value, not an exception.

## Usage

Define a query or command as a record, with a handler for it:

```csharp
using Jeebs.Cqrs;
using Wrap;

public sealed record class SayHelloQuery(string Name) : Query<string>;

public sealed class SayHelloHandler : QueryHandler<SayHelloQuery, string>
{
	public override Task<Result<string>> HandleAsync(SayHelloQuery query) =>
		R.Wrap($"Hello, {query.Name}!").AsTask();
}

public sealed record class DeleteUserCommand(long UserId) : Command;

public sealed class DeleteUserHandler : CommandHandler<DeleteUserCommand>
{
	public override Task<Result<bool>> HandleAsync(DeleteUserCommand command) =>
		R.True.AsTask();
}
```

Register the dispatcher and every handler with `AddCqrs()`, then send queries and commands with `IDispatcher`:

```csharp
using Jeebs.Cqrs;
using Microsoft.Extensions.DependencyInjection;
using Wrap.Extensions;

var (app, log) = Jeebs.Apps.Host.Create(args, (_, services) => services.AddCqrs());
var dispatcher = app.Services.GetRequiredService<IDispatcher>();

var hello = await dispatcher.SendAsync(new SayHelloQuery("Ben")).UnwrapOrAsync("Nothing to say.");
var deleted = await dispatcher.SendAsync(new DeleteUserCommand(42));
```

This example starts the app with [Jeebs.Apps](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Apps). Without it, register an `ILog<Dispatcher>` yourself, because the dispatcher needs one.

## Good to know

- `AddCqrs()` only finds handlers that inherit directly from `QueryHandler<TQuery, TResult>` or `CommandHandler<TCommand>`.
- Handlers are transient, so they can take other services in their constructors.
- Sending something that has no handler returns a failure.

## Links

- [All Jeebs packages](https://github.com/bfren/jeebs#packages)
- [Source code](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Cqrs)
- [Changelog](https://github.com/bfren/jeebs/blob/main/CHANGELOG.md)
- [MIT licence](https://mit.bfren.dev/2013)
