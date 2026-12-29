using GamersCommunity.Core.Services;
using Microsoft.Extensions.DependencyInjection;

namespace GamersCommunity.Core.Agenda;

/// <summary>
/// Registration of a game's agenda for the profile page.
/// </summary>
public static class GameAgendaExtensions
{
    /// <summary>
    /// Answers the <c>Agenda</c> resource with <typeparamref name="TProvider"/>. The game also lists that resource in
    /// its <c>game.json</c>.
    /// </summary>
    public static IServiceCollection AddGameAgenda<TProvider>(this IServiceCollection services)
        where TProvider : class, IGameAgendaProvider
    {
        services.AddScoped<IGameAgendaProvider, TProvider>();
        services.AddScoped<IBusService, GameAgendaService>();
        return services;
    }
}
