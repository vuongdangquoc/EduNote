using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PRN231.DTOs.FlashcardSet;
using PRN231.DTOs.Reading;
using PRN231.Models;
using PRN231.Models.Enums;
using PRN231.Services.Implementations;
using PRN231.Services.Interfaces;
using System.Linq.Expressions;
using System.Security.Claims;

namespace PRN231.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReadingController : ControllerBase
    {
        private readonly IGenericService<Reading> _readingService;
        private readonly IAppUserService _appUserService;
        private readonly IModeratorLogService _moderatorLogService;
        private readonly IGenericService<Question> _questionService;

        public ReadingController(IGenericService<Reading> readingService,
            IAppUserService appUserService, 
            IModeratorLogService moderatorLogService, 
            IGenericService<Question> questionService)
        {
            _readingService = readingService;
            _appUserService = appUserService;
            _moderatorLogService = moderatorLogService;
            _questionService = questionService;
        }

        /// <summary>
        /// Lấy danh sách các bài đọc của người dùng, có hỗ trợ phân trang, tìm kiếm theo tiêu đề và lọc theo trạng thái premium.
        /// </summary>
        /// <param name="search">Từ khóa tìm kiếm theo tiêu đề bài đọc (không bắt buộc).</param>
        /// <param name="isPremium">Lọc theo trạng thái premium (true = chỉ premium, false = không premium, null = tất cả).</param>
        /// <param name="pageNumber">Số trang cần lấy (mặc định là 1).</param>
        /// <param name="pageSize">Số lượng bài đọc mỗi trang (mặc định là 10).</param>
        /// <returns>Trả về danh sách bài đọc phù hợp cùng tổng số kết quả.</returns>
        [HttpGet("paged")]
        public async Task<IActionResult> GetAllReading(
            string? search = null,
            bool? isPremium = null,
            int pageNumber = 1,
            int pageSize = 10)
        {
            try
            {
                // Xây dựng điều kiện lọc
                var filterConditions = new List<Expression<Func<Reading, bool>>>();
                if (isPremium.HasValue)
                {
                    filterConditions.Add(r => r.IsPremium == isPremium.Value);
                }

                // Biểu thức tìm kiếm theo tiêu đề
                Expression<Func<Reading, string>> searchByTitle = r => r.Title;

                // Sắp xếp theo ngày tạo (mới nhất trước)
                Expression<Func<Reading, object>> orderByCreatedAt = r => r.CreatedAt;

                // Lấy danh sách bài đọc phân trang từ service
                var (readings, totalReadings) = await _readingService.GetByPageAsync(
                    filters: filterConditions,
                    orderBy: orderByCreatedAt,
                    descending: true,
                    search: search,
                    searchExpression: searchByTitle,
                    pageNumber: pageNumber,
                    pageSize: pageSize
                );

                // Trả kết quả cho client
                return Ok(new
                {
                    TongSo = totalReadings,
                    DuLieu = readings.Select(r => new
                    {
                        r.Id,
                        r.Title,
                        r.Description,
                        r.CreatedAt,
                        r.IsPremium
                    })
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Lỗi hệ thống: {ex.Message}");
            }
        }


        /// <summary>
        /// Tạo mới một bài đọc kèm danh sách câu hỏi.
        /// </summary>
        /// <param name="readingCreate">Thông tin bài đọc cần tạo, bao gồm tiêu đề, nội dung, mô tả, hình ảnh và danh sách câu hỏi.</param>
        /// <returns>
        /// Trả về thông tin bài đọc và danh sách câu hỏi đã tạo thành công.
        /// Nếu thông tin không hợp lệ hoặc lỗi hệ thống, trả về lỗi tương ứng.
        /// </returns>
        [HttpPost("create")]
        [Authorize(Roles = "Moderator, Admin")]
        public async Task<IActionResult> CreateReading([FromBody] ReadingCreateDto readingCreate)
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdStr) || !Guid.TryParse(userIdStr, out Guid userId))
            {
                return Unauthorized("Không xác định được người dùng từ token.");
            }
            // Kiểm tra đầu vào có hợp lệ không
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }


            if (readingCreate.Questions != null && readingCreate.Questions.Any())
            {
                foreach (var question in readingCreate.Questions)
                {
                    if (string.IsNullOrWhiteSpace(question.QuestionText))
                        return BadRequest("QuestionText is required.");

                    if (question.QuestionType == QuestionType.SingleChoice &&
                        (string.IsNullOrWhiteSpace(question.OptionA) || string.IsNullOrWhiteSpace(question.OptionB) ||
                         string.IsNullOrWhiteSpace(question.CorrectOption)))
                        return BadRequest("SingleChoice questions require options and correct option.");

                    if (question.QuestionType == QuestionType.FillInBlank && string.IsNullOrWhiteSpace(question.Answer))
                        return BadRequest("FillInBlank questions require an answer.");
                }
            }

            try
            {
                var reading = new Reading
                {
                    Title = readingCreate.Title,
                    Content = readingCreate.Content,
                    ImageUrl = readingCreate.ImageUrl,
                    Description = readingCreate.Description,
                    UserId = userId,
                    IsPremium = readingCreate.IsPremium
                };

                await _readingService.AddAsync(reading);

                if (readingCreate.Questions != null && readingCreate.Questions.Any())
                {
                    foreach (var question in readingCreate.Questions)
                    {
                        var newQuestion = new Question
                        {
                            QuestionText = question.QuestionText,
                            QuestionType = question.QuestionType,
                            OptionA = question.OptionA,
                            OptionB = question.OptionB,
                            OptionC = question.OptionC,
                            OptionD = question.OptionD,
                            CorrectOption = question.CorrectOption,
                            Answer = question.Answer,
                            ReadingId = reading.Id
                        };
                        await _questionService.AddAsync(newQuestion);
                    }
                }

                var questions = new List<object>();
                if (readingCreate.Questions != null)
                {
                    foreach (var q in readingCreate.Questions)
                    {
                        if (q.QuestionType == QuestionType.SingleChoice)
                        {
                            questions.Add(new
                            {
                                q.QuestionText,
                                q.QuestionType,
                                q.OptionA,
                                q.OptionB,
                                q.OptionC,
                                q.OptionD,
                                q.CorrectOption
                            });
                        }
                        else
                        {
                            questions.Add(new
                            {
                                q.QuestionText,
                                q.QuestionType,
                                q.Answer
                            });
                        }
                    }
                }

                // Ghi log hành động tạo bài đọc
                var log = new ModeratorLog
                {
                    ModeratorID = userId,
                    ActionLog = ActionLog.CreateReading,
                    TargetId = reading.Id,
                    TargetType = TargetType.Reading,
                };

                await _moderatorLogService.AddAsync(log);

                return Ok(new
                {
                    ReadingId = reading.Id,
                    Title = reading.Title,
                    Content = reading.Content,
                    ImageUrl = reading.ImageUrl,
                    Description = reading.Description,
                    UserId = reading.UserId,
                    Questions = questions
                });
            }
            catch
            {
                return StatusCode(500, "An error occurred while creating the reading");
            }
        }


        /// <summary>
        /// Cập nhật thông tin một bài đọc và danh sách câu hỏi của nó.
        /// </summary>
        /// <param name="readingUpdate">Dữ liệu cập nhật gồm tiêu đề, nội dung, mô tả, hình ảnh và danh sách câu hỏi.</param>
        /// <param name="id">ID của bài đọc cần cập nhật.</param>
        /// <returns>
        /// Trả về bài đọc đã cập nhật và các câu hỏi mới.
        /// Trả về lỗi nếu không tìm thấy bài đọc, hoặc nếu dữ liệu đầu vào không hợp lệ.
        /// </returns>
        [HttpPut("{id}")]
        [Authorize(Roles = "Moderator, Admin")]
        public async Task<IActionResult> UpdateReading([FromBody] ReadingCreateDto readingUpdate, Guid id)
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdStr) || !Guid.TryParse(userIdStr, out Guid userId))
            {
                return Unauthorized("Không xác định được người dùng từ token.");
            }
            // Kiểm tra đầu vào có hợp lệ không
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var existingReading = await _readingService.GetByIdAsync(id);
                if (existingReading == null)
                    return NotFound("Reading not found");

                existingReading.Title = readingUpdate.Title;
                existingReading.Content = readingUpdate.Content;
                existingReading.ImageUrl = readingUpdate.ImageUrl;
                existingReading.Description = readingUpdate.Description;
                existingReading.IsPremium = readingUpdate.IsPremium;

                await _readingService.UpdateAsync(id,existingReading);

                if (readingUpdate.Questions != null && readingUpdate.Questions.Any())
                {
                    var existingQuestions = await _questionService.GetByPredicateAsync(q => q.ReadingId == id);
                    var existingQuestionMap = existingQuestions.ToDictionary(q => (q.QuestionText, q.QuestionType, q.Answer), q => q.Id);

                    foreach (var existing in existingQuestions)
                    {
                        if (!readingUpdate.Questions.Any(q => q.QuestionText == existing.QuestionText && q.QuestionType == existing.QuestionType && q.Answer == existing.Answer))
                            await _questionService.DeleteAsync(existing.Id);
                    }

                    foreach (var newQuestion in readingUpdate.Questions)
                    {
                        if (!existingQuestionMap.ContainsKey((newQuestion.QuestionText, newQuestion.QuestionType, newQuestion.Answer)))
                        {
                            var question = new Question
                            {
                                QuestionText = newQuestion.QuestionText,
                                QuestionType = newQuestion.QuestionType,
                                Answer = newQuestion.Answer,
                                OptionA = newQuestion.OptionA,
                                OptionB = newQuestion.OptionB,
                                OptionC = newQuestion.OptionC,
                                OptionD = newQuestion.OptionD,
                                CorrectOption = newQuestion.CorrectOption,
                                ReadingId = existingReading.Id
                            };
                            await _questionService.AddAsync(question);
                        }
                    }
                }

                var questions = new List<object>();
                if (readingUpdate.Questions != null)
                {
                    foreach (var q in readingUpdate.Questions)
                    {
                        if (q.QuestionType == QuestionType.SingleChoice)
                        {
                            questions.Add(new
                            {
                                q.QuestionText,
                                q.QuestionType,
                                q.OptionA,
                                q.OptionB,
                                q.OptionC,
                                q.OptionD,
                                q.CorrectOption
                            });
                        }
                        else
                        {
                            questions.Add(new
                            {
                                q.QuestionText,
                                q.QuestionType,
                                q.Answer
                            });
                        }
                    }
                }

                // Ghi log hành động cập nhật bài đọc
                var log = new ModeratorLog
                {
                    ModeratorID = userId,
                    ActionLog = ActionLog.UpdateReading,
                    TargetId = existingReading.Id,
                    TargetType = TargetType.Reading,
                };
                await _moderatorLogService.AddAsync(log);

                return Ok(new
                {
                    ReadingId = existingReading.Id,
                    Title = existingReading.Title,
                    Content = existingReading.Content,
                    ImageUrl = existingReading.ImageUrl,
                    Description = existingReading.Description,
                    UserId = existingReading.UserId,
                    Questions = questions
                });
            }
            catch
            {
                return StatusCode(500, "An error occurred while updating the reading");
            }
        }

        /// <summary>
        /// Lấy thông tin chi tiết của một bài đọc theo ID.
        /// </summary>
        /// <param name="id">ID của bài đọc cần lấy thông tin.</param>
        /// <returns>
        /// Trả về bài đọc gồm tiêu đề, nội dung, mô tả, hình ảnh và danh sách câu hỏi liên quan.
        /// Nếu bài đọc là premium, yêu cầu người dùng phải đăng nhập và có gói premium.
        /// Trả về lỗi nếu không tìm thấy bài đọc.
        /// </returns>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetReadingById(Guid id)
        {
            if (id == Guid.Empty)
                return BadRequest("Invalid Reading ID.");

            var reading = await _readingService.GetByIdAsync(id);
            if (reading == null)
                return NotFound("Reading not found.");

            if (reading.IsPremium)
            {
                var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userIdStr) || !Guid.TryParse(userIdStr, out Guid userId))
                {
                    return Unauthorized("Bạn cần đăng nhập để sử dụng premium");
                }

                var user = await _appUserService.GetByIdAsync(userId);
                if (user == null)
                {
                    return Unauthorized("Không tìm thấy thông tin người dùng");
                }

                if (user.Role != UserRole.Moderator && (user.PremiumExpiryDate == null || user.PremiumExpiryDate < DateTime.Now))
                {
                    return Unauthorized("Bạn cần mua premium để xem bài đọc này");
                }
            }


            var questions = await _questionService.GetByPredicateAsync(q => q.ReadingId == id);

            var formattedQuestions = new List<object>();

            foreach (var q in questions)
            {
                if (q.QuestionType == QuestionType.SingleChoice)
                {
                    formattedQuestions.Add(new
                    {
                        q.Id,
                        q.QuestionText,
                        q.QuestionType,
                        q.OptionA,
                        q.OptionB,
                        q.OptionC,
                        q.OptionD,
                        q.CorrectOption
                    });
                }
                else
                {
                    formattedQuestions.Add(new
                    {
                        q.Id,
                        q.QuestionText,
                        q.QuestionType,
                        q.Answer
                    });
                }
            }

            var result = new
            {
                reading.Id,
                reading.Title,
                reading.Content,
                reading.ImageUrl,
                reading.Description,
                reading.UserId,
                Questions = formattedQuestions
            };

            return Ok(result);
        }
    }
}
