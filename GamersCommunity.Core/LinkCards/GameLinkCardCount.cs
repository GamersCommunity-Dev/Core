namespace GamersCommunity.Core.LinkCards;

/// <summary>
/// Number shown with an icon on the site, and after its label where there is no icon.
/// </summary>
/// <param name="Icon">Name the front of the game knows, e.g. <c>tank</c>.</param>
/// <param name="Label">What is counted, by language code.</param>
/// <param name="Text">e.g. <c>1 / 2</c>.</param>
public sealed record GameLinkCardCount(string Icon, IReadOnlyDictionary<string, string> Label, string Text);
