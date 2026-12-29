using GamersCommunity.Core.Enums;
using GamersCommunity.Core.Exceptions;
using GamersCommunity.Core.LinkCards;
using GamersCommunity.Core.Rabbit;
using Microsoft.Extensions.DependencyInjection;

namespace GamersCommunity.Core.Tests.LinkCards;

public class GameLinkCardsServiceTests
{
    private static readonly GameLinkCardsService Service = new(new FixedProvider());

    [Fact]
    public async Task Describes_a_page_in_the_shape_the_site_reads()
    {
        Assert.Equal(
            """{"kind":{"en":"Club","fr":"Cercle"},"title":"Knights","suffix":"#0042","facts":[{"en":"12 members"}]}""",
            await Service.HandleAsync(Message("Get", """{"path":"/clubs/1"}""")));
    }

    [Fact]
    public async Task Refuses_a_page_without_card_an_empty_request_and_other_actions()
    {
        await Assert.ThrowsAsync<NotFoundException>(() => Service.HandleAsync(Message("Get", """{"path":"/search"}""")));
        await Assert.ThrowsAsync<BadRequestException>(() => Service.HandleAsync(Message("Get")));
        await Assert.ThrowsAsync<InternalServerErrorException>(() => Service.HandleAsync(Message("Delete")));
    }

    [Fact]
    public async Task Is_routed_once_registered()
    {
        var services = new ServiceCollection();
        services.AddGameLinkCards<FixedProvider>();
        await using var provider = services.BuildServiceProvider();
        var router = new BusRouter(provider.GetRequiredService<IServiceScopeFactory>());

        Assert.Contains("Knights", await router.RouteAsync(Message("Get", """{"path":"/clubs/1"}""")), StringComparison.Ordinal);
    }

    private static BusMessage Message(string action, string? data = null) =>
        new() { Type = BusServiceTypeEnum.DATA, Resource = "LinkCards", Action = action, Data = data };

    private sealed class FixedProvider : IGameLinkCardProvider
    {
        public Task<GameLinkCard?> FindAsync(string path, BusMessage message, CancellationToken ct = default) =>
            Task.FromResult(path == "/clubs/1"
                ? new GameLinkCard
                {
                    Kind = new Dictionary<string, string> { ["en"] = "Club", ["fr"] = "Cercle" },
                    Title = "Knights",
                    Suffix = "#0042",
                    Facts = [new Dictionary<string, string> { ["en"] = "12 members" }],
                }
                : null);
    }
}
