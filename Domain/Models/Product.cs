namespace Domain.Models
{
    public sealed class Product : BaseEntity
    {
        public int Count { get; set; }
        public decimal Price { get; set; }
        public Category CategoryId { get; set; }
    }
}
