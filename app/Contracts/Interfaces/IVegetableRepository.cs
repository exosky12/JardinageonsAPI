using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Shared.Interfaces;

namespace Contracts.Interfaces;

public interface IVegetableRepository<TVegetable> : IGenericRepository<TVegetable> where TVegetable : class
{
}