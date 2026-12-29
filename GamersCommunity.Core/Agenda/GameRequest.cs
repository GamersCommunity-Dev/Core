namespace GamersCommunity.Core.Agenda;

/// <summary>
/// A request the player accepts or declines from their profile page. Texts are keyed by language code: <c>en</c> is
/// required and used when the reader's language is missing.
/// </summary>
public sealed record GameRequest
{
    /// <summary>
    /// Sent back in <see cref="GameAgendaAnswer"/>.
    /// </summary>
    public Guid PublicId { get; init; }

    public IReadOnlyDictionary<string, string> Title { get; init; } = new Dictionary<string, string>();

    public IReadOnlyDictionary<string, string>? Details { get; init; }

    /// <summary>
    /// UTC.
    /// </summary>
    public DateTime Begin { get; init; }

    /// <summary>
    /// UTC.
    /// </summary>
    public DateTime End { get; init; }

    /// <summary>
    /// Page that helps to decide, relative to the game.
    /// </summary>
    public string Path { get; init; } = string.Empty;

    /// <summary>
    /// Text of the button that opens <see cref="Path"/>.
    /// </summary>
    public IReadOnlyDictionary<string, string> PathLabel { get; init; } = new Dictionary<string, string>();
}
