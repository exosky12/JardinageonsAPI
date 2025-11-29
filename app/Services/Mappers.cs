using Entities;
using Models;
using Shared;
using Shared.Mappers;

namespace Services;
static class Mappers
{
    internal static GenericMapper<SeedModel,SeedEntity> SeedGenericMapper { get; } = new GenericMapper<SeedModel,SeedEntity>();
    
        
    internal static void Reset()
    {
        SeedGenericMapper.Reset();
    }
}
