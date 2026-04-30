using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class PurchaseDetailsDTO
    {

        public int? PurchaseId { get; set; }

        public int? ProductId { get; set; }
        public ProductDTO? Product { get; set; }
    }
}
