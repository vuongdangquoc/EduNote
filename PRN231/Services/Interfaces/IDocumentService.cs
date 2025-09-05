using PRN231.DTOs.Document;
using PRN231.Models;
using PRN231.Models.Enums;

namespace PRN231.Services.Interfaces
{
    public interface IDocumentService : IGenericService<Document>
    {
        Task<DocumentListResponse> GetAllDocumentAsync();
        Task<DocumentListResponse> GetAllPendingDocumentAsync();
        Task<DocumentDetailResponseDTO> GetDocumentDetailByIdAsync(Guid id);
        Task<DocumentResponseDTO> GetDocumentByIdAsync(Guid id);
        Task<List<DocumentResponseDTO>> GetRelatedDocumentByIdAsync(Guid id);
        Task<DocumentListResponse> GetDocumentsByUserIdAsync(Guid userId);
        Task<DocumentListResponse> GetFilterDocumentsAsync(Guid? userId, DocumentFilterRequest? documentFilterRequest);
        Task<bool> IncreaseViewAsync(Guid id);
        Task<DocumentListResponse> GetFilterDocumentsByUserIdAsync(Guid userId,DocumentFilterRequest? documentFilterRequest);
        Task<DocumentListResponse> GetFilterPaymentDocumentsByUserIdAsync(Guid userId, DocumentFilterRequest? documentFilterRequest);
        Task<DocumentResponseDTO> AddDocumentAsync(Guid userId, DocumentCreateDTO documentCreateDTO);
        Task<DocumentResponseDTO> EditDocumentAsync(Guid id, Guid userId, DocumentEditDTO documentEditDTO);
        Task<bool> DeleteDocumentAsync(Guid id, Guid userId);

        Task<bool> ChangeStatusAsync(Guid id, Guid userId, StatusCode status);
        Task<bool> ReviewDocumentAsync(Guid id, StatusCode status);
        Task<bool> DeactivateAsync(Guid id);
        Task<List<SoldDocumentResponse>> GetSoldDocumentsByOwnerAsync(Guid ownerId, DocumentFilterRequest? filter);

	}
}
