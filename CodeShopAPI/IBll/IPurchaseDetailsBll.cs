using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IBll
{
    public interface IPurchaseDetailsBll
    {
        Task<DTO.PurchaseDTO> AddProduct(int customerId, int productId);
        Task AddProductList(int customerId, List<int> productIds);
        Task<List<DTO.PurchaseDetailsDTO>> GetCartProducts(int purchaseId);
        Task RemoveProduct(int customerId, int productId);
        Task<DTO.PurchaseDTO?> GetOpenPurchase(int customerId);
        Task<List<DTO.PurchaseDetailsDTO>> GetProductsByPurchase(int purchaseId);

    }
}
