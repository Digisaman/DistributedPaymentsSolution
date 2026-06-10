using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Infrastructure.Persistence.Queries;

namespace WebApi.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/v1/[controller]")]
    public class PaymentsController : ControllerBase
    {
        private readonly GetHighThroughputPaymentHistoryQuery _query;

        public PaymentsController(GetHighThroughputPaymentHistoryQuery query)
        {
            _query = query;
        }

        [HttpGet("merchant/{merchantId:guid}")]
        public async Task<IActionResult> GetHistory(Guid merchantId, [FromQuery] int page = 1, [FromQuery] int pageSize = 50)
        {
            if (pageSize > 100) pageSize = 100;

            var results = await _query.ExecuteAsync(merchantId, page, pageSize);
            return Ok(results);
        }
    }
}