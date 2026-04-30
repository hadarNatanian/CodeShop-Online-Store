using DTO;

namespace IBll
{
    public interface IProductBll
    {
        Task<List<ProductDTO>> SelectAll();
        Task<List<DTO.ProductDTO>> SelectByCategory(string category);
        Task<List<DTO.ProductDTO>> SelectByCompany(string company);
        Task<List<DTO.ProductDTO>> SelectByCompanyAndCategory(string company, string category);
    }
}
