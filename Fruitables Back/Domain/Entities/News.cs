using Domain.Common;
namespace Domain.Entities
{
    public class News : IEntityBase
    {
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string? Image { get; set; } = null;
    }
}
