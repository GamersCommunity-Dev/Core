# Outings and requests on the profile page

A player's own profile page shows, for all their games together, the outings to come and the requests that wait for
their answer. The site never names a game: it asks each game where the player has a sheet.

1. The game implements `IGameAgendaProvider` on its own database and calls `services.AddGameAgenda<TProvider>()`.
2. It lists the resource in `game.json`: `{ "name": "Agenda", "private": ["ListMine", "Answer"] }`.
3. The site calls `ListMine`, prints the texts as they come (`en` required) and the times in the reader's time zone.
4. When the player accepts or declines a request, the site calls `Answer`, then reads the agenda again.

A game without this resource shows nothing on the profile page. A game that does not answer does not hide the others.

## Rules

- `ListMine` returns an empty agenda, not an error, to a player without a sheet.
- `Answer` goes through the same checks as the game's own page: the site proves nothing about the caller's rights.
- A request belongs here only when it is about an event. Applications and private messages have their own notifications.
