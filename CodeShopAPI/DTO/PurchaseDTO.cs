using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class PurchaseDTO
    {
        public int PurchaseId { get; set; }

        public int? CustomerId { get; set; }

        public DateOnly? PurchaseDate { get; set; }

        public decimal? TotalAmount { get; set; }

        public string? Note { get; set; }

        public bool IsOpen { get; set; }

    }
}
