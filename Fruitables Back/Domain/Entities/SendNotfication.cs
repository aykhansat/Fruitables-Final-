using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class SendNotfication
    {
        public string UserId { get; set; } = null!;
        public string ProductId { get; set; } = null!;
        public AppUser? User { get; set; } = null!;
        public Product? Product { get; set; } = null!;
    }
}
