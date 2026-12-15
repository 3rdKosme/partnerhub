using PartnerHub.Partner.Mock.World.BaseEntities;

namespace PartnerHub.Partner.Mock.World;

public class Player : BaseEntity
{
    public required string Name { get; init; }
    public int TeamId { get; init; }
    public int BackNumber { get; init; }
}