namespace GamersCommunity.Core.LinkCards;

/// <summary>
/// What stands for a page of a game wherever its link is shared: the chats of the site, Discord and the like. Texts
/// are keyed by language code: <c>en</c> is required and used when the reader's language is missing.
/// </summary>
public sealed record GameLinkCard
{
    /// <summary>
    /// Kind of page, e.g. "Player sheet".
    /// </summary>
    public IReadOnlyDictionary<string, string> Kind { get; init; } = new Dictionary<string, string>();

    public string Title { get; init; } = string.Empty;

    /// <summary>
    /// Muted end of the title, e.g. <c>#4412</c>.
    /// </summary>
    public string? Suffix { get; init; }

    /// <summary>
    /// Color of the title, as <c>#rrggbb</c>.
    /// </summary>
    public string? Accent { get; init; }

    /// <summary>
    /// Absolute address of the picture. Other sites do not show SVG files.
    /// </summary>
    public string? ImageUrl { get; init; }

    /// <summary>
    /// Line under the title, as plain text.
    /// </summary>
    public IReadOnlyDictionary<string, string>? Line { get; init; }

    /// <summary>
    /// Short facts, the most telling first.
    /// </summary>
    public IReadOnlyList<IReadOnlyDictionary<string, string>> Facts { get; init; } = [];
}
