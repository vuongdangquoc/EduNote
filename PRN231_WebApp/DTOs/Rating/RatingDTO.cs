using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace PRN231_WebApp.DTOs.Rating
{
    public class RatingDTO
    {
        [Required]
        public Guid DocumentID { get; set; }


        [Range(1, 5)]
        public int Star { get; set; }
    }
}
