namespace PRN231.DTOs.Premium
{
    public class CreatePremiumDto
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public decimal Discount { get; set; }
        public int ExpiredDate { get; set; }
    }
}
