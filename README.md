# RSS Feed

> ⚠️ **Important:** Use this module at your own risk. See the **Disclaimer** section below.

A flow step module for the [Decisions](https://decisions.com) platform that reads RSS and Atom feeds and exposes their content as strongly-typed data inside flows.

## Features

- **Broad format support** — handles RSS 0.91, 0.92, 1.0, 2.0, Atom 0.3, and Atom 1.0 via [CodeHollow.FeedReader](https://github.com/codehollow/FeedReader).
- **Read feed items** — fetch all items from a feed URL and return them as a typed `RssFeedItem[]` array, ready for iteration in flows.
- **Limit results** — optionally cap the number of returned items with a *Max Items* input.
- **Read feed metadata** — retrieve channel-level information (title, description, language, last updated, image URL, feed type) without fetching individual items.
- **Combined output** — optionally include feed channel metadata alongside items in a single *Read RSS Feed* step, avoiding a second round-trip.
- **No Results outcome** — optionally route flows down a dedicated path when a feed returns zero items.
- **Error outcome** — all steps expose an *Error* path with a descriptive message, so failures can be handled gracefully in flows.
- **Configurable timeout** — per-step request timeout in seconds (default 30).
- **SSL error bypass** — option to ignore certificate errors for internal or self-signed feeds.

## Data Types

Two globally-registered types are provided by this module:

### `RssFeedItem`

| Property | Type | Description |
|---|---|---|
| Title | String | Item headline. |
| Link | String | URL of the item. |
| Description | String | Short summary or RSS `<description>`. |
| Content | String | Full content, if available (`<content:encoded>` or Atom `<content>`). |
| PublishingDate | DateTime? | Parsed publish date. |
| Author | String | Author name. |
| Categories | String[] | Tags or category names. |
| Id | String | Item GUID or Atom `<id>`. |

### `RssFeedInfo`

| Property | Type | Description |
|---|---|---|
| Title | String | Channel title. |
| Link | String | Channel home URL. |
| Description | String | Channel description. |
| Language | String | Language code, e.g. `en-us`. |
| LastUpdated | DateTime? | `<lastBuildDate>` or Atom `<updated>`. |
| ImageUrl | String | Feed logo URL, if present. |
| FeedType | String | Format string: `Rss_2_0`, `Atom_1_0`, etc. |

## Requirements

- Decisions 9.21 or later

## Installation

### Option 1: Install Pre-built Module
1. Download the compiled module (`.zip` file)
2. Log into the Decisions Portal
3. Navigate to **System > Administration > Features**
4. Click **Install Module**
5. Upload the `.zip` file
6. Restart the Decisions service if prompted

### Option 2: Build from Source
See the [Building from Source](#building-from-source) section below.

## Steps

Once installed, both steps appear in the flow designer under **Integration > RSS**.

### Read RSS Feed

Fetches items from a feed URL and returns them as a `RssFeedItem[]` array.

**Step settings:**

| Setting | Default | Description |
|---|---|---|
| Timeout (seconds) | `30` | Maximum time to wait for the feed server to respond. |
| Ignore SSL Errors | `false` | When enabled, certificate errors are ignored. Useful for internal or self-signed feeds. |
| Include Feed Info in Done Outcome | `false` | When enabled, the *Done* outcome also outputs a `RssFeedInfo` object alongside the items array, avoiding a separate *Get RSS Feed Info* step. |
| Show Outcome for No Results | `false` | When enabled, adds a *No Results* exit path that is taken when the feed returns zero items. |

**Inputs:**

| Name | Type | Description |
|---|---|---|
| Feed URL | String | The URL of the RSS or Atom feed. |
| Max Items | Int (optional) | Maximum number of items to return. Ignored by default — wire it up to apply a limit. |

**Outcomes:**

| Outcome | Output | Description |
|---|---|---|
| Done | `RssFeedItem[]` Feed Items | Feed parsed successfully. Also outputs `RssFeedInfo` Feed Info when *Include Feed Info in Done Outcome* is enabled. |
| No Results | — | Feed returned zero items. Only present when *Show Outcome for No Results* is enabled. |
| Error | `String` Error Message | An exception occurred (network error, invalid feed, etc.). |

---

### Get RSS Feed Info

Fetches channel-level metadata from a feed URL without returning individual items.

**Step settings:**

| Setting | Default | Description |
|---|---|---|
| Timeout (seconds) | `30` | Maximum time to wait for the feed server to respond. |
| Ignore SSL Errors | `false` | When enabled, certificate errors are ignored. |

**Inputs:**

| Name | Type | Description |
|---|---|---|
| Feed URL | String | The URL of the RSS or Atom feed. |

**Outcomes:**

| Outcome | Output | Description |
|---|---|---|
| Done | `RssFeedInfo` Feed Info | Feed metadata retrieved successfully. |
| Error | `String` Error Message | An exception occurred. |

## Building from Source

### Prerequisites
- .NET 10.0 SDK or higher
- `CreateDecisionsModule` Global Tool (installed automatically during build)
- Decisions Platform SDK (NuGet package: `DecisionsSDK`)

### Build Steps

#### On Linux/macOS:
```bash
chmod +x build_module.sh
./build_module.sh
```

#### On Windows (PowerShell):
```powershell
.\build_module.ps1
```

#### Manual Build:
```bash
dotnet build build.proj
dotnet msbuild build.proj -t:build_module
```

### Build Output
The build creates `Decisions.RssFeed.zip` in the root directory. Upload it directly to Decisions via **System > Administration > Features**.

## Disclaimer

This module is provided "as is" without warranties of any kind. Use it at your own risk. The authors, maintainers, and contributors disclaim all liability for any direct, indirect, incidental, special, or consequential damages, including data loss or service interruption, arising from the use of this software.

**Important Notes:**
- Always test in a non-production environment first
- This module is not officially supported by Decisions

## Third-Party Notices

This module ships [CodeHollow.FeedReader](https://github.com/codehollow/FeedReader) — MIT License, Copyright (c) 2017 Armin Reiter.

## License

[MIT](LICENSE)
