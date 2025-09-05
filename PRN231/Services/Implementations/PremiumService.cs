using Microsoft.EntityFrameworkCore;
using PRN231.DTOs.Premium;
using PRN231.Models;
using PRN231.Repositories.Interfaces;
using PRN231.Services.Interfaces;

namespace PRN231.Services.Implementations
{
    public class PremiumService : GenericService<Premium>, IPremiumService
    {
        private readonly IPremiumRepository _premiumRepository;
        public PremiumService(IPremiumRepository repository) : base(repository)
        {
            _premiumRepository = repository;
        }

		public async Task<PremiumListResponse> GetFilterPremiumsAsync(PremiumFilterRequest filter)
		{
			var response = new PremiumListResponse();

			var query = _premiumRepository.GetAllPremiums();

			// Search theo tên/ mô t?
			if (!string.IsNullOrWhiteSpace(filter.Search))
			{
				var search = filter.Search.ToLower();
				query = query.Where(p => p.Name.ToLower().Contains(search) || p.Description.ToLower().Contains(search));
			}


			var totalCount = await query.CountAsync();

			var premiums = await query
				.OrderBy(p => p.Price)
				.Skip((filter.Page - 1) * filter.PageSize)
				.Take(filter.PageSize)
				.ToListAsync();

			response.TotalCount = totalCount;
			response.Items = premiums.Select(p => new PremiumResponseDTO
			{
				Id = p.Id,
				Name = p.Name,
				Description = p.Description,
				Price = p.Price,
				Discount = p.Discount,
				ExpiredDate = p.ExpiredDate
			}).ToList();

			return response;
		}

	}
}
