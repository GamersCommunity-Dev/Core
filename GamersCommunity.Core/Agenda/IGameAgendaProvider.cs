using GamersCommunity.Core.Rabbit;

namespace GamersCommunity.Core.Agenda;

/// <summary>
/// Reads the agenda of a player in one game, on the game's own database.
/// </summary>
public interface IGameAgendaProvider
{
    /// <summary>
    /// Agenda of the caller, empty when they have no sheet in the game.
    /// </summary>
    Task<GameAgenda> ListAsync(BusMessage message, CancellationToken ct = default);

    /// <summary>
    /// Applies the answer of the caller, after the same checks as in the game itself.
    /// </summary>
    Task AnswerAsync(BusMessage message, GameAgendaAnswer answer, CancellationToken ct = default);
}
