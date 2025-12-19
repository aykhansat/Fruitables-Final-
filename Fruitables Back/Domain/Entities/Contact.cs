using Domain.Common;
namespace Domain.Entities
{
    public class Contact : IEntityBase
    {
        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Message { get; set; } = null!;
        public bool IsAnswer { get; set; }
    }
}
