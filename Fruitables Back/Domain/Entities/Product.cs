using Domain.Common;
namespace Domain.Entities
{
    public class Product : IEntityBase
    {
        //public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Image { get; set; }
        public decimal Price { get; set; }
        public int CategoryId { get; set; }
        public Category Category { get; set; }
        //public DateTime CreatedDate { get; set; } = DateTime.Now;
        //public bool IsDeleted { get; set; } = false;
    }
}
