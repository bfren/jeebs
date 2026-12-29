# Jeebs.Mvc

Adds controllers, alerts, menus and tag helpers to ASP.NET Core MVC apps.

## Install

```bash
dotnet add package Jeebs.Mvc --prerelease
```

It includes [Jeebs.Apps.Web](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Apps.Web), which starts the app. For users and signing in, add [Jeebs.Mvc.Auth](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Mvc.Auth).

## Controllers

`MvcController` has a `Log`, and `ProcessAsync`, which handles a `Result<T>`: on success it runs your function, and on failure it logs the reason and shows the error page.

```csharp
using Jeebs.Logging;
using Jeebs.Mvc;
using Jeebs.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc;

public sealed class BooksController(BookRepository books, ILog<BooksController> log) : MvcController(log)
{
	public Task<IActionResult> Show(BookId id) =>
		ProcessAsync(books.RetrieveAsync<Book>(id), book => View(book));

	[HttpPost, ValidateAntiForgeryToken]
	public Task<IActionResult> Delete(Book book) =>
		ProcessAsync(books.DeleteAsync(book), deleted =>
		{
			if (deleted)
			{
				TempData.AddSuccessAlert("The book has been deleted.");
			}
			else
			{
				TempData.AddErrorAlert("The book could not be deleted.");
			}

			return RedirectToAction("Index");
		});
}
```

To show error pages, add a controller that inherits from `ErrorController`:

```csharp
using Jeebs.Logging;

public sealed class ErrorController(ILog<ErrorController> log) :
	Jeebs.Mvc.Controllers.ErrorController(log);
```

It looks for a view named after the status code, such as `Views/Shared/Error/Error404.cshtml`, and then for `Views/Shared/Error/Default.cshtml`. The model is the `Failure`.

## Tag helpers

Turn them on in `_ViewImports.cshtml`:

```cshtml
@addTagHelper *, Jeebs.Mvc
```

| Tag | Shows |
| --- | --- |
| `<alerts />` | Messages added with `TempData.AddSuccessAlert()`, `AddInfoAlert()`, `AddWarningAlert()` or `AddErrorAlert()` |
| `<email to="..." />` | An email link, encoded to make it harder for spammers to collect |
| `<image src="/logo.png" alt="..." />` | An image from `wwwroot/img`, with a version added so that browsers load a changed file |
| `<nav-menu menu="..." />` | A menu, from a class that inherits from `Menu` |

`Jeebs.Mvc` has no CSS. The alerts use the classes `jeebs-alerts`, `jeebs-alert` and `jeebs-alert-Success` (or `Info`, `Warning` or `Error`).

## JSON results

Return an `Op` from an action to send JSON with `success`, `message` and `value`, and a status code to match:

```csharp
using Jeebs.Mvc;

var saved = Op.Create(42);
var failed = Op.Error("The book could not be saved.");
```

If the result is a failure with an exception, such as a failed query, the message is "Sorry, something went wrong." and the full failure is logged, so visitors don't see your SQL. To show something else, set your own message.

## Links

- [All Jeebs packages](https://github.com/bfren/jeebs#packages)
- [Source code](https://github.com/bfren/jeebs/tree/main/src/Jeebs.Mvc)
- [Changelog](https://github.com/bfren/jeebs/blob/main/CHANGELOG.md)
- [MIT licence](https://mit.bfren.dev/2013)
