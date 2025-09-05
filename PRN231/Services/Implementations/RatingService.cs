using PRN231.DTOs.Rating;
using PRN231.Helpers;
using PRN231.Models;
using PRN231.Repositories.Interfaces;
using PRN231.Services.Interfaces;

namespace PRN231.Services.Implementations
{
    public class RatingService : GenericService<Rating>, IRatingService
    {
        private readonly IRatingRepository _ratingRepository;
        public RatingService(IRatingRepository repository) : base(repository)
        {
            _ratingRepository = repository;
        }

        public Task<bool> AddRatingAsync(Guid userID, RatingDTO ratingDTO)
        {
            if(ratingDTO == null)
            {
                throw new ArgumentNullException(nameof(ratingDTO), "RatingDTO cannot be null");
            }
            // Validate the ratingDTO if necessary
            ValidationHelper.ValidateModel(ratingDTO);

            var rating = new Rating
            {
                DocumentID = ratingDTO.DocumentID,
                UserID = userID,
                Star = ratingDTO.Star,
                CreatedAt = DateTime.Now
            };

            return _ratingRepository.AddAsync(rating);
        }
        // Additional methods specific to RatingService can be added here
    }
}
