using PartnerHub.Partner.Mock.World.Enums;

namespace PartnerHub.Partner.Mock.World;

public record GameTime(Period Period, int Minute, int AddedMinute = 0);