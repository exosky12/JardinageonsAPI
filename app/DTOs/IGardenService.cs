using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Text;
using System.Linq;


namespace DTO
{
	public interface IGardenService
	{
		Task<List<GardenDTO>> GetAllGardensAsync();
		Task<GardenDTO> GetGardenByIdAsync(int id);
		Task<GardenDTO> CreateGardenAsync(GardenDTO gardenDto);
		Task<GardenDTO> UpdateGardenStructAsync(GardenDTO gardenDto);
		Task<bool> DeleteGardenAsync(int id);
		Task<bool> DeleteVegetableInGarden(int gardenId, int vegetableId);
		Task<GardenDTO> AddVegetableToGarden(int gardenId, int vegetableId);
	}
}