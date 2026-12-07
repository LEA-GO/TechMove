using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TechMove.GLMS.Api.Services.Currency;
using TechMove.GLMS.Shared.DTOs;

namespace TechMove.GLMS.Api.Controllers
{
    [ApiController]
    [Route("api/currency")]
    [Produces("application/json")]
    [Authorize]
    public class CurrencyController : ControllerBase
    {
        private readonly CurrencyConversionService _currencyConversionService;

        public CurrencyController(CurrencyConversionService currencyConversionService)
        {
            _currencyConversionService = currencyConversionService;
        }

        [HttpGet("convert")]
        [ProducesResponseType(typeof(CurrencyConversionResultDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status502BadGateway)]
        public async Task<IActionResult> Convert([FromQuery] decimal usd, CancellationToken cancellationToken)
        {
            if (usd <= 0)
                return BadRequest(new { message = "USD amount must be greater than zero." });

            try
            {
                var (zar, rate) = await _currencyConversionService.ConvertWithRateAsync(usd, cancellationToken);
                return Ok(new CurrencyConversionResultDto { UsdAmount = usd, ZarAmount = zar, Rate = rate });
            }
            catch (HttpRequestException)
            {
                return StatusCode(StatusCodes.Status502BadGateway, new { message = "Currency provider is unreachable." });
            }
        }
    }
}
