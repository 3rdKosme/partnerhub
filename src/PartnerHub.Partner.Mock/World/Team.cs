using PartnerHub.Partner.Mock.World.BaseEntities;

namespace PartnerHub.Partner.Mock.World;

public class Team : BaseEntity
{
    public required string Name { get; init; }
    public required string ShortName { get; init; }
    public required int[] PlayerIds { get; init; }
}