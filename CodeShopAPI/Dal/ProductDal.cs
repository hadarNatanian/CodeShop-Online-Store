using Dal.Models;
using Microsoft.EntityFrameworkCore;
using System;

namespace Dal
{
    public class ProductDal:IDal.IProductDal
    {
        CodeShopDbContext db;
        public ProductDal(CodeShopDbContext db)
        {
            this.db = db;
        }
        public async Task<List<DTO.ProductDTO>> SelectAll()
        {
            var tlist = await db.Products
                          .Include(p => p.Category)
                          .Include(p => p.Company)
                          .ToListAsync();

            return Converts.ProductConverts.ToDto(tlist);
        }

        public async Task<List<DTO.ProductDTO>> SelectByCategory(string category)
        {
            var list = await db.Products
                .Include(p => p.Category)
                .Where(p => p.Category.CategoryName == category)
                .ToListAsync();

            return Converts.ProductConverts.ToDto(list);
        }
        public async Task<List<DTO.ProductDTO>> SelectByCompany(string company)
        {
            var list = await db.Products
               .Include(p => p.Company)
               .Where(p => p.Company.CompanyName == company)
               .ToListAsync();

            return Converts.ProductConverts.ToDto(list);
        }
        public async Task<List<DTO.ProductDTO>> SelectByCompanyAndCategory(string company, string category)
        {
            var list = await db.Products
               .Include(p => p.Company)
               .Include(p => p.Category)
               .Where(p => p.Company.CompanyName == company&&p.Category.CategoryName==category)
               .ToListAsync();
            return Converts.ProductConverts.ToDto(list);
        }
    }
}
