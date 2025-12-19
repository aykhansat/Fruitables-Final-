using Domain.Common;
namespace Domain.Entities
{
    public class Basket : IEntityBase
    {
        
        public Product Product { get; set; } = null!;
        public int ProductId { get; set; }
        public AppUser AppUser { get; set; } = null!;
        public string AppUserId { get; set; } = null!;
        public int Count { get; set; }
    }
}
