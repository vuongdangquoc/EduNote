using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PRN231.DTOs.Reading;
using PRN231.Models.Enums;
using PRN231.Models;
using PRN231.Services.Interfaces;
using System.Linq.Expressions;
using System.Security.Claims;
using PRN231.DTOs.Test;

namespace PRN231.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestController : ControllerBase
    {
        private readonly IGenericService<Test> _testService;
        private readonly IAppUserService _appUserService;
        private readonly IModeratorLogService _moderatorLogService;
        private readonly IGenericService<Question> _questionService;

        public TestController(IGenericService<Test> testService,
            IAppUserService appUserService,
            IModeratorLogService moderatorLogService,
            IGenericService<Question> questionService)
        {
            _testService = testService;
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
        public async Task<IActionResult> GetAllTest(
            string? search = null,
            bool? isPremium = null,
            int pageNumber = 1,
            int pageSize = 10)
        {
            try
            {
                // Xây dựng điều kiện lọc
                var filterConditions = new List<Expression<Func<Test, bool>>>();
                if (isPremium.HasValue)
                {
                    filterConditions.Add(r => r.IsPremium == isPremium.Value);
                }

                // Biểu thức tìm kiếm theo tiêu đề
                Expression<Func<Test, string>> searchByTitle = r => r.Title;

                // Sắp xếp theo ngày tạo (mới nhất trước)
                Expression<Func<Test, object>> orderByCreatedAt = r => r.CreatedAt;

                // Lấy danh sách bài đọc phân trang từ service
                var (items, total) = await _testService.GetByPageAsync(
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
                    TongSo = total,
                    DuLieu = items.Select(r => new
                    {
                        r.Id,
                        r.Title,
                        r.Description,
                        r.CreatedAt,
                        r.IsPremium,
                        r.DurationInSeconds
                    })
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Lỗi hệ thống: {ex.Message}");
            }
        }


        /// <summary>
        /// Tạo mới một bài kiểm tra kèm danh sách câu hỏi.
        /// </summary>
        /// <param name="testCreate">Thông tin bài kiểm tra cần tạo, bao gồm tiêu đề, mô tả, trạng thái premium và danh sách câu hỏi.</param>
        /// <returns>
        /// Trả về thông tin bài kiểm tra và danh sách câu hỏi đã tạo thành công.
        /// Nếu thông tin không hợp lệ hoặc lỗi hệ thống, trả về lỗi tương ứng.
        /// </returns>
        [HttpPost("create")]
        [Authorize(Roles = "Moderator, Admin")]
        public async Task<IActionResult> CreateTest([FromBody] TestDto testCreate)
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdStr) || !Guid.TryParse(userIdStr, out Guid userId))
            {
                return Unauthorized("Không xác định được người dùng từ token.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (testCreate.Questions != null && testCreate.Questions.Any())
            {
                foreach (var question in testCreate.Questions)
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
                var test = new Test
                {
                    Title = testCreate.Title,
                    Description = testCreate.Description,
                    UserId = userId,
                    IsPremium = testCreate.IsPremium,
                    DurationInSeconds = testCreate.DurationTimeInSecond
                };

                await _testService.AddAsync(test);

                if (testCreate.Questions != null && testCreate.Questions.Any())
                {
                    foreach (var question in testCreate.Questions)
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
                            TestId = test.Id
                        };
                        await _questionService.AddAsync(newQuestion);
                    }
                }

                var questions = new List<object>();
                foreach (var q in testCreate.Questions)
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


                var log = new ModeratorLog
                {
                    ModeratorID = userId,
                    ActionLog = ActionLog.CreateTest,
                    TargetId = test.Id,
                    TargetType = TargetType.Test,
                };

                await _moderatorLogService.AddAsync(log);

                return Ok(new
                {
                    TestId = test.Id,
                    Title = test.Title,
                    Description = test.Description,
                    UserId = test.UserId,
                    Questions = questions
                });
            }
            catch
            {
                return StatusCode(500, "An error occurred while creating the test.");
            }
        }



        /// <summary>
        /// Cập nhật thông tin một bài kiểm tra và danh sách câu hỏi của nó.
        /// </summary>
        /// <param name="testDto">Dữ liệu cập nhật gồm tiêu đề, mô tả, trạng thái premium và danh sách câu hỏi.</param>
        /// <param name="id">ID của bài kiểm tra cần cập nhật.</param>
        /// <returns>
        /// Trả về bài kiểm tra đã cập nhật và các câu hỏi.
        /// Trả về lỗi nếu không tìm thấy bài kiểm tra hoặc nếu dữ liệu không hợp lệ.
        /// </returns>
        [HttpPut("{id}")]
        [Authorize(Roles = "Moderator, Admin")]
        public async Task<IActionResult> UpdateTest([FromBody] TestDto testDto, Guid id)
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdStr) || !Guid.TryParse(userIdStr, out Guid userId))
            {
                return Unauthorized("Không xác định được người dùng từ token.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var existingTest = await _testService.GetByIdAsync(id);
                if (existingTest == null)
                    return NotFound("Không tìm thấy bài kiểm tra.");

                existingTest.Title = testDto.Title;
                existingTest.Description = testDto.Description;
                existingTest.IsPremium = testDto.IsPremium;
                existingTest.DurationInSeconds = testDto.DurationTimeInSecond;

                await _testService.UpdateAsync(id, existingTest);

                if (testDto.Questions != null && testDto.Questions.Any())
                {
                    var existingQuestions = await _questionService.GetByPredicateAsync(q => q.TestId == id);
                    var existingQuestionMap = existingQuestions.ToDictionary(q => (q.QuestionText, q.QuestionType, q.Answer), q => q.Id);

                    // Xóa các câu hỏi không còn tồn tại trong danh sách mới
                    foreach (var existing in existingQuestions)
                    {
                        if (!testDto.Questions.Any(q =>
                            q.QuestionText == existing.QuestionText &&
                            q.QuestionType == existing.QuestionType &&
                            q.Answer == existing.Answer))
                        {
                            await _questionService.DeleteAsync(existing.Id);
                        }
                    }

                    // Thêm các câu hỏi mới
                    foreach (var newQuestion in testDto.Questions)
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
                                TestId = existingTest.Id
                            };
                            await _questionService.AddAsync(question);
                        }
                    }
                }

                // Chuẩn bị danh sách câu hỏi để trả về
                var questions = new List<object>();
                if (testDto.Questions != null)
                {
                    foreach (var q in testDto.Questions)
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

                // Ghi log cập nhật
                var log = new ModeratorLog
                {
                    ModeratorID = userId,
                    ActionLog = ActionLog.UpdateTest,
                    TargetId = existingTest.Id,
                    TargetType = TargetType.Test
                };
                await _moderatorLogService.AddAsync(log);

                return Ok(new
                {
                    TestId = existingTest.Id,
                    Title = existingTest.Title,
                    Description = existingTest.Description,
                    UserId = existingTest.UserId,
                    IsPremium = existingTest.IsPremium,
                    Questions = questions
                });
            }
            catch
            {
                return StatusCode(500, "Đã xảy ra lỗi khi cập nhật bài kiểm tra.");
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
        public async Task<IActionResult> GetTestById(Guid id)
        {
            if (id == Guid.Empty)
                return BadRequest("Invalid Reading ID.");

            var test = await _testService.GetByIdAsync(id);
            if (test == null)
                return NotFound("Reading not found.");

            if (test.IsPremium)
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


            var questions = await _questionService.GetByPredicateAsync(q => q.TestId == id);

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
                test.Id,
                test.Title,
                test.Description,
                test.UserId,
                test.DurationInSeconds,
                Questions = formattedQuestions
            };

            return Ok(result);
        }
    }
}
