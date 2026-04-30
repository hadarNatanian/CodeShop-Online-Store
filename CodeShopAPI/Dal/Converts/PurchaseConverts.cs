using Dal.Models;
using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dal.Converts
{
    public class PurchaseConverts
    {
        public static DTO.PurchaseDTO? ToDto(Models.Purchase? p)
        {
            return new DTO.PurchaseDTO()
            {
                PurchaseId = p.PurchaseId,
                CustomerId = p.CustomerId,
                PurchaseDate = p.PurchaseDate,
                TotalAmount = p.TotalAmount,
                Note = p.Note,
                IsOpen = p.IsOpen
            };

        }

        public static List<DTO.PurchaseDTO?> ToDto(List<Models.Purchase?> lp)
        {
            var dtoList = new List<DTO.PurchaseDTO>();
            foreach (var p in lp)
            {
                dtoList.Add(ToDto(p));
            }
            return dtoList;
        }

        public static Models.Purchase ToDal(DTO.PurchaseDTO p)
        {
            return new Models.Purchase
            {
                PurchaseId = p.PurchaseId,
                CustomerId = p.CustomerId,
                PurchaseDate = p.PurchaseDate,
                TotalAmount = p.TotalAmount,
                Note = p.Note,
                IsOpen = p.IsOpen
            };
        }

        public static List<Models.Purchase> ToDal(List<DTO.PurchaseDTO> lp)
        {
            var list = new List<Models.Purchase>();
            foreach (var p in lp)
            {
                list.Add(ToDal(p));
            }
            return list;
        }

    }
}
