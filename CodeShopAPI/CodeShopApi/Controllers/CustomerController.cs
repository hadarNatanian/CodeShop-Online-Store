using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CodeShopApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        private readonly IBll.ICustomerBll c;

        public CustomerController(IBll.ICustomerBll c)
        {
            this.c = c;
        }

        // שינוי: קבלת email ו-phone בנפרד
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            try
            {
                // בדיקה אם המשתמש קיים
                var existingUser = await c.GetCustomerByEmail(request.Email);
                if (existingUser == null)
                {
                    return BadRequest(new { message = "משתמש לא קיים במערכת", code = "USER_NOT_FOUND" });
                }

                // בדיקת טלפון
                var user = await c.Login(request.Email, request.Phone);
                if (user == null)
                {
                    return BadRequest(new { message = "הטלפון שגוי", code = "WRONG_PHONE" });
                }

                return Ok(user);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"שגיאה: {ex.Message}" });
            }
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] DTO.CustomerDTO dto)
        {
            try
            {
                var user = await c.Register(dto.Email, dto.CustomerName, dto.Phone, dto.BirthDate);
                return Ok(user);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"שגיאה: {ex.Message}");
            }
        }
    }

    public class LoginRequest
    {
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
    }
}