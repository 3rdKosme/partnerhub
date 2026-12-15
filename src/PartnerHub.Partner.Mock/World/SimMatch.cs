using PartnerHub.Partner.Mock.World.BaseEntities;
using PartnerHub.Partner.Mock.World.Enums;

namespace PartnerHub.Partner.Mock.World;

public class SimMatch : BaseEntity
{
    public int HomeTeamId { get; init; }
    public int AwayTeamId { get; init; }
    public DateTime PlannedStart { get; init; }
    public MatchStatus Status { get; init; }
    public required GameTime GameTime { get; init; }
    public required Score Score { get; init; }
    public required int[] PlayersInGameIds { get; init; }
    public required int[] YellowCardPlayerIds { get; init; }
    public required int[] RedCardPlayerIds { get; init; }
    public int ReplacesCount { get; init; }
}