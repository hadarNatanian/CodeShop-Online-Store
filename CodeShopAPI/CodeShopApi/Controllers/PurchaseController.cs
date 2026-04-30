using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CodeShopApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PurchaseController : ControllerBase
    {
        private readonly IBll.IPurchaseBll p;

        public PurchaseController(IBll.IPurchaseBll p)
        {
            this.p = p;
        }



        [HttpGet("GetClosedPurchases/{customerId}")]
        public async Task<IActionResult> GetClosedPurchases(int customerId)
        {
            try
            {
                var purchases = await p.GetPurchases(customerId);

                

                return Ok(purchases);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"שגיאה בשרת: {ex.Message}");
            }
        }

        [HttpPost("close/{customerId}")]
        public async Task<IActionResult> ClosePurchase(int customerId)
        {
            try
            {
                var closedPurchase = await p.ClosePurchase(customerId);
                return Ok(closedPurchase); 
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
