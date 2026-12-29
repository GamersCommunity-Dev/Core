using GamersCommunity.Core.Services;
using Microsoft.Extensions.DependencyInjection;

namespace GamersCommunity.Core.LinkCards;

/// <summary>
/// Registration of a game's link cards.
/// </summary>
public static class GameLinkCardsExtensions
{
    /// <summary>
    /// Answers the <c>LinkCards</c> resource with <typeparamref name="TProvider"/>. The game also lists that resource
    /// in its <c>game.json</c>.
    /// </summary>
    public static IServiceCollection AddGameLinkCards<TProvider>(this IServiceCollection services)
        where TProvider : class, IGameLinkCardProvider
    {
        services.AddScoped<IGameLinkCardProvider, TProvider>();
        services.AddScoped<IBusService, GameLinkCardsService>();
        return services;
    }
}
