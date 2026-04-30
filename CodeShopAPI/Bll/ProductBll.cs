using DTO;

namespace Bll
{
    public class ProductBll:IBll.IProductBll
    {
        private readonly IDal.IProductDal p;
        public ProductBll(IDal.IProductDal p)
        {
            this.p = p;
        }
        public async Task<List<ProductDTO>> SelectAll()
        {
            return await Task.Run(() => p.SelectAll());
        }

        public async Task<List<DTO.ProductDTO>> SelectByCategory(string category)
        {
            return await Task.Run(() => p.SelectByCategory(category));
        }
        public async Task<List<DTO.ProductDTO>> SelectByCompany(string company)
        {
            return await Task.Run(() => p.SelectByCompany(company));
        }
        public async Task<List<DTO.ProductDTO>> SelectByCompanyAndCategory(string company ,string category)
        {
            return await Task.Run(() => p.SelectByCompanyAndCategory(company,category));
        }

    }
}
