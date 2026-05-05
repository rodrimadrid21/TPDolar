using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace toDollar.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DolarController : ControllerBase
    {
        [HttpPost]
        public IActionResult ConvertToDollar([FromBody] string CurrencyOrigin, string CurrencyDentinity, double Amount)
        {
            
            return Ok(new { OriginalAmount = amount, ConvertedAmount = convertedAmount });
        }
    }
}
