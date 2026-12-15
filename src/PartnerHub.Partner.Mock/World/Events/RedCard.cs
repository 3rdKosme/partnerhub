using PartnerHub.Partner.Mock.World.BaseEntities;
using PartnerHub.Partner.Mock.World.Enums;

namespace PartnerHub.Partner.Mock.World.Events;

public class RedCard : BaseMatchEvent
{
    public int PlayerId { get; init; }
    public int TeamId { get; init; }
    public RedCardReason Reason { get; init; }
}