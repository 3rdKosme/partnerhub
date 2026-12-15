using PartnerHub.Partner.Mock.World.BaseEntities;

namespace PartnerHub.Partner.Mock.World.Events;

public class Substitution : BaseMatchEvent
{
    public int TeamId { get; init; }
    public int PlayerOutId { get; init; }
    public int PlayerInId { get; init; }
}