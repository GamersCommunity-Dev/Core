namespace GamersCommunity.Core.Agenda;

/// <summary>
/// What a game brings to the profile page of its player: the outings to come, and the requests that wait for their
/// answer. The site shows both as they are, without knowing the game.
/// </summary>
public sealed record GameAgenda
{
    /// <summary>
    /// Outings that are not over, soonest first.
    /// </summary>
    public IReadOnlyList<GameOuting> Outings { get; init; } = [];

    /// <summary>
    /// Requests the caller can accept or decline.
    /// </summary>
    public IReadOnlyList<GameRequest> Requests { get; init; } = [];
}
