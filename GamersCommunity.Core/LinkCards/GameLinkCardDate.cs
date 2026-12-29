namespace GamersCommunity.Core.LinkCards;

/// <summary>
/// Moment a page is about.
/// </summary>
/// <param name="At">UTC.</param>
/// <param name="Color">Color of the calendar page the site draws, as <c>#rrggbb</c>.</param>
public sealed record GameLinkCardDate(DateTime At, string? Color = null);
