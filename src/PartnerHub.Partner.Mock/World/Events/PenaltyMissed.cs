using PartnerHub.Partner.Mock.World.BaseEntities;

namespace PartnerHub.Partner.Mock.World.Events;

public class PenaltyMissed : BaseMatchEvent
{
    public int TeamId { get; init; }
    public int PlayerId { get; init; }
}