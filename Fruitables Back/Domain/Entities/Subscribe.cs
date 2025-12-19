using Domain.Common;


namespace Domain.Entities
{
    public class Subscribe : IEntityBase
    {
        public string Email { get; set; } = null!;
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    }
}
