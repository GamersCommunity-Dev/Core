namespace GamersCommunity.Core.Agenda;

/// <summary>
/// Answer of the player to a <see cref="GameRequest"/>.
/// </summary>
public sealed record GameAgendaAnswer
{
    public Guid PublicId { get; init; }

    public bool Accept { get; init; }
}
