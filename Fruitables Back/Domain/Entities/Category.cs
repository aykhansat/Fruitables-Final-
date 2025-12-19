using Domain.Common;
namespace Domain.Entities
{
    public class Category : IEntityBase
    {
        //public int Id { get; set; }
        public string Name { get; set; }
        public int ProdcutId { get; set; }  
        public ICollection<Product> Products { get; set; } = [];
        //public DateTime CreatedDate { get; set; } = DateTime.Now;
        //public bool IsDeleted { get; set; } = false;
    }
}
