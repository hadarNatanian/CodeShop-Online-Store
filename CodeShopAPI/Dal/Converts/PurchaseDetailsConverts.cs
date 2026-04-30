using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dal.Converts
{
    public class PurchaseDetailsConverts
    {
        public static DTO.PurchaseDetailsDTO? ToDto(Models.PurchaseDetail? p)
        {
            if (p == null)
                return null;
            return new DTO.PurchaseDetailsDTO()
            {
                
                PurchaseId = p.PurchaseId,
                ProductId = p.ProductId,
                Product = p.Product != null ? new DTO.ProductDTO
                {
                    ProductId = p.Product.ProductId,
                    ProductName = p.Product.ProductName,
                    CategoryName = p.Product.Category?.CategoryName,
                    CompanyName = p.Product.Company?.CompanyName,
                    Description = p.Product.Description,
                    Price = p.Product.Price,
                    Image = p.Product.Image,
                    LastUpdateDate = p.Product.LastUpdateDate
                } : null
            };

        }

        public static List<DTO.PurchaseDetailsDTO?> ToDto(List<Models.PurchaseDetail?> lp)
        {
           
            var dtoList = new List<DTO.PurchaseDetailsDTO>();
            foreach (var p in lp)
            {
                dtoList.Add(ToDto(p));
            }
            return dtoList;
        }

        public static Models.PurchaseDetail ToDal(DTO.PurchaseDetailsDTO dto)
        {
            if (dto == null)
                return null!;

            var pd = new Models.PurchaseDetail
            {
                PurchaseId = dto.PurchaseId,
                ProductId = dto.ProductId
            };

            // אם רוצים למפות גם את המוצר (רק אם Product לא null)
            if (dto.Product != null)
            {
                pd.Product = new Models.Product
                {
                    ProductId = dto.Product.ProductId,
                    ProductName = dto.Product.ProductName,
                    Description = dto.Product.Description,
                    Price = dto.Product.Price,
                    Image = dto.Product.Image,
                    LastUpdateDate = dto.Product.LastUpdateDate,
                    CategoryId = null, // או dto.Product.CategoryId אם יש
                    CompanyId = null   // או dto.Product.CompanyId אם יש
                };
            }

            return pd;
        }

        public static List<Models.PurchaseDetail> ToDal(List<DTO.PurchaseDetailsDTO> dtoList)
        {
            var list = new List<Models.PurchaseDetail>();
            foreach (var dto in dtoList)
            {
                list.Add(ToDal(dto));
            }
            return list;
        }
    }
}
