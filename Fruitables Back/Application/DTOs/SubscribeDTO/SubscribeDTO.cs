using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.SubscribeDTO
{
    public class SubscribeDTO
    {
        public string Email { get; set; } = null!;
        public DateTime Created { get; set; }
    }
}
