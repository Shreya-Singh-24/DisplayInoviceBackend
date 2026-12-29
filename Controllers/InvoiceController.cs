using System.Data;
using Dapper;
using Microsoft.AspNetCore.Mvc;

namespace Invoice_backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InvoiceController : ControllerBase
    {
        private readonly IDbConnection _connection;

        public InvoiceController(IDbConnection connection)
        {
            _connection = connection;
        }

        [HttpGet]
        public async Task<IActionResult> GetInvoice()
        {
            var items = (await _connection.QueryAsync<Item>(
                "GetInvoiceItems",commandType: CommandType.StoredProcedure)).ToList();

            if (items.Count == 0)
                return NotFound("No invoice found");

            return Ok(new { items });
        }

        public class Item
        {
            public string Name { get; set; } = "";
            public decimal Price { get; set; }
        }
    }
}