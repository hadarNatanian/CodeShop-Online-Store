using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace IDal
{
    public interface IPurchaseDal
    {
        Task<List<DTO.PurchaseDTO>> GetClosedPurchases(int customerId);
        Task<DTO.PurchaseDTO> ClosePurchase(int customerId);

    }
}
