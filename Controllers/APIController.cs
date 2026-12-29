using Microsoft.AspNetCore.Mvc;

namespace Invoice_backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DataController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetData()
        {
            string? result = null;
            if(!string.IsNullOrEmpty(result)) // will throw NullReferenceException //sorted
            {
                return Ok(new { message = "Data fetched" });
            }
            return BadRequest("No data");
        }
    }
}
