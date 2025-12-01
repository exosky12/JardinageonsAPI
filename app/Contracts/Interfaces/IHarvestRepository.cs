using Shared.Interfaces;

namespace Contracts.Interfaces;

public interface IHarvestRepository<THarvest> : IGenericRepository<THarvest> where THarvest : class
{
}
