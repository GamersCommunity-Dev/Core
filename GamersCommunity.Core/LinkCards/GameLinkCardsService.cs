using System.Net;
using System.Text.RegularExpressions;
using GamersCommunity.Core.Enums;
using GamersCommunity.Core.Exceptions;
using GamersCommunity.Core.Rabbit;
using GamersCommunity.Core.Serialization;
using GamersCommunity.Core.Services;

namespace GamersCommunity.Core.LinkCards;

/// <summary>
/// Exposes the game's <see cref="IGameLinkCardProvider"/> to the site and to the Gateway.
/// </summary>
public sealed partial class GameLinkCardsService(IGameLinkCardProvider provider) : IBusService
{
    public const string ResourceName = "LinkCards";

    public const string GetAction = "Get";

    BusServiceTypeEnum IBusService.Type => BusServiceTypeEnum.DATA;

    public string Resource => ResourceName;

    public async Task<string> HandleAsync(BusMessage message, CancellationToken ct = default)
    {
        if (!string.Equals(message.Action, GetAction, StringComparison.OrdinalIgnoreCase))
            throw new InternalServerErrorException("ACTION_NOT_IMPLEMENTED", $"Action {message.Action} not implemented");

        var request = RequestPayload.Require<GameLinkCardRequest>(message);
        var card = await provider.FindAsync(request.Path, message, ct)
            ?? throw new NotFoundException("LINK_CARD_NOT_FOUND", "This page has no card");
        if (card.LineHtml is { } html)
            card = card with { Line = ToPlainText(html) is { Length: > 0 } text ? new Dictionary<string, string> { ["en"] = text } : null };
        return JsonSafe.Serialize(card);
    }

    /// <summary>
    /// A word may change color halfway, so only the tags that start a line leave a space.
    /// </summary>
    private static string ToPlainText(string html) =>
        Spaces().Replace(WebUtility.HtmlDecode(AnyTag().Replace(LineTag().Replace(html, " "), "")), " ").Trim();

    [GeneratedRegex("</?(?:p|br|ul|ol|li|h2|h3)\\b[^>]*>", RegexOptions.IgnoreCase)]
    private static partial Regex LineTag();

    [GeneratedRegex("<[^>]+>")]
    private static partial Regex AnyTag();

    [GeneratedRegex("\\s+")]
    private static partial Regex Spaces();
}
