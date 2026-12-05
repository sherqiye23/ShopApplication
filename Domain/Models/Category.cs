namespace Domain.Models
{
    public sealed class Category : BaseEntity
    {
        public List<Product> Products { get; set; } = new();
    }
}
