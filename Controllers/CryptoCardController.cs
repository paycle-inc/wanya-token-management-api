using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TokenManagementAPI.Dtos.Misc;
using TokenManagementShared.Dtos.Misc;
using TokenManagementShared.Repositories.CryptoCard;
using Trading.Models.NCryptoCard;
using static TokenManagementAPI.Dtos.Misc.CardHistoryResponse;
using static TokenManagementAPI.Dtos.Misc.CardHoldersResponse;

namespace TokenManagementAPI.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    [Authorize]
    public class CryptoCardController : BaseController
    {
        private readonly ICryptoCardRepository _repository;
        private readonly ILogger<CryptoCardController> _logger;

        public CryptoCardController(
            ICryptoCardRepository repository,
            ILogger<CryptoCardController> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        [HttpGet, ActionName("card-history")]
        public async Task<ActionResult<CardHistoryResponse.CardHistoryResponseRoot>> CardHistory(
            [FromQuery] string? tokenSymbol = null,
            [FromQuery] string? search = null,
            [FromQuery] CryptoCardTxType? type = null,
            [FromQuery] CryptoCardTxStatus? status = null,
            [FromQuery] string[]? tokens = null,
            [FromQuery] DateTime? dateFrom = null,
            [FromQuery] DateTime? dateTo = null,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10)
        {
            var filters = new CardHistoryFilters
            {
                Search = search,
                Type = type,
                Status = status,
                Tokens = tokens,
                DateFrom = dateFrom,
                DateTo = dateTo,
                TokenSymbol = string.IsNullOrEmpty(tokenSymbol) ? null : tokenSymbol.Split(',').Select(s => s.Trim()).ToList()
            };

            var result = await _repository.GetCardHistoryAsync(GetUserId(), filters, pageNumber, pageSize);

            _logger.LogInformation("Retrieved card history with {Count} transactions for page {PageNumber}",
                result.Transactions.Count, pageNumber);

            return Ok(result);
        }

        [HttpGet, ActionName("card-history-export")]
        public async Task<IActionResult> ExportCardHistory(
            [FromQuery] string? tokenSymbol = null,
            [FromQuery] string? search = null,
            [FromQuery] CryptoCardTxType? type = null,
            [FromQuery] CryptoCardTxStatus? status = null,
            [FromQuery] string[]? tokens = null,
            [FromQuery] DateTime? dateFrom = null,
            [FromQuery] DateTime? dateTo = null)
        {
            var filters = new CardHistoryFilters
            {
                Search = search,
                Type = type,
                Status = status,
                Tokens = tokens,
                DateFrom = dateFrom,
                DateTo = dateTo,
                TokenSymbol = string.IsNullOrEmpty(tokenSymbol) ? null : tokenSymbol.Split(',').Select(s => s.Trim()).ToList()
            };

            var csvBytes = await _repository.ExportCardHistoryAsync(GetUserId(), filters);
            return File(csvBytes, "text/csv", $"card_history_{DateTime.Now:yyyyMMddHHmmss}.csv");
        }

        [HttpGet, ActionName("card-holders")]
        public async Task<ActionResult<CardHoldersResponse.CardHoldersResponseRoot>> CardHolders(
            [FromQuery] string? search = null,
            [FromQuery] CryptoCardStatus? cardStatus = null,
            [FromQuery] DateTime? dateFrom = null,
            [FromQuery] DateTime? dateTo = null,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10)
        {
            var filters = new CardHoldersFilters
            {
                Search = search,
                CardStatus = cardStatus,
                DateFrom = dateFrom,
                DateTo = dateTo
            };

            var result = await _repository.GetCardHoldersAsync(GetUserId(), filters, pageNumber, pageSize);

            _logger.LogInformation("Retrieved {Count} card holders for page {PageNumber}",
                result.Users.Count, pageNumber);

            return Ok(result);
        }

        [HttpGet, ActionName("card-holders-export")]
        public async Task<IActionResult> ExportCardHolders(
            [FromQuery] string? search = null,
            [FromQuery] CryptoCardStatus? cardStatus = null,
            [FromQuery] DateTime? dateFrom = null,
            [FromQuery] DateTime? dateTo = null)
        {
            var filters = new CardHoldersFilters
            {
                Search = search,
                CardStatus = cardStatus,
                DateFrom = dateFrom,
                DateTo = dateTo
            };

            var csvBytes = await _repository.ExportCardHoldersAsync(GetUserId(), filters);
            return File(csvBytes, "text/csv", $"card_holders_{DateTime.Now:yyyyMMddHHmmss}.csv");
        }

        [HttpGet, ActionName("token-dashboard")]
        public async Task<ActionResult<TokenDashboardResponse.TokenDashboardResponseRoot>> TokenDashboard([FromQuery] string tokenSymbol)
        {
            if (string.IsNullOrEmpty(tokenSymbol))
            {
                return BadRequest("Token symbol is required");
            }

            var result = await _repository.GetTokenDashboardAsync(GetUserId(), tokenSymbol.ToUpper());

            _logger.LogInformation("Retrieved token dashboard for {TokenSymbol}", tokenSymbol);

            return Ok(result);
        }

        [HttpGet, ActionName("performance-overview")]
        public async Task<ActionResult<PerformanceOverviewResponse.PerformanceOverviewResponseRoot>> PerformanceOverview(
            [FromQuery] string tokenSymbol,
            [FromQuery] int rangeSeconds = 86400)
        {
            if (string.IsNullOrEmpty(tokenSymbol))
            {
                return BadRequest("Token symbol is required");
            }

            if (!_repository.IsValidRange(rangeSeconds))
            {
                return BadRequest("Invalid range. Valid values are: 3600 (1h), 86400 (24h), 604800 (7d), 2592000 (30d), 31536000 (1y)");
            }

            var result = await _repository.GetPerformanceOverviewAsync(GetUserId(), tokenSymbol.ToUpper(), rangeSeconds);

            _logger.LogInformation("Retrieved performance overview for {TokenSymbol} with range {RangeSeconds} seconds",
                tokenSymbol, rangeSeconds);

            return Ok(result);
        }
    }
}