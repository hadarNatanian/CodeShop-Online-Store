namespace IDal
{
    public interface IProductDal
    {
        Task<List<DTO.ProductDTO>> SelectAll();
        Task<List<DTO.ProductDTO>> SelectByCategory(string category);
        Task<List<DTO.ProductDTO>> SelectByCompany(string company);
        Task<List<DTO.ProductDTO>> SelectByCompanyAndCategory(string company, string category);


    }
}
