using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CodeShopApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PurchaseDetailsController : ControllerBase
    {
        private readonly IBll.IPurchaseDetailsBll pd;

        public PurchaseDetailsController(IBll.IPurchaseDetailsBll pd)
        {
            this.pd = pd;
        }
        [HttpPost("customer/{customerId}/product/{productId}")]
        public async Task<IActionResult> AddProductToPurchase(int customerId, int productId)
        {
            try
            {
                var purchase = await pd.AddProduct(customerId, productId);
                return Ok(purchase);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"שגיאה: {ex.Message}");
            }
        }

        [HttpPost("add-list/{customerId}")]
        public async Task<IActionResult> AddProductsList(int customerId, [FromBody] List<int> productIds)
        {
            if (productIds == null || productIds.Count == 0)
                return BadRequest("לא נשלחו מוצרים");

            try
            {
                await pd.AddProductList(customerId, productIds);
                return Ok(new { message = "המוצרים נוספו בהצלחה" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet("GetCartProducts")]
        public async Task<IActionResult> GetCartProducts(int customerId)
        {
            try
            {
                var result = await pd.GetCartProducts(customerId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpDelete("remove/customer/{customerId}/product/{productId}")]
        public async Task<IActionResult> DeleteProduct(int customerId, int productId)
        {
            try
            {
                await pd.RemoveProduct(customerId, productId);
                return Ok(new { message = "המוצר הוסר מהעגלה בהצלחה" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("open/{customerId}")]
        public async Task<ActionResult<DTO.PurchaseDTO>> GetOpenPurchase(int customerId)
        {
            try
            {
                var purchase = await pd.GetOpenPurchase(customerId);

                if (purchase == null)
                {
                    return NotFound("לא נמצאה קניה פתוחה");
                }

                return Ok(purchase);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"שגיאה בשרת: {ex.Message}");
            }
        }
        [HttpGet("purchase/{purchaseId}")]
        public async Task<IActionResult> GetPurchaseDetails(int purchaseId)
        {
            try
            {
                var result = await pd.GetProductsByPurchase(purchaseId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
