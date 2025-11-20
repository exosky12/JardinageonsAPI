using Entities;
using Models;
using Shared;
using Shared.Mappers;

namespace Services;
static class Mappers
{
    internal static Mapper<SeedModel,SeedEntity> SeedMapper { get; } = new Mapper<SeedModel,SeedEntity>();
    
        
    internal static void Reset()
    {
        SeedMapper.Reset();
    }
}
