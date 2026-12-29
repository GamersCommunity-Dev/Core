namespace GamersCommunity.Core.Agenda;

/// <summary>
/// Something the player will do at a given time. Texts are keyed by language code: <c>en</c> is required and used
/// when the reader's language is missing.
/// </summary>
public sealed record GameOuting
{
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
    /// Where the player stands, e.g. signed up or on the waiting list.
    /// </summary>
    public IReadOnlyDictionary<string, string> Status { get; init; } = new Dictionary<string, string>();

    /// <summary>
    /// The player takes part for sure. False while something is still pending.
    /// </summary>
    public bool Confirmed { get; init; }

    /// <summary>
    /// Page to open, relative to the game, e.g. <c>/events/{id}</c>.
    /// </summary>
    public string Path { get; init; } = string.Empty;
}
