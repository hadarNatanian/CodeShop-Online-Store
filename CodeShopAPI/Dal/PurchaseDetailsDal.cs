using Dal.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dal
{
    public class PurchaseDetailsDal : IDal.IPurchaseDetailsDal
    {
        CodeShopDbContext db;

        public PurchaseDetailsDal(CodeShopDbContext db)
        {
            this.db = db;
        }

        public async Task<DTO.PurchaseDTO?> GetOpenPurchase(int customerId)
        {
            var v = await db.Purchases
                .FirstOrDefaultAsync(p => p.CustomerId == customerId && p.IsOpen);
            if (v != null)
            {
                return Converts.PurchaseConverts.ToDto(v);
            }
            else return null;
        }

        public async Task CreatePurchase(DTO.PurchaseDTO purchase)
        {
            var p = Converts.PurchaseConverts.ToDal(purchase);
            db.Purchases.Add(p);
            await db.SaveChangesAsync();
            purchase.PurchaseId = p.PurchaseId;
        }

        public async Task<DTO.PurchaseDetailsDTO?> GetPurchaseDetail(int purchaseId, int productId)
        {
            var v = await db.PurchaseDetails
                .FirstOrDefaultAsync(p => p.PurchaseId == purchaseId && p.ProductId == productId);
            return Converts.PurchaseDetailsConverts.ToDto(v);
        }

        public async Task AddPurchaseDetail(DTO.PurchaseDetailsDTO detail)
        {
            var d = Converts.PurchaseDetailsConverts.ToDal(detail);
            await db.PurchaseDetails.AddAsync(d);
        }

        public async Task<DTO.ProductDTO?> GetProduct(int productId)
        {
            var p = await db.Products.FindAsync(productId);
            return Converts.ProductConverts.ToDto(p);
        }

        public async Task UpdatePurchase(DTO.PurchaseDTO purchase)
        {
            var existing = await db.Purchases.FindAsync(purchase.PurchaseId);
            if (existing != null)
            {
                existing.TotalAmount = purchase.TotalAmount;
                existing.IsOpen = purchase.IsOpen;
                existing.PurchaseDate = purchase.PurchaseDate;
            }
        }

        public async Task SaveChanges()
        {
            await db.SaveChangesAsync();
        }

        public async Task<List<DTO.PurchaseDetailsDTO>> GetProductsInCart(int purchaseId)
        {
            var list = await db.PurchaseDetails
                .Include(d => d.Product) 
                    .ThenInclude(p => p.Category) 
                .Include(d => d.Product)
                    .ThenInclude(p => p.Company)  
                .Where(d => d.PurchaseId == purchaseId)
                .ToListAsync();

            return list.Select(d => Converts.PurchaseDetailsConverts.ToDto(d)).ToList();
        }

        public async Task RemoveProduct(int purchaseId,int productId )
        {
            var item = await db.PurchaseDetails
           .FirstOrDefaultAsync(p => p.PurchaseId == purchaseId && p.ProductId == productId);
            db.PurchaseDetails.Remove(item);  
            await db.SaveChangesAsync();

        }
    }
}