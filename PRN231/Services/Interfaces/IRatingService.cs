using PRN231.DTOs.Rating;
using PRN231.Models;

namespace PRN231.Services.Interfaces
{
    public interface IRatingService : IGenericService<Rating>
    {
        Task<bool> AddRatingAsync(Guid userID, RatingDTO ratingDTO);
    }
}
