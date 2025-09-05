using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PRN231.DTOs.Comment;
using PRN231.DTOs.Document;
using PRN231.DTOs.Rating;
using PRN231.Services.Interfaces;
using System.Security.Claims;

namespace PRN231.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DocumentsController : ControllerBase
    {
        private readonly IDocumentService _documentService;
        private readonly ICommentService _commentService;
        private readonly IRatingService _ratingService;
        private readonly IAppUserService _appUserSerivce;
        public DocumentsController(IDocumentService documentService, ICommentService commentService, IRatingService ratingService, IAppUserService appUserSerivce)
        {
            _documentService = documentService;
            _commentService = commentService;
            _ratingService = ratingService;
            _appUserSerivce = appUserSerivce;
        }

        // GET: api/documents
        [HttpGet]
        public async Task<IActionResult> GetFilterDocuments([FromQuery] DocumentFilterRequest? documentFilterRequest)
        {
            var documents = new DocumentListResponse();
            //Retrieve the document by id

            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null || !Guid.TryParse(userIdClaim, out Guid userId))
            {
                documents = await _documentService.GetFilterDocumentsAsync(null, documentFilterRequest);
            }
            else
            {
                documents = await _documentService.GetFilterDocumentsAsync(userId, documentFilterRequest);
            }
            //Retrieve the document by id

            return Ok(documents);
        }

        [HttpGet("pending")]
        [Authorize(Roles = "Moderator, Admin")]
        public async Task<IActionResult> GetPendingDocuments()
        {

            var documents = new DocumentListResponse();

            documents = await _documentService.GetAllPendingDocumentAsync();

            return Ok(documents);
        }

        [Authorize]
        [HttpGet("purchased")]
        public async Task<IActionResult> GetPurchasedDocumentsAsync([FromQuery] DocumentFilterRequest? documentFilterRequest)
        {
            var documents = new DocumentListResponse();
            //Retrieve the document by id

            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null || !Guid.TryParse(userIdClaim, out Guid userId))
            {
                return Unauthorized("User ID is not valid or not provided.");
            }
            else
            {
                documents = await _documentService.GetFilterPaymentDocumentsByUserIdAsync(userId, documentFilterRequest);
            }
            //Retrieve the document by id

            return Ok(documents);
        }

        // GET: api/documents/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetDocumentById(Guid id)
        {
            //validate the id
            if (id == Guid.Empty)
            {
                return BadRequest("Invalid document ID provided.");
            }

            //Retrieve the document by id
            var documents = await _documentService.GetDocumentByIdAsync(id);

            return Ok(documents);
        }

        // GET: api/documents/detail/5
        [HttpGet("detail/{id}")]
        public async Task<IActionResult> GetDocumentDetailById(Guid id)
        {
            //validate the id
            if (id == Guid.Empty)
            {
                return BadRequest("Invalid document ID provided.");
            }

            //Retrieve the document by id
            var documents = await _documentService.GetDocumentDetailByIdAsync(id);

            return Ok(documents);
        }

        [HttpGet("related/{id}")]
        public async Task<IActionResult> GetRelatedDocument(Guid id)
        {
            var relatedDocument = await _documentService.GetRelatedDocumentByIdAsync(id);
            if (relatedDocument == null)
            {
                return NotFound($"No related documents found for document ID {id}.");
            }
            return Ok(relatedDocument);
        }

        [Authorize]
        [HttpGet("created")]
        public async Task<IActionResult> GetCreatedDocuments([FromQuery] DocumentFilterRequest? documentFilterRequest)
        {
            //validate the id
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null || !Guid.TryParse(userIdClaim, out Guid userId))
            {
                return Unauthorized("User ID is not valid or not provided.");
            }
            //Retrieve the document by id
            var documents = await _documentService.GetFilterDocumentsByUserIdAsync(userId, documentFilterRequest);

            return Ok(documents);
        }

        // GET: api/documents/5
        [HttpGet("Author/{userId}")]
        public async Task<IActionResult> GetDocumentsByUserId(Guid userId, [FromQuery] DocumentFilterRequest? documentFilterRequest)
        {
            //validate the id
            if (userId == Guid.Empty)
            {
                return BadRequest("Invalid userID");
            }

            //Retrieve the document by id
            var documents = await _documentService.GetFilterDocumentsByUserIdAsync(userId, documentFilterRequest);

            return Ok(documents);
        }

        // POST: api/documents
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> CreateDocument([FromForm] DocumentCreateDTO document, IFormFile file)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null || !Guid.TryParse(userIdClaim, out Guid userId))
            {
                return Unauthorized("User ID is not valid or not provided.");
            }
            //Validate the document creation request
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            //Validate file upload
            if (file == null || file.Length == 0)
            {
                return BadRequest("No file uploaded.");
            }

            //Add file to wwwroot
            string webRootPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
            string baseDirectory = "Documents";
            string newFolder = Path.Combine(webRootPath, baseDirectory, userIdClaim);
            Directory.CreateDirectory(newFolder);
            string uniqueFileName = $"{Guid.NewGuid()}_{file.FileName}";
            string filePath = Path.Combine(newFolder, uniqueFileName);
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }
            document.FilePath = Path.Combine(userIdClaim, uniqueFileName);

            //Add document to database
            var createdDocument = await _documentService.AddDocumentAsync(userId, document);

            return CreatedAtAction(nameof(GetDocumentDetailById), new { id = createdDocument.ID }, createdDocument);
        }

        // PUT: api/documents/{id}
        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateDocument(Guid id, [FromForm] DocumentEditDTO document, IFormFile? file)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null || !Guid.TryParse(userIdClaim, out Guid userId))
            {
                return Unauthorized("User ID is not valid or not provided.");
            }
            //validate the id
            if (id == Guid.Empty)
            {
                throw new ArgumentNullException(nameof(id), "Id cannot be empty");
            }

            //validate the model state
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            //Get document by id
            var documentToUpdate = await _documentService.GetByIdAsync(id);
            if (documentToUpdate == null)
            {
                return NotFound($"Document with ID {id} not found.");
            }
            if(documentToUpdate.Status == Models.Enums.StatusCode.Approved || documentToUpdate.Status == Models.Enums.StatusCode.Deleted)
            {
                //Verify User to update the document
                if (userId != documentToUpdate.UserID)
                {
                    return Unauthorized("You are not authorized to delete this document.");
                }

                //Resolve file
                string webRootPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
                string baseDirectory = "Documents";
                string DirectoryPath = Path.Combine(webRootPath, baseDirectory, documentToUpdate.UserID.ToString());
                string oldFilePath = string.Empty;
                if (documentToUpdate.SnapshotPath != null)
                    oldFilePath = Path.Combine(webRootPath, baseDirectory, documentToUpdate.SnapshotPath);
                if (file != null && file.Length > 0)
                {
                    string directoryPath = Path.GetDirectoryName(DirectoryPath);
                    if (!Directory.Exists(directoryPath))
                    {
                        Directory.CreateDirectory(directoryPath);
                    }
                    string newFilePath = Path.Combine(DirectoryPath, file.FileName);
                    if (!String.IsNullOrEmpty(oldFilePath) && System.IO.File.Exists(oldFilePath))
                    {
                        System.IO.File.Delete(oldFilePath);
                    }

                    string uniqueFileName = $"{Guid.NewGuid()}_{file.FileName}";
                    string filePath = Path.Combine(DirectoryPath, uniqueFileName);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        file.CopyTo(stream);
                    }

                    document.SnapshotPath = documentToUpdate.FilePath;
                    document.FilePath = Path.Combine(userIdClaim, file.FileName);
                }
                else
                {
                    document.FilePath = documentToUpdate.FilePath;
                }

                //update document to database
                var updatedDocument = await _documentService.EditDocumentAsync(id, userId, document);

                return Ok(updatedDocument);
            }
            return BadRequest();
            
        }

        // DELETE: api/documents/{id}
        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDocument(Guid id)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null || !Guid.TryParse(userIdClaim, out Guid userId))
            {
                return Unauthorized("User ID is not valid or not provided.");
            }
            // Validate the id
            if (id == Guid.Empty)
            {
                return BadRequest("Invalid document ID provided.");
            }
            // Validate the userId
            if (userId == Guid.Empty)
            {
                return BadRequest("Invalid user ID provided.");
            }
            // Check if the document exists
            var document = await _documentService.GetByIdAsync(id);
            if (document == null)
            {
                return NotFound($"Document with ID {id} not found.");
            }
            // Check if the user is authorized to delete the document
            if (document.UserID != userId)
            {
                return Unauthorized("You are not authorized to delete this document.");
            }

            // Delete the document
            var isDeleted = await _documentService.DeleteDocumentAsync(id, userId);
            if (!isDeleted)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Error deleting document.");
            }
            // Optionally, delete the file from the server
            string webRootPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
            string baseDirectory = "Documents";
            string filePath = Path.Combine(webRootPath, baseDirectory, document.FilePath);
            if (System.IO.File.Exists(filePath))
            {
                System.IO.File.Delete(filePath);
            }
            return Ok($"Document with ID {id} deleted successfully.");
        }

        [Authorize]
        [HttpPut("hide/{documentId}")]
        public async Task<IActionResult> HideDocument( Guid documentId)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null || !Guid.TryParse(userIdClaim, out Guid userId))
            {
                return Unauthorized("User ID is not valid or not provided.");
            }
            // Validate the documentId
            if (documentId == Guid.Empty)
            {
                return BadRequest("Invalid document ID provided.");
            }
            // Check if the document exists
            var document = await _documentService.GetByIdAsync(documentId);
            if (document == null)
            {
                return NotFound($"Document with ID {documentId} not found.");
            }
            // Check if the user is authorized to hide the document
            if (document.UserID != userId)
            {
                return Unauthorized("You are not authorized to hide this document.");
            }
            if (document.Status != Models.Enums.StatusCode.Approved)
            {
                return BadRequest("Document is not approved, cannot unhide.");
            }
            // Hide the document
            var result = await _documentService.ChangeStatusAsync(documentId, userId, Models.Enums.StatusCode.Deleted);
            if (!result)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Error hiding document.");
            }
            return Ok($"Document with ID {documentId} hidden successfully.");
        }


        [Authorize]
        [HttpPut("unHide/{documentId}")]
        public async Task<IActionResult> UnHideDocument( Guid documentId)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null || !Guid.TryParse(userIdClaim, out Guid userId))
            {
                return Unauthorized("User ID is not valid or not provided.");
            }
            // Validate the documentId
            if (documentId == Guid.Empty)
            {
                return BadRequest("Invalid document ID provided.");
            }
            // Check if the document exists
            var document = await _documentService.GetByIdAsync(documentId);
            if (document == null)
            {
                return NotFound($"Document with ID {documentId} not found.");
            }
            // Check if the user is authorized to hide the document
            if (document.UserID != userId)
            {
                return Unauthorized("You are not authorized to hide this document.");
            }
            if(document.Status != Models.Enums.StatusCode.Deleted)
            {
                return BadRequest("Document is not approved, cannot unhide.");
            }
            // Hide the document
            var result = await _documentService.ChangeStatusAsync(documentId, userId, Models.Enums.StatusCode.Approved);
            if (!result)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Error hiding document.");
            }
            return Ok($"Document with ID {documentId} hidden successfully.");
        }


        [HttpPut("approve/{documentId}")]
        [Authorize(Roles = "Moderator, Admin")]
        public async Task<IActionResult> ApproveDocument(Guid documentId)
        {
            // Validate the documentId
            if (documentId == Guid.Empty)
            {
                return BadRequest("Invalid document ID provided.");
            }
            // Check if the document exists
            var document = await _documentService.GetByIdAsync(documentId);
            if (document == null)
            {
                return NotFound($"Document with ID {documentId} not found.");
            }
            if (document.Status != Models.Enums.StatusCode.Pending)
            {
                return BadRequest("Document is not pending, cannot unhide.");
            }
            // Hide the document
            var result = await _documentService.ReviewDocumentAsync(documentId, Models.Enums.StatusCode.Approved);
            if (!result)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Error hiding document.");
            }
            return Ok($"Document with ID {documentId} approved .");
        }

        [HttpPut("reject/{documentId}")]
        [Authorize(Roles = "Moderator, Admin")]
        public async Task<IActionResult> RejectDocument(Guid documentId)
        {
            // Validate the documentId
            if (documentId == Guid.Empty)
            {
                return BadRequest("Invalid document ID provided.");
            }
            // Check if the document exists
            var document = await _documentService.GetByIdAsync(documentId);
            if (document == null)
            {
                return NotFound($"Document with ID {documentId} not found.");
            }
            if (document.Status != Models.Enums.StatusCode.Pending)
            {
                return BadRequest("Document is not pending, cannot unhide.");
            }
            // Hide the document
            var result = await _documentService.ReviewDocumentAsync(documentId, Models.Enums.StatusCode.Rejected);
            if (!result)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Error hiding document.");
            }
            return Ok($"Document with ID {documentId} reject successfully.");
        }

        [Authorize]
        [HttpPost("addComment")]
        public async Task<IActionResult> AddComment([FromBody] CommentCreateDTO commentCreateDTO)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null || !Guid.TryParse(userIdClaim, out Guid userId))
            {
                return Unauthorized("User ID is not valid or not provided.");
            }
            // Validate the comment creation request
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            // Add the comment
            var result = await _commentService.AddComment(userId, commentCreateDTO);
            if (!result)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Error adding comment.");
            }
            return Ok("Comment added successfully.");
        }

        [Authorize]
        [HttpPost("rating")]
        public async Task<IActionResult> AddRating([FromBody] RatingDTO? ratingDTO)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null || !Guid.TryParse(userIdClaim, out Guid userId))
            {
                return Unauthorized("User ID is not valid or not provided.");
            }
            // Validate the rating creation request
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var document = await _documentService.GetByIdAsync(ratingDTO.DocumentID);
            if (document == null)
            {
                return NotFound($"Document with ID {ratingDTO.DocumentID} not found.");
            }
            if (document.Type == Models.Enums.DocumentType.Premium)
            {
                // Check if the user has access to the document
                var hasAccess = await _appUserSerivce.CheckUserBuyDocument(userId, ratingDTO.DocumentID);
                if (!hasAccess)
                {
                    return Unauthorized("You do not have access to this document.");
                }
            }
            // Add the rating
            var result = await _ratingService.AddRatingAsync(userId, ratingDTO);
            if (!result)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Error adding rating.");
            }
            return Ok("Rating added successfully.");
        }

        [HttpGet("check_user_access")]
        public async Task<IActionResult> CheckAccess(Guid documentId)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null || !Guid.TryParse(userIdClaim, out Guid userId))
            {
                return Unauthorized("User ID is not valid or not provided.");
            }
            // Validate the userId and documentId
            if (userId == Guid.Empty || documentId == Guid.Empty)
            {
                return BadRequest("User ID and Document ID cannot be empty.");
            }
            // Check if the user has access to the document
            var hasAccess = await _appUserSerivce.CheckUserBuyDocument(userId, documentId);
            if (!hasAccess)
            {
                return Unauthorized("You do not have access to this document.");
            }
            return Ok("You have access to this document.");
        }

        [HttpGet("check_user_rated")]
        public async Task<IActionResult> CheckRated([FromQuery] Guid documentId)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null || !Guid.TryParse(userIdClaim, out Guid userId))
            {
                return Unauthorized("User ID is not valid or not provided.");
            }
            // Validate the userId and documentId
            if (userId == Guid.Empty || documentId == Guid.Empty)
            {
                return BadRequest("User ID and Document ID cannot be empty.");
            }
            // Check if the user has access to the document
            var hasRated = await _appUserSerivce.CheckIfUserRatedDocument(userId, documentId);
            if (hasRated)
            {
                return BadRequest("You haved rated this document.");
            }
            return Ok("Ok");
        }

        [HttpPost("{id}/increase_view")]
        public async Task<IActionResult> IncreaseView(Guid id)
        {
            // Validate the comment creation request
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            // Add the comment
            var result = await _documentService.IncreaseViewAsync(id);
            if (!result)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Error increase view.");
            }
            return Ok("Successfully.");

        }
        // Ngoc nam - Dem so tai lieu
        [HttpGet("Count")]
        public async Task<IActionResult> GetCountDocuments()
        {
            var dto = await _documentService.GetAllAsync();
            var count = dto.Count();
            return Ok(count);
        }

        /// <summary>
        /// Người làm: Vũ Khánh Hoàng - Gỡ tài liệu khỏi hệ thống khi bị report.
        /// </summary>
        [HttpPut("DeactivateFromReport/{id:guid}")]
        public async Task<IActionResult> DeactivateFromReport(Guid id)
        {
            bool success = await _documentService.DeactivateAsync(id);
            if (success)
            {
                return Ok("Gỡ nội dung thành công!");
            }
            else
            {
                return BadRequest("Gỡ nội dung thất bại.");
            }
        }

		/// <summary>
		/// Người làm: DucNH
		/// </summary>
		[Authorize]
		[HttpGet("sold")]
		public async Task<IActionResult> GetSoldDocumentsAsync([FromQuery] DocumentFilterRequest? documentFilterRequest)
		{
			// ✅ Lấy UserId từ token
			var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
			if (userIdClaim == null || !Guid.TryParse(userIdClaim, out Guid userId))
			{
				return Unauthorized("User ID is not valid or not provided.");
			}

			// ✅ Gọi service lấy danh sách document đã bán + số lượt bán
			var soldDocuments = await _documentService.GetSoldDocumentsByOwnerAsync(userId, documentFilterRequest);

			// ✅ Map sang DocumentResponseDTO
			var dtoList = soldDocuments.Select(d => new DocumentResponseDTO
			{
				ID = d.DocumentId,
				Title = d.Title,
				Price = d.Price,
				TotalSold = d.TotalSold ?? 0
			}).ToList();

			// ✅ Bọc vào DocumentListResponse để FE vẫn deserialize được
			var response = new DocumentListResponse
			{
				Items = dtoList,
				TotalCount = dtoList.Count
			};

			return Ok(response);
		}


	}
}
