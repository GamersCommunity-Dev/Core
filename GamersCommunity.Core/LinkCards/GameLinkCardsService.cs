using GamersCommunity.Core.Enums;
using GamersCommunity.Core.Exceptions;
using GamersCommunity.Core.Rabbit;
using GamersCommunity.Core.Serialization;
using GamersCommunity.Core.Services;

namespace GamersCommunity.Core.LinkCards;

/// <summary>
/// Exposes the game's <see cref="IGameLinkCardProvider"/> to the site and to the Gateway.
/// </summary>
public sealed class GameLinkCardsService(IGameLinkCardProvider provider) : IBusService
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
        return JsonSafe.Serialize(await provider.FindAsync(request.Path, message, ct)
            ?? throw new NotFoundException("LINK_CARD_NOT_FOUND", "This page has no card"));
    }
}
