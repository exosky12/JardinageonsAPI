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
    public DateTime SowingStart { get; set; }
    public DateTime SowingEnd { get; set; }
    public DateTime HarvestStart { get; set; }
    public DateTime HarvestEnd { get; set; }
}

