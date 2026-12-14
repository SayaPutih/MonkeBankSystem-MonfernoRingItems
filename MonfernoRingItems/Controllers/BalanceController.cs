using MediatR;
using Microsoft.AspNetCore.Mvc;
using MonfernoRingItems.Features.Balance.GetBalance;

namespace MonfernoRingItems.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class BalanceController : ControllerBase
    {
        private readonly ISender _sender;
        public BalanceController(ISender sender)
        {
            _sender = sender;
        }

        [HttpGet("get-by-id/{id:guid}")]
        public async Task<IActionResult> GetById(Guid id,
            CancellationToken ct)
        {
            var result = await _sender.Send(new GetBalanceQuery(id),ct);
            if(result == null) return NotFound();
            return Ok(result);
        }
    }
}
