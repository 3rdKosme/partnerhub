using PartnerHub.Partner.Mock.World.BaseEntities;
using PartnerHub.Partner.Mock.World.Enums;

namespace PartnerHub.Partner.Mock.World.Events;

public class Goal : BaseMatchEvent
{
    public int TeamId { get; init; }
    public int PlayerId { get; init; }
    public GoalType GoalType { get; init; }
}