using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bll
{
    public class PurchaseDetailsBll : IBll.IPurchaseDetailsBll
    {
        public readonly IDal.IPurchaseDetailsDal p;

        public PurchaseDetailsBll(IDal.IPurchaseDetailsDal p)
        {
            this.p = p;
        }

        public async Task<PurchaseDTO> AddProduct(int customerId, int productId)
        {
            // 1. קבלת עגלה פתוחה
            var purchase = await p.GetOpenPurchase(customerId);

            // 2. אם אין — יצירת עגלה חדשה
            if (purchase == null)
            {
                purchase = new PurchaseDTO
                {
                    CustomerId = customerId,
                    IsOpen = true,
                    PurchaseDate = DateOnly.FromDateTime(DateTime.Now),
                    TotalAmount = 0
                };
                await p.CreatePurchase(purchase);
            }

            // 3. בדיקה אם המוצר כבר קיים בעגלה
            var existing = await p.GetPurchaseDetail(purchase.PurchaseId, productId);
            if (existing != null)
                throw new Exception("המוצר כבר קיים בעגלה");

            // 4. קבלת פרטי המוצר
            var product = await p.GetProduct(productId);
            if (product == null)
                throw new Exception("המוצר לא קיים");

            // 5. הוספת פריט לעגלה
            var detail = new PurchaseDetailsDTO
            {
                PurchaseId = purchase.PurchaseId,
                ProductId = productId
            };
            await p.AddPurchaseDetail(detail);

            // 6. עדכון סכום כולל
            purchase.TotalAmount += product.Price;
            await p.UpdatePurchase(purchase);

            // 7. שמירה במסד
            await p.SaveChanges();

            return purchase;
        }

        public async Task AddProductList(int customerId, List<int> productIds)
        {
            foreach (var productId in productIds)
            {
                try
                {
                    await AddProduct(customerId, productId);
                }
                catch (Exception ex)
                {
                    if (ex.Message.Contains("המוצר כבר קיים בעגלה"))
                        continue;

                    throw; 
                }
            }
        }
        public async Task RemoveProduct(int customerId, int productId)
        {
            // 1. קבלת עגלה פתוחה
            var purchase = await p.GetOpenPurchase(customerId);
            // 2. קבלת פרטי המוצר

            var product = await p.GetProduct(productId);

            // 3. הסרת פריט מהעגלה

            await p.RemoveProduct(purchase.PurchaseId, productId);

            // 4. עדכון סכום כולל
            purchase.TotalAmount -= product.Price;
            await p.UpdatePurchase(purchase);

            // 5. שמירה במסד
            await p.SaveChanges();

            
        }

        public async Task<List<DTO.PurchaseDetailsDTO>> GetCartProducts(int customerId)
        {
            var purchase = await p.GetOpenPurchase(customerId);
            if (purchase == null)
                throw new Exception("אין עגלה פתוחה");

            return await p.GetProductsInCart(purchase.PurchaseId);
        }

        public async Task<DTO.PurchaseDTO?> GetOpenPurchase(int customerId)
        {
            return await p.GetOpenPurchase(customerId);
        }
        public async Task<List<PurchaseDetailsDTO>> GetProductsByPurchase(int purchaseId)
        {
            return await p.GetProductsInCart(purchaseId);
        }
    }
}