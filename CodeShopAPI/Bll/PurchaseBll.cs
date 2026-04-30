using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bll
{
    public class PurchaseBll:IBll.IPurchaseBll
    {
        private readonly IDal.IPurchaseDal p;

        public  PurchaseBll(IDal.IPurchaseDal p)
        {
            this.p = p;
        }

        public async Task<List<DTO.PurchaseDTO>> GetPurchases(int customerId)
        {
           return  await p.GetClosedPurchases(customerId);
            
        }
        public async Task<DTO.PurchaseDTO> ClosePurchase(int customerId)
        {
           return await p.ClosePurchase(customerId);
        }


    }
}
