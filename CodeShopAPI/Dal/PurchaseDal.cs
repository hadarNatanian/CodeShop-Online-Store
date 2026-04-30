using Dal.Models;
using DTO;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dal
{
    public class PurchaseDal:IDal.IPurchaseDal
    {
        CodeShopDbContext db;
        public PurchaseDal(CodeShopDbContext db)
        {
            this.db = db;
        }
        public async Task<List<DTO.PurchaseDTO>> GetClosedPurchases(int customerId)
        {
            var list = await db.Purchases
                .Where(p => p.CustomerId == customerId && !p.IsOpen)
                .ToListAsync();

            return list.Select(p => Converts.PurchaseConverts.ToDto(p)).ToList();
        }


        public async Task<DTO.PurchaseDTO> ClosePurchase(int customerId)
        {
            var purchase = await db.Purchases.FirstOrDefaultAsync(p => p.CustomerId == customerId && p.IsOpen);
            if (purchase == null) throw new Exception("אין עגלה פתוחה לסגירה");
            purchase.IsOpen = false;
            purchase.PurchaseDate = DateOnly.FromDateTime(DateTime.Now);
            await db.SaveChangesAsync();
            return Converts.PurchaseConverts.ToDto(purchase);
        }

    }
}
