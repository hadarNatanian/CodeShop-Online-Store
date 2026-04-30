using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IDal
{
    public interface IPurchaseDetailsDal
    {
        
            Task<DTO.PurchaseDTO?> GetOpenPurchase(int customerId);
            Task CreatePurchase(DTO.PurchaseDTO purchase);
            Task<DTO.PurchaseDetailsDTO?> GetPurchaseDetail(int purchaseId, int productId);
            Task AddPurchaseDetail(DTO.PurchaseDetailsDTO detail);
            Task<DTO.ProductDTO?> GetProduct(int productId);
            Task UpdatePurchase(DTO.PurchaseDTO purchase); 
            Task SaveChanges();
            Task<List<DTO.PurchaseDetailsDTO>> GetProductsInCart(int purchaseId);
            Task RemoveProduct(int purchaseId, int productId);


    }
}
