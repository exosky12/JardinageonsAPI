using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTOs;
using Services.Interfaces;

namespace Patterns.Interfaces;

public interface IVegetableRepository<TVegetable> : IGenericRepository<TVegetable> where TVegetable : class
{
}