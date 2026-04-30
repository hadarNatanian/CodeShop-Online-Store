using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dal.Converts
{
    public class ProductConverts
    {
        public static DTO.ProductDTO ToDto(Models.Product p)
        {
            return new DTO.ProductDTO()
            {
                ProductId = p.ProductId,
                ProductName = p.ProductName,
                CategoryName=p.Category != null ? p.Category.CategoryName : "",
                CompanyName = p.Company != null ? p.Company.CompanyName : "",
                Description=p.Description,
                Price=p.Price,
                Image=p.Image,
                LastUpdateDate=p.LastUpdateDate
            };
            
        }

        public static List<DTO.ProductDTO> ToDto(List<Models.Product> lp)
        {
            var dtoList = new List<DTO.ProductDTO>();
            foreach (var p in lp)
            {
                dtoList.Add(ToDto(p));
            }
            return dtoList;
        }
    }
}
