using PRN231.Models.Enums;
using PRN231.Models;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace PRN231.DTOs.Document
{
    public class DocumentCreateDTO
    {

        [Required]
        public string Title { get; set; }

        [Required]
        public string Description { get; set; }

        public string? FilePath { get; set; }

        [Required]
        public decimal Price { get; set; } = 0.0m;

        public DocumentType Type { get; set; } = DocumentType.Free;
        public List<string>? Tags { get; set; }
    }
}
