using PRN231.DTOs.Premium;
using PRN231.Models;

namespace PRN231.Services.Interfaces
{
    public interface IPremiumService : IGenericService<Premium> 
    {
		Task<PremiumListResponse> GetFilterPremiumsAsync(PremiumFilterRequest filter);

	}
}
