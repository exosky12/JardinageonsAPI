using Shared.Interfaces;

namespace Contracts.Interfaces;

public interface IVegetableRepository<TVegetable> : IGenericRepository<TVegetable> where TVegetable : class
{
}