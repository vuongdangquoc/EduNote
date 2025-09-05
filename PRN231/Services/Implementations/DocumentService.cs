using Azure.Core;
using Microsoft.EntityFrameworkCore;
using PRN231.DTOs.Document;
using PRN231.Helpers;
using PRN231.Models;
using PRN231.Models.Enums;
using PRN231.Repositories.Interfaces;
using PRN231.Services.Interfaces;
using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;

namespace PRN231.Services.Implementations
{
    public class DocumentService : GenericService<Document>, IDocumentService
    {
        private readonly IDocumentRepository _documentRepository;
        private readonly ITagRepository _tagRepository;
        public DocumentService(IDocumentRepository repository,ITagRepository tagRepository) : base(repository)
        {
            _documentRepository = repository;
            _tagRepository = tagRepository;
        }

        public async Task<DocumentListResponse> GetAllDocumentAsync()
        {
            var documentList = new DocumentListResponse();
            var documents = await _documentRepository.GetAllDocument()
                                    .Include(x => x.User)
                                    .Include(x => x.Ratings)
                                    .Include(x => x.Tags)
                                    .ToListAsync(); 
            if (documents.Any())
            {
                var totalCount = documents.Count();
                var listDocumentDTO = documents.Select(x => x.ToResponseDTO()).ToList();
                documentList.Items = listDocumentDTO;
                documentList.TotalCount = totalCount;
            }

            return documentList;
        }

        public async Task<DocumentListResponse> GetAllPendingDocumentAsync()
        {
            var documentList = new DocumentListResponse();
            var documents = await _documentRepository.GetAllDocument()
                                    .Include(x => x.User)
                                    .Include(x => x.Tags)
                                    .Where(x => x.Status == StatusCode.Pending)
                                    .ToListAsync();
            if (documents.Any())
            {
                var totalCount = documents.Count();
                var listDocumentDTO = documents.Select(x => x.ToResponseDTO()).ToList();
                documentList.Items = listDocumentDTO;
                documentList.TotalCount = totalCount;
            }

            return documentList;
        }
        public async Task<DocumentDetailResponseDTO> GetDocumentDetailByIdAsync(Guid id)
        {
            if (id == Guid.Empty)
            {
                throw new ArgumentNullException(nameof(id), "Id cannot be empty");
            }
            var document = await _documentRepository.GetAllDocument()
                .Include(d => d.User)
                .Include(d => d.Ratings)
                .Include(d => d.Tags)
                .Include(d => d.Comments)
                    .ThenInclude(c => c.User)
                .FirstOrDefaultAsync(d => d.ID == id); ;
            if (document == null)
            {
                throw new KeyNotFoundException($"Document with ID {id} not found.");
            }
            return document.ToResponseDetailDTO();
        }

        public async Task<DocumentListResponse> GetDocumentsByUserIdAsync(Guid userId)
        {
            if (userId == Guid.Empty)
            {
                throw new ArgumentNullException(nameof(userId), "userId cannot be empty");
            }
            var documents = await _documentRepository.GetDocumentsByUserIdAsync(userId)
                                    .Include(x => x.User)
                                    .Include(x => x.Ratings)
                                    .Include(x => x.Tags)
                                    .ToListAsync();
            if (documents == null || !documents.Any())
            {
                throw new KeyNotFoundException($"No documents found for User ID {userId}.");
            }
            var totalCount = documents.Count();
            var documentList = new DocumentListResponse
            {
                Items = documents.Select(x => x.ToResponseDTO()).ToList(),
                TotalCount = totalCount
            };
            return documentList;
        }

        public async Task<DocumentListResponse> GetFilterDocumentsAsync(Guid? userId, DocumentFilterRequest? documentFilterRequest)
        {
            var documentList = new DocumentListResponse();
            var query = _documentRepository.GetAllDocument()
                .Include(x => x.User)
                .Include(x => x.Tags)
                .Include(x => x.Ratings)
                .Include(x => x.Payment)
                .AsQueryable();
            var result = await GetFilterByQuery(query, userId, documentFilterRequest);
            return result;

        }

        public async Task<DocumentResponseDTO> AddDocumentAsync(Guid userID, DocumentCreateDTO documentCreateDTO)
        {
            if (userID == Guid.Empty)
            {
                throw new ArgumentException("User ID cannot be empty.", nameof(userID));
            }
            if (documentCreateDTO == null)
            {
                throw new ArgumentNullException(nameof(documentCreateDTO), "DocumentCreateDTO cannot be null");
            }

            //validate request
            ValidationHelper.ValidateModel(documentCreateDTO);

            if(documentCreateDTO.FilePath == null)
            {
                throw new ArgumentNullException(nameof(documentCreateDTO), "filePath cannot be null");
            }

            var listTag = new List<Tag>();
            if (documentCreateDTO.Tags != null && documentCreateDTO.Tags.Any())
            {
               listTag =  await SolveTags(documentCreateDTO.Tags);
            }
            var document = new Document
            {
                ID = Guid.NewGuid(),
                Title = documentCreateDTO.Title,
                Description = documentCreateDTO.Description,
                FilePath = documentCreateDTO.FilePath,
                Price = documentCreateDTO.Price,
                Status = StatusCode.Pending,
                UserID = userID,
                CreatedAt = DateTime.Now,
                Type = documentCreateDTO.Type,
                Tags = listTag,
            };
            var isSuccess = await _documentRepository.AddAsync(document);
            if (isSuccess)
            {
                var d = await _documentRepository.GetDocumentsByIdAsync(document.ID, d => d.User, d => d.Comments, d => d.Ratings, d=> d.Tags);
               return  d.ToResponseDTO();
            }
            return new DocumentResponseDTO();
        }

        public async Task<DocumentResponseDTO> EditDocumentAsync(Guid id, Guid userId, DocumentEditDTO documentEditDTO)
        {
            if (id == Guid.Empty)
            {
                throw new ArgumentNullException(nameof(id), "Id cannot be empty");
            }

            if (documentEditDTO == null)
            {
                throw new ArgumentNullException(nameof(documentEditDTO), "DocumentEditDTO cannot be null");
            }

            //validate request
            ValidationHelper.ValidateModel(documentEditDTO);

            if (documentEditDTO.FilePath == null)
            {
                throw new ArgumentNullException(nameof(documentEditDTO), "filePath cannot be null");
            }

            var document = await _documentRepository.GetDocumentsByIdAsync(id, d => d.User, d => d.Comments, d => d.Ratings, d => d.Tags);
            if (document == null)
            {
                throw new KeyNotFoundException($"Document with ID {id} not found.");
            }
            if (document.UserID != userId)
            {
                throw new UnauthorizedAccessException("You do not have permission to edit this document.");
            }
            
            document.ID = documentEditDTO.ID;
            document.Title = documentEditDTO.Title;
            document.Description = documentEditDTO.Description;
            document.FilePath = documentEditDTO.FilePath;
            document.SnapshotPath = documentEditDTO.SnapshotPath;
            document.Price = documentEditDTO.Price;
            document.Type = documentEditDTO.Type;
            document.UpdatedAt = DateTime.Now;

            // Handle tags properly
            if (documentEditDTO.Tags != null && documentEditDTO.Tags.Any())
            {
                // Get the new tags
                var newTags = await SolveTags(documentEditDTO.Tags);

                // Remove tags that are no longer needed
                var tagsToRemove = document.Tags.Where(t => !newTags.Any(nt => nt.ID == t.ID)).ToList();
                foreach (var tag in tagsToRemove)
                {
                    document.Tags.Remove(tag);
                }

                // Add new tags that don't already exist
                var tagsToAdd = newTags.Where(nt => !document.Tags.Any(t => t.ID == nt.ID)).ToList();
                foreach (var tag in tagsToAdd)
                {
                    document.Tags.Add(tag);
                }
            }
            else
            {
                // Clear all tags if no tags provided
                document.Tags.Clear();
            }


            var isSuccess = await _documentRepository.UpdateAsync(document);
            if (isSuccess)
            {
                return document.ToResponseDTO();
            }
            return new DocumentResponseDTO();
        }

        private async Task<List<Tag>> SolveTags(List<string> tagNames)
        {
            var result = new List<Tag>();
            var listTagNotExist = new List<Tag>();

            var normalizedNames = tagNames
            .Where(n => !string.IsNullOrWhiteSpace(n))
            .Select(n => n.Trim().ToLowerInvariant())
            .Distinct()
            .ToList();

            foreach (var tagName in normalizedNames)
            {
                if (string.IsNullOrWhiteSpace(tagName))
                {
                    continue;
                }
                var existingTag = await _tagRepository.GetByNameAsync(tagName);
                if (existingTag == null)
                {
                    var newTag = new Tag { Name = tagName };
                    listTagNotExist.Add(newTag);
                    result.Add(newTag);
                }
                else
                {
                    result.Add(existingTag);
                }
                
            }
            if (listTagNotExist.Any())
            {
               await  _tagRepository.AddRangeAsync(listTagNotExist);
            } 
            
            return result;
        }

        public async Task<bool> DeleteDocumentAsync(Guid id, Guid userId)
        {
            if (id == Guid.Empty)
            {
                throw new ArgumentNullException(nameof(id), "Id cannot be empty");
            }
            if (userId == Guid.Empty)
            {
                throw new ArgumentNullException(nameof(userId), "UserId cannot be empty");
            }
            var document = await _documentRepository.GetByIdAsync(id);
            if (document == null)
            {
                throw new KeyNotFoundException($"Document with ID {id} not found.");
            }
            if (document.UserID != userId)
            {
                throw new UnauthorizedAccessException("You do not have permission to delete this document.");
            }
            return await _documentRepository.DeleteAsync(document.ID);
        }

        public async Task<DocumentResponseDTO> GetDocumentByIdAsync(Guid id)
        {
            if (id == Guid.Empty)
            {
                throw new ArgumentNullException(nameof(id), "Id cannot be empty");
            }
            var document = await _documentRepository.GetAllDocument()
                .Include(x => x.User)
                .Include(x => x.Ratings)
                .Include(x => x.Tags)
                .FirstOrDefaultAsync(d => d.ID == id); ;
            if (document == null)
            {
                throw new KeyNotFoundException($"Document with ID {id} not found.");
            }
            return document.ToResponseDTO();
        }

        public async Task<DocumentListResponse> GetFilterDocumentsByUserIdAsync(Guid userId, DocumentFilterRequest? documentFilterRequest)
        {
            var documentList = new DocumentListResponse();
            var query = _documentRepository.GetAllDocument()
                .Include(x => x.User)
                .Include(x => x.Ratings)
                .Include(x => x.Tags).Where(x => x.UserID == userId).AsQueryable();

            var result = await GetFilterByQuery(query, userId, documentFilterRequest);
            return result;
        }

        public async Task<bool> IncreaseViewAsync(Guid id)
        {
            if (id == Guid.Empty)
            {
                throw new ArgumentNullException(nameof(id), "Id cannot be empty");
            }
            var document = await _documentRepository.GetByIdAsync(id);
            if (document == null)
            {
                throw new KeyNotFoundException($"Document with ID {id} not found.");
            }
            document.View += 1;
            var result = await _documentRepository.UpdateAsync(document);
            return result;
        }

        public async Task<List<DocumentResponseDTO>> GetRelatedDocumentByIdAsync(Guid id)
        {
            if (id == Guid.Empty)
            {
                throw new ArgumentNullException(nameof(id), "Id cannot be empty");
            }
            var document = await _documentRepository.GetAllDocument()
                .Include(x => x.User)
                .Include(x => x.Ratings)
                .Include(x => x.Tags)
                .FirstOrDefaultAsync(d => d.ID == id);

            if (document == null)
            {
                throw new KeyNotFoundException($"Document with ID {id} not found.");
            }

            var keywords = document.Title
                .ToLower()
                .Split(' ', StringSplitOptions.RemoveEmptyEntries)
                .ToList();

            // Lấy danh sách ID của tag tài liệu gốc
            var tagIds = document.Tags.Select(t => t.ID).ToList();

            var otherDocs = await _documentRepository.GetAllDocument()
                .Include(x => x.User)
                .Include(x => x.Ratings)
                .Include(d => d.Tags)
                .Where(d => d.ID != id)
                .ToListAsync(); 

            var relatedDocs = otherDocs.Where(d =>
                d.Tags.Any(tag => tagIds.Contains(tag.ID))
                ||
                keywords.Any(word => d.Title.ToLower().Contains(word))
            ).Take(5).Select(x => x.ToResponseDTO()).ToList();

            return relatedDocs;
        }

        public async Task<DocumentListResponse> GetFilterPaymentDocumentsByUserIdAsync(Guid userId, DocumentFilterRequest? documentFilterRequest)
        {
            var query = _documentRepository.GetAllDocument()
                .Include(x => x.User)
                .Include(x => x.Ratings)
                .Include(x => x.Tags)
                .Include(x => x.Payment)
                .Where(x => x.Payment.Any(x => x.UserId == userId)).AsQueryable();

            var result = await GetFilterByQuery(query,userId, documentFilterRequest);
            return result;
        }

        private async Task<DocumentListResponse> GetFilterByQuery(IQueryable<Document> query,Guid? userId, DocumentFilterRequest? documentFilterRequest)
        {
            var documentList = new DocumentListResponse();
            if (userId != null)
            {
                query = query.Where(x => (x.Status == StatusCode.Approved) || (x.Payment.Any(p => p.UserId == userId && p.DocumentId == x.ID) && x.Status != StatusCode.Rejected) || (x.UserID == userId && x.Status == StatusCode.Approved));
            }
            else
            {
                query = query.Where(x => x.Status == StatusCode.Approved);
            }
            if (documentFilterRequest == null)
            {
                var documents = await query.ToListAsync();
                if (documents.Any())
                {
                    documentList.Items = documents.Select(x => x.ToResponseDTO()).ToList();
                    documentList.TotalCount = documents.Count();
                }
                return documentList;
            }

            if (documentFilterRequest.Search != null)
            {
                query = query.Where(d => d.Title.Contains(documentFilterRequest.Search)
                                        || d.Description.Contains(documentFilterRequest.Search)
                                        || d.Tags.Select(x => x.Name).Any(x => x.Contains(documentFilterRequest.Search)));
            }

            if (documentFilterRequest.Sort != null)
            {
                query = documentFilterRequest.Sort switch
                {
                    DocumentSort.Popular => query.OrderByDescending(d => d.View),
                    DocumentSort.Newest => query.OrderBy(d => d.CreatedAt),
                    DocumentSort.Oldest => query.OrderByDescending(d => d.CreatedAt),
                    DocumentSort.Rating => query.OrderByDescending(d => d.Ratings.Any()
                                                    ? d.Ratings.Average(r => r.Star) * Math.Log10(1 + d.Ratings.Count()) : 0),
                    _ => query
                };
            }

            if (documentFilterRequest.Type != null)
            {
                query = query.Where(d => d.Type == documentFilterRequest.Type);
            }

            query = query.Skip((documentFilterRequest.Page - 1) * documentFilterRequest.PageSize)
                .Take(documentFilterRequest.PageSize);
            var d = await query.Select(x => x.ToResponseDTO()).ToListAsync();
            var total = d.Count();
            documentList.TotalCount = total;
            documentList.Items = d;
            return documentList;
        }

        public async Task<bool> ChangeStatusAsync(Guid id, Guid userId, StatusCode status)
        {
            var document = await _documentRepository.GetByIdAsync(id);
            if (document == null)
            {
                throw new KeyNotFoundException($"Document with ID {id} not found.");
            }
            if (document.UserID != userId)
            {
                throw new UnauthorizedAccessException("You do not have permission to change the status of this document.");
            }
            document.Status = status;
            var result = await _documentRepository.UpdateAsync(document);
            return result;

        }

        public async Task<bool> DeactivateAsync(Guid id)
        {
            return await _documentRepository.DeactivateAsync(id);
        }

        public async Task<bool> ReviewDocumentAsync(Guid id, StatusCode status)
        {
            var document = await _documentRepository.GetByIdAsync(id);
            if (document == null)
            {
                throw new KeyNotFoundException($"Document with ID {id} not found.");
            }
            document.Status = status;
            var result = await _documentRepository.UpdateAsync(document);
            return result;
        }
        public async Task<List<SoldDocumentResponse>> GetSoldDocumentsByOwnerAsync(Guid ownerId, DocumentFilterRequest? filter)
		{
			return await _documentRepository.GetSoldDocumentsByOwnerAsync(ownerId, filter);
		}
    }
		


	}

