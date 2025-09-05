using Microsoft.EntityFrameworkCore;
using PRN231.Models;
using PRN231.Repositories.Interfaces;

namespace PRN231.Repositories.Implementations
{
    public class LimitRepository : GenericRepository<Limit>, ILimitRepository
    {
        public LimitRepository(AppDbContext context) : base(context)
        {
        }

        public async Task ResetAllLimitsAsync()
        {
            string sql = @"
                UPDATE Limits l
                JOIN AppUsers u ON l.UserId = u.Id
                SET 
                    l.FlashcardCount = 0,
                    l.FlashcardSetCount = 0,
                    l.DocumentCount = 0,
                    l.StorageUsed = 0,
                    l.LastResetDate = UTC_TIMESTAMP(),
                    l.MaxFlashcardSets = CASE 
                        WHEN u.PremiumExpiryDate > UTC_TIMESTAMP() THEN 100 ELSE 5
                    END,
                    l.MaxFlashcards = CASE 
                        WHEN u.PremiumExpiryDate > UTC_TIMESTAMP() THEN 1000 ELSE 5
                    END,
                    l.MaxStorageMB = CASE 
                        WHEN u.PremiumExpiryDate > UTC_TIMESTAMP() THEN 1000 ELSE 100
                    END,
                    l.MaxDocuments = CASE 
                        WHEN u.PremiumExpiryDate > UTC_TIMESTAMP() THEN 100 ELSE 5
                    END;
                ";

            await _context.Database.ExecuteSqlRawAsync(sql);
        }
    }
}
