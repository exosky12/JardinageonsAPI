using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities;
public class VegetableEntity
{
    public long Id { get; set; }
    public string Name { get; set; } = String.Empty;
    public int GerminationTime { get; set; }
    public string Description { get; set; } = String.Empty;
    public DateTimeOffset SowingStart { get; set; }
    public DateTimeOffset SowingEnd { get; set; }
    public DateTimeOffset HarvestStart { get; set; }
    public DateTimeOffset HarvestEnd { get; set; }
}

