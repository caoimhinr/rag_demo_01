namespace DataAccessLayer.Models
{
    public class Product : BaseEntity
    {
        public decimal Price { get; set; }
        public int Stock { get; set; }
    }
}