namespace GamersCommunity.Core.LinkCards;

/// <summary>
/// Page whose <see cref="GameLinkCard"/> is wanted.
/// </summary>
public sealed record GameLinkCardRequest
{
    /// <summary>
    /// Path inside the game, e.g. <c>/players/{id}</c>.
    /// </summary>
    public string Path { get; init; } = string.Empty;
}
