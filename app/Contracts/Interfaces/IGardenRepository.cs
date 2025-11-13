using Shared.Interfaces;

namespace Contracts.Interfaces;

public interface IGardenRepository<TGarden> : IGenericRepository<TGarden> where TGarden : class
{
    
}