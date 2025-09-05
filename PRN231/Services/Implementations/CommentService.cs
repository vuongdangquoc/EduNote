using Microsoft.EntityFrameworkCore;
using PRN231.DTOs.Comment;
using PRN231.DTOs.Document;
using PRN231.Helpers;
using PRN231.Models;
using PRN231.Repositories.Interfaces;
using PRN231.Services.Interfaces;

namespace PRN231.Services.Implementations
{
    public class CommentService : GenericService<Models.Comment>, ICommentService
    {
        private readonly ICommentRepository _commentRepository;
        public CommentService(ICommentRepository repository) : base(repository)
        {
            _commentRepository = repository;
        }

        public Task<bool> AddComment(Guid userID, CommentCreateDTO commentCreateDTO)
        {
            if (commentCreateDTO == null)
            {
                throw new ArgumentNullException(nameof(commentCreateDTO), "DocumentCreateDTO cannot be null");
            }

            //validate request
            ValidationHelper.ValidateModel(commentCreateDTO);

            var comment = new Comment
            {
                ID = Guid.NewGuid(),
                DocumentID = commentCreateDTO.DocumentID,
                UserID = userID,
                Content = commentCreateDTO.Content,
                ParentCommentID = commentCreateDTO.ParentCommentID,
                CreatedAt = DateTime.Now
            };

            return _commentRepository.AddAsync(comment);
        }

        public async Task<List<CommentDTO>> GetCommentsByDocumentIdAsync(Guid documentId)
        {
            if(documentId == Guid.Empty)
            {
                throw new ArgumentException("Document ID cannot be empty.", nameof(documentId));
            }
            var query = _commentRepository.GetCommentsByDocumentIdAsync(documentId)
                        .Include(x => x.User);
            var comments = await  query.ToListAsync();
            if (comments.Any())
            {
                return comments.Select(x => x.ToResponseDTO()).ToList();
            }
            return new List<CommentDTO>(); 
        }
        
    }
}
