using GamersCommunity.Core.Agenda;
using GamersCommunity.Core.Enums;
using GamersCommunity.Core.Exceptions;
using GamersCommunity.Core.Rabbit;
using GamersCommunity.Core.Services;
using Microsoft.Extensions.DependencyInjection;

namespace GamersCommunity.Core.Tests.Agenda;

public class GameAgendaServiceTests
{
    private static readonly Guid Request = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private readonly FixedProvider _provider = new();

    [Fact]
    public async Task Lists_the_agenda_in_the_shape_the_site_reads()
    {
        var json = await new GameAgendaService(_provider).HandleAsync(Message("ListMine"));

        Assert.Equal(
            """{"outings":[{"publicId":"11111111-1111-1111-1111-111111111111","title":{"en":"Raid"},"begin":"2027-01-02T20:00:00Z","end":"2027-01-02T23:00:00Z","status":{"en":"Signed up","fr":"Inscrit"},"confirmed":true,"path":"/events/1"}],"requests":[]}""",
            json);
    }

    [Fact]
    public async Task Passes_the_answer_of_the_player_on()
    {
        await new GameAgendaService(_provider).HandleAsync(Message("Answer", $$"""{"publicId":"{{Request}}","accept":true}"""));

        Assert.Equal(new GameAgendaAnswer { PublicId = Request, Accept = true }, _provider.Answer);
    }

    [Fact]
    public async Task Refuses_an_empty_answer_and_other_actions()
    {
        var service = new GameAgendaService(_provider);

        await Assert.ThrowsAsync<BadRequestException>(() => service.HandleAsync(Message("Answer")));
        await Assert.ThrowsAsync<InternalServerErrorException>(() => service.HandleAsync(Message("Delete")));
        Assert.Null(_provider.Answer);
    }

    [Fact]
    public async Task Is_routed_once_registered()
    {
        var services = new ServiceCollection();
        services.AddGameAgenda<FixedProvider>();
        await using var provider = services.BuildServiceProvider();
        var router = new BusRouter(provider.GetRequiredService<IServiceScopeFactory>());

        var json = await router.RouteAsync(Message("ListMine"));

        Assert.Contains("/events/1", json, StringComparison.Ordinal);
    }

    private static BusMessage Message(string action, string? data = null) =>
        new() { Type = BusServiceTypeEnum.DATA, Resource = "Agenda", Action = action, Data = data };

    private sealed class FixedProvider : IGameAgendaProvider
    {
        public GameAgendaAnswer? Answer { get; private set; }

        public Task<GameAgenda> ListAsync(BusMessage message, CancellationToken ct = default) =>
            Task.FromResult(new GameAgenda
            {
                Outings =
                [
                    new GameOuting
                    {
                        PublicId = Request,
                        Title = new Dictionary<string, string> { ["en"] = "Raid" },
                        Begin = new DateTime(2027, 1, 2, 20, 0, 0, DateTimeKind.Utc),
                        End = new DateTime(2027, 1, 2, 23, 0, 0, DateTimeKind.Utc),
                        Status = new Dictionary<string, string> { ["en"] = "Signed up", ["fr"] = "Inscrit" },
                        Confirmed = true,
                        Path = "/events/1",
                    },
                ],
            });

        public Task AnswerAsync(BusMessage message, GameAgendaAnswer answer, CancellationToken ct = default)
        {
            Answer = answer;
            return Task.CompletedTask;
        }
    }
}
