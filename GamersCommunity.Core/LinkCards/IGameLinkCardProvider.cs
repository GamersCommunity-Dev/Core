using GamersCommunity.Core.Rabbit;

namespace GamersCommunity.Core.LinkCards;

/// <summary>
/// Describes the pages of one game, on the game's own database.
/// </summary>
public interface IGameLinkCardProvider
{
    /// <summary>
    /// Card of a page, or null when the path is not a page with a card. Throws the same refusals as the page itself
    /// (404, 403): the caller of <paramref name="message"/> is often a visitor without an account.
    /// </summary>
    Task<GameLinkCard?> FindAsync(string path, BusMessage message, CancellationToken ct = default);
}
