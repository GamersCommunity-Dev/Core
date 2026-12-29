# Link cards

A link to a page of a game becomes a card: in the chats of the site, and on Discord and the like. The game describes
its pages once, on its server, and nothing outside its repository knows them.

1. The game implements `IGameLinkCardProvider` on its own database and calls `services.AddGameLinkCards<TProvider>()`.
2. It lists the resource in `game.json`: `{ "name": "LinkCards", "public": ["Get"] }`.
3. The front of the game asks `LinkCards/actions/Get` with `{ "path": "/players/{id}" }`, the path inside the game.
4. The Gateway asks the same thing, always as a visitor, for the page it serves to link preview robots.

## Rules

- `FindAsync` applies the same checks as the page. A card reserved to some players is refused with a 403: whoever asks
  shows a neutral card, without the title.
- `null` means that the page has no card of its own.
- Names, titles and lines are plain text, never HTML nor Markdown: whoever shows the card escapes them.
- `LineHtml` is the only exception: rich text already sanitized by `RichHtml`. `Line` is then filled for you.
- `Date` is UTC and written by whoever shows the card, in the reader's own time. Do not write a date in a text.
- `ImageUrl` is a PNG, JPEG, GIF, WebP or AVIF file. Discord does not list SVG among the formats it shows.
