using Services.Interfaces;

namespace Patterns.Interfaces;

public interface IGardenRepository<TGarden> : IGenericRepository<TGarden> where TGarden : class
{
    
}