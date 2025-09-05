using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PRN231_WebApp.DTOs.Comment;
using PRN231_WebApp.DTOs.Document;
using PRN231_WebApp.DTOs.Enums;
using PRN231_WebApp.DTOs.Rating;
using System.IdentityModel.Tokens.Jwt;
using System.IO;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using static PRN231_WebApp.Pages.FlashcardSetDetailModel;

namespace PRN231_WebApp.Pages
{
    public class DocumentDetailModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public DocumentDetailModel(
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration,
            IHttpContextAccessor httpContextAccessor)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
            _httpContextAccessor = httpContextAccessor;
        }
        private string GetApiBaseUrl() => _configuration["ApiSettings:BaseUrl"];

        [BindProperty]
        public string FilePath { get; set; }

        [BindProperty]
        public DocumentDetailResponseDTO Document { get; set; }

        [BindProperty]
        public List<DocumentResponseDTO> RelatedDocuments { get; set; } = new List<DocumentResponseDTO>();

        [BindProperty]
        public bool IsUserAccess { get; set; }

        [BindProperty]
        public bool IsUserRated { get; set; }
        public async Task OnGetAsync(Guid id)
        {
            var token = Request.Cookies["AccessToken"];
            var client = _httpClientFactory.CreateClient("ApiClient");
            var apiUrl = $"{GetApiBaseUrl()}/api/";
            client.BaseAddress = new Uri(apiUrl);
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await client.GetAsync($"documents/detail/{id}");
            var data = await response.Content.ReadAsStringAsync();
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
            var document = JsonSerializer.Deserialize<DocumentDetailResponseDTO>(data, options);
            if(document != null)
            {
                Document = document;
            }
            if(Document.Type == DocumentType.Free)
            {
                IsUserAccess = true;
            }

            if(Document.Type == DocumentType.Premium)
            {
                var res = await client.GetAsync($"documents/check_user_access?documentId={id}");
                if (res.StatusCode == HttpStatusCode.Unauthorized)
                {
                    IsUserAccess = false;
                }
                else if (res.StatusCode == HttpStatusCode.OK)
                {
                    IsUserAccess = true;
                }
                if (!res.IsSuccessStatusCode)
                {
                    ModelState.AddModelError(string.Empty, "Lỗi khi kiểm tra quyền truy cập.");
                    
                }
                
            }

            //check if user has rated

            var checkRatingResponse = await client.GetAsync($"documents/check_user_rated?documentId={id}");
            if (checkRatingResponse.StatusCode == HttpStatusCode.BadRequest)
            {
                IsUserRated = true;
            }
            string path = document.FilePath.Replace("\\", "/");
            FilePath = GetApiBaseUrl()+"/Documents/" + path;

            //get related documents
            var relatedResponse = await client.GetAsync($"documents/related/{id}");
            if (relatedResponse.IsSuccessStatusCode)
            {
                var relatedData = await relatedResponse.Content.ReadAsStringAsync();
                var relatedDocuments = JsonSerializer.Deserialize<List<DocumentResponseDTO>>(relatedData, options);
                if (relatedDocuments != null)
                {
                    RelatedDocuments = relatedDocuments;
                }
            }
            else
            {
                TempData["ErrorMessage"] = "Lỗi khi lấy tài liệu liên quan.";
                ModelState.AddModelError(string.Empty, "Lỗi khi lấy tài liệu liên quan.");
            }
        }

        public async Task<IActionResult> OnPostAddCommentAsync(Guid? ParentCommentID,Guid DocumentID,string Content)
        {
            if (!User.Identity?.IsAuthenticated ?? true)
            {
                return RedirectToPage("/Login");
            }

            if (string.IsNullOrWhiteSpace(Content))
            {
                ModelState.AddModelError("Content", "Content is required.");
                return RedirectToPage(new { id = DocumentID });
            }


            var token = Request.Cookies["AccessToken"];
            var client = _httpClientFactory.CreateClient("ApiClient");
            var apiUrl = $"{GetApiBaseUrl()}/api/";
            client.BaseAddress = new Uri(apiUrl);
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var resDocument = await client.GetAsync($"documents/detail/{DocumentID}");
            var data = await resDocument.Content.ReadAsStringAsync();
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
            Document = JsonSerializer.Deserialize<DocumentDetailResponseDTO>(data, options);

            if (Document.Type == DocumentType.Premium)
            {
                var res = await client.GetAsync($"documents/check_user_access?documentId={DocumentID}");
                if (res.StatusCode == HttpStatusCode.Unauthorized)
                {
                    IsUserAccess = false;
                }

                if (!res.IsSuccessStatusCode)
                {
                    ModelState.AddModelError(string.Empty, "Lỗi khi kiểm tra quyền truy cập.");
                    RedirectToPage(new { id = DocumentID });
                }

                if (!IsUserAccess)
                {
                    TempData["ErrorMessage"] = "Bạn không có quyền bình luận tài liệu này ";
                    ModelState.AddModelError(string.Empty, "Bạn không có quyền bình luận tài liệu này ");
                    return RedirectToPage(new { id = DocumentID });
                }
            }

            var commentCreateDTO = new CommentCreateDTO
            {
                DocumentID = DocumentID,
                ParentCommentID = ParentCommentID,
                Content = Content,
            };

            var response = await client.PostAsJsonAsync("Documents/addComment", commentCreateDTO);
            if (!response.IsSuccessStatusCode)
            {

                ModelState.AddModelError(string.Empty, "Failed to add comment.");
            }
            return RedirectToPage(new { id = DocumentID });
        }

        public async Task<IActionResult> OnPostAddRatingAsync( Guid DocumentID, int Rating)
        {
            if (!User.Identity?.IsAuthenticated ?? true)
            {
                return RedirectToPage("/Login");
            }
            var token = Request.Cookies["AccessToken"];
            var client = _httpClientFactory.CreateClient("ApiClient");
            var apiUrl = $"{GetApiBaseUrl()}/api/";
            client.BaseAddress = new Uri(apiUrl);
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var resDocument = await client.GetAsync($"documents/detail/{DocumentID}");
            var data = await resDocument.Content.ReadAsStringAsync();
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
            Document = JsonSerializer.Deserialize<DocumentDetailResponseDTO>(data, options);

            //check user access to rate if document is premium
            if (Document.Type == DocumentType.Premium)
            {
                var res = await client.GetAsync($"documents/check_user_access?documentId={DocumentID}");
                if (res.StatusCode == HttpStatusCode.Unauthorized)
                {
                    IsUserAccess = false;
                }

                if (!res.IsSuccessStatusCode)
                {
                    ModelState.AddModelError(string.Empty, "Lỗi khi kiểm tra quyền truy cập.");
                    RedirectToPage(new { id = DocumentID });
                }

                if (!IsUserAccess)
                {
                    TempData["ErrorMessage"] = "Bạn không có quyền đánh giá tài liệu này ";
                    ModelState.AddModelError(string.Empty, "Bạn không có quyền đánh giá tài liệu này ");
                    return RedirectToPage(new { id = DocumentID });
                }
            }

            //check if user has rated
            var checkRatingResponse = await client.GetAsync($"documents/check_user_rated?documentId={DocumentID}");
            if (checkRatingResponse.StatusCode == HttpStatusCode.BadRequest)
            {
                IsUserRated = true;
            }

            var rating = new RatingDTO
            {
                DocumentID = DocumentID,
                Star = Rating
            };
            
            var response = await client.PostAsJsonAsync("Documents/rating", rating);
            if (!response.IsSuccessStatusCode)
            {
                ModelState.AddModelError(string.Empty, "Failed to add rating.");
            }
            return RedirectToPage(new { id = DocumentID });
        }

        public async Task<IActionResult> OnPostPurchaseAsync(Guid planId, string planName)
        {
            if (!User.Identity?.IsAuthenticated ?? true)
            {
                return RedirectToPage("/Login");
            }

            var client = _httpClientFactory.CreateClient("ApiClient");

            // Tạo payload gửi lên API
            var paymentPayload = new
            {
                orderId = planId,
                orderType = 2 // Enum: PaymentType.Premium
            };

            var content = new StringContent(
                JsonSerializer.Serialize(paymentPayload),
                Encoding.UTF8,
                "application/json");

            try
            {
                var apiUrl = $"{GetApiBaseUrl()}/api/payment/create";
                var response = await client.PostAsync(apiUrl, content);

                var responseBody = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    var result = JsonSerializer.Deserialize<ApiResponse>(responseBody, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                    if (result?.Status == true)
                    {
                        TempData["Success"] = result.Message ?? "Mua gói Premium thành công.";
                    }
                    else
                    {
                        TempData["Error"] = result?.Message ?? "Giao dịch thất bại.";
                    }
                }
                else
                {
                    var errorResult = JsonSerializer.Deserialize<ApiResponse>(responseBody, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                    TempData["Error"] = errorResult?.Message ?? "Không thể tạo đơn hàng.";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Lỗi khi tạo đơn hàng: " + ex.Message;
            }

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostReportAsync(string reportReason, Guid id)
        {
            var client = _httpClientFactory.CreateClient("ApiClient");
            var apiUrl = $"{_configuration["ApiSettings:BaseUrl"]}/api/Report/ReportContent";

            if (string.IsNullOrWhiteSpace(reportReason))
            {
                ModelState.AddModelError("ReportReason", "Vui lòng nhập lý do báo cáo.");
                return Page();
            }

            var reportRequest = new ReportResponsDto
            {
                TargetId = id,
                ReportType = 1, // 1 = loại báo cáo mặc định (có thể tùy chỉnh thêm enum nếu cần)
                Description = reportReason,
                IsDocument = true
            };

            // ✅ Sửa lỗi: Gửi đúng reportRequest, trước đây gửi nhầm FlashcardSet
            var response = await client.PostAsJsonAsync(apiUrl, reportRequest);

            if (!response.IsSuccessStatusCode)
            {
                try
                {
                    var errorObj = await response.Content.ReadFromJsonAsync<ErrorResponse>();
                    TempData["Error"] = errorObj.Message;
                }
                catch
                {
                    ModelState.AddModelError(string.Empty, "Đã xảy ra lỗi khi gửi báo cáo.");
                }

                return RedirectToPage(new { id }); // Trả về đúng trang theo id
            }


            TempData["Success"] = "Báo cáo đã được gửi. Cảm ơn bạn!";
            return RedirectToPage(new { id });
        }
    }
}
