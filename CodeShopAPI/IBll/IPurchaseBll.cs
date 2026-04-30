using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IBll
{
    public interface IPurchaseBll
    {
        Task<List<DTO.PurchaseDTO>> GetPurchases(int customerId);
        Task<DTO.PurchaseDTO> ClosePurchase(int customerId);
    }
}
