using Dal.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CodeShopApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IBll.IProductBll p;

        public ProductController(IBll.IProductBll p)
        {
           this. p = p;
        }

        [HttpGet]
        public async Task<ActionResult<List<DTO.ProductDTO>>> GetProduct()
        {
            var products = await Task.Run(() => p.SelectAll());
            return Ok(products);
        }

        [HttpGet("by-category")]
        public async Task<ActionResult<List<DTO.ProductDTO>>> SelectByCategory(string category)
        {
            var products = await Task.Run(() => p.SelectByCategory(category));
            return Ok(products);
        }

        [HttpGet("by-company")]
        public async Task<ActionResult<List<DTO.ProductDTO>>> SelectByCompany(string company)
        {
            var products = await Task.Run(() => p.SelectByCompany(company));
            return Ok(products);
        }

        [HttpGet("filter")]
        public async Task<ActionResult<List<DTO.ProductDTO>>> SelectByCompanyAndCategory(string company, string category)
        {
            var products = await Task.Run(() => p.SelectByCompanyAndCategory(company, category));
            return Ok(products);
        }

    }
}