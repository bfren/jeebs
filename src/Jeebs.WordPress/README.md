# Jeebs.WordPress

Reads posts, terms and attachments straight from a WordPress database, so you can show WordPress content in a .NET app.

## Install

```bash
dotnet add package Jeebs.WordPress --prerelease
```

It connects to MySQL or MariaDB, and doesn't need WordPress to be running or use its API.

## Set up

**1. Add the settings.** `blog` is a name you choose. The connection string holds a password, so the best place for it is `jeebsconfig-secrets.json`, kept out of source control:

```json
{
  "jeebs": {
    "app": {
      "name": "My Site"
    },
    "db": {
      "default": "wordpress",
      "connections": {
        "wordpress": {
          "connectionString": "Server=localhost;Database=wordpress;User ID=app;Password=your-password"
        }
      }
    },
    "wp": {
      "blog": {
        "db": "wordpress",
        "tablePrefix": "wp_",
        "uploadsUrl": "https://example.com/wp-content/uploads",
        "uploadsPath": "/var/www/html/wp-content/uploads"
      }
    }
  }
}
```

**2. Describe the WordPress site.** Each site has its own entity types, so an app can use several sites at once:

```csharp
using Jeebs.Config.Db;
using Jeebs.Config.WordPress;
using Jeebs.Data.Common;
using Jeebs.Logging;
using Jeebs.WordPress;
using Jeebs.WordPress.Entities;
using Jeebs.WordPress.Enums;
using Microsoft.Extensions.Options;

public sealed record class BlogConfig : WpConfig;

public sealed record class Comment : WpCommentEntity;
public sealed record class CommentMeta : WpCommentMetaEntity;
public sealed record class Link : WpLinkEntity;
public sealed record class Opt : WpOptionEntity;
public sealed record class Post : WpPostEntity;
public sealed record class PostMeta : WpPostMetaEntity;
public sealed record class Term : WpTermEntity;
public sealed record class TermMeta : WpTermMetaEntity;
public sealed record class TermRelationship : WpTermRelationshipEntity;
public sealed record class TermTaxonomy : WpTermTaxonomyEntity;
public sealed record class User : WpUserEntity;
public sealed record class UserMeta : WpUserMetaEntity;

public sealed class Blog(
	IDbClient client, IOptions<DbConfig> dbConfig, IOptions<BlogConfig> wpConfig, ILog<Blog> log
) : Wp<
	BlogConfig, Comment, CommentMeta, Link, Opt, Post, PostMeta,
	Term, TermMeta, TermRelationship, TermTaxonomy, User, UserMeta
>(client, dbConfig, wpConfig, log)
{
	public static readonly PostType Event = new("event");
	public static readonly Taxonomy Venue = new("venue");

	public override void RegisterCustomPostTypes() =>
		PostType.AddCustomPostType(Event);

	public override void RegisterCustomTaxonomies() =>
		Taxonomy.AddCustomTaxonomy(Venue);
}
```

If the site has no custom post types or taxonomies, leave those two methods empty.

**3. Register it**, using the name from the settings:

```csharp
using Jeebs.WordPress;

services.AddWordPressInstance("blog").Using<Blog, BlogConfig>(configuration);
```

## Get posts

Create a model with only the properties you need. The names must match those in the WordPress entity:

```csharp
using Jeebs.WordPress;
using Jeebs.WordPress.CustomFields;
using Jeebs.WordPress.Entities;

public record class PostModel : WpPostEntityWithId
{
	public string Title { get; init; } = string.Empty;
	public string Content { get; init; } = string.Empty;
}

public sealed record class EventModel : PostModel
{
	// Custom fields need the post's meta
	public MetaDictionary Meta { get; init; } = [];
	public SpeakerField? Speaker { get; init; }

	public TermList Venues { get; init; } = new(Blog.Venue);
}

public sealed class SpeakerField() : TextCustomField("speaker");
```

Then query for it, changing only the options you need:

```csharp
using Jeebs.WordPress.ContentFilters;

// The latest posts, with the content cut down to an excerpt
var posts = await blog.Db.Query.PostsAsync<PostModel>(
	opt => opt with { Maximum = 5 },
	GenerateExcerpt.Create()
);

// The second page of events that mention music
var events = await blog.Db.Query.PostsAsync<EventModel>(2, opt => opt with
{
	Type = Blog.Event,
	SearchText = "music"
});
```

Only published posts are returned unless you set `Status`, and no more than 10 unless you set `Maximum`.

Posts protected with a password are left out. To get them too, set `IncludeProtected`. Their content is returned without checking the password, so your app must decide who can see it. To tell which posts are protected, add `public string Password { get; init; } = string.Empty;` to your model: it is empty for the others. It is also empty for a revision of a protected post, so check the password of the revision's parent. Don't add it to the site's `Post : WpPostEntity` type, or creating the WordPress instance fails. Attachment custom fields always load their file, even if it is protected itself.

`PostsMetaAsync` also returns only the custom fields of published posts, unless you set its own `Status`. Use `Status = M.None` for posts of any status. Attachments and revisions have the status `PostStatus.Inherit`, whatever the status of the post they belong to, so asking for it can return the custom fields of a draft's files and revisions, and of a protected post's files.

It leaves out the custom fields of protected posts and their revisions too, unless you set its own `IncludeProtected`.

## Good to know

- `TermsAsync` gets categories, tags and custom taxonomies, and `AttachmentsAsync` gets files.
- There is a field type to inherit from for each kind of custom field: `TextCustomField`, `TermCustomField`, `FileCustomField` and `AttachmentCustomField`.
- An optional custom field should be nullable, as `Speaker` is above. If a field that isn't nullable is missing from a post, the query fails.
- WordPress can leave a date as `0000-00-00 00:00:00`, such as `PublishedOnGmt` on a draft. It is read as `DateTime.MinValue`. Don't save that back to the database, or WordPress will see a date in the year 1.
- Results are cached if `jeebs:db:queryCacheSeconds` is set. A model with a `TermList` is only cached if it has a parameterless constructor.

## Links

- [All Jeebs packages](https://github.com/bfren/jeebs#packages)
- [Source code](https://github.com/bfren/jeebs/tree/main/src/Jeebs.WordPress)
- [Changelog](https://github.com/bfren/jeebs/blob/main/CHANGELOG.md)
- [MIT licence](https://mit.bfren.dev/2013)
