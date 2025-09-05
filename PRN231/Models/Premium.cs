using System.ComponentModel.DataAnnotations;

namespace PRN231.Models
{
    public class Premium
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public decimal Discount { get; set; }
        public int ExpiredDate { get; set; }

        public virtual ICollection<Payment> Payment { get; set; } = new List<Payment>();
    }
}
