namespace DataAccessLayer.Models
{
    public class Customer : BaseEntity
    {
        public string Email { get; set; } = string.Empty;
        public Guid CompanyId { get; set; }
    }
}