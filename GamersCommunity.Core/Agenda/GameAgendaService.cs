using GamersCommunity.Core.Enums;
using GamersCommunity.Core.Exceptions;
using GamersCommunity.Core.Rabbit;
using GamersCommunity.Core.Serialization;
using GamersCommunity.Core.Services;

namespace GamersCommunity.Core.Agenda;

/// <summary>
/// Exposes the game's <see cref="IGameAgendaProvider"/> to the site, through the Gateway.
/// </summary>
public sealed class GameAgendaService(IGameAgendaProvider provider) : IBusService
{
    BusServiceTypeEnum IBusService.Type => BusServiceTypeEnum.DATA;

    public string Resource => "Agenda";

    public async Task<string> HandleAsync(BusMessage message, CancellationToken ct = default)
    {
        switch (message.Action?.ToUpperInvariant())
        {
            case "LISTMINE":
                return JsonSafe.Serialize(await provider.ListAsync(message, ct));

            case "ANSWER":
                var answer = RequestPayload.Require<GameAgendaAnswer>(message);
                await provider.AnswerAsync(message, answer, ct);
                return JsonSafe.Serialize(answer);
        }

        throw new InternalServerErrorException("ACTION_NOT_IMPLEMENTED", $"Action {message.Action} not implemented");
    }
}
