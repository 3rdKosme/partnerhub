namespace PartnerHub.Partner.Mock.World.BaseEntities;

public class BaseMatchEvent
{
    public required string EventId { get; init; }
    public required GameTime GameTime { get; init; }
    public required Score Score { get; init; }
}