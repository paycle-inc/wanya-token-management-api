using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TokenManagementAPI.Helpers;
using TokenManagementShared.Dtos.Misc;
using TokenManagementShared.Models.Liquidity;
using TokenManagementShared.Repositories.Liquidity;
using Trading.Models.Trade;

namespace TokenManagementAPI.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    [Authorize]
    public class LiquidityController : BaseController
    {
        private readonly ILogger<LiquidityController> _logger;
        private readonly ILiquidityRepository _repository;
        public LiquidityController(
            ILiquidityRepository repository,
            ILogger<LiquidityController> logger)
        {
            _repository = repository;
            _logger = logger;
        }
        [HttpGet, ActionName("liquidity-configuration")]
        public async Task<ActionResult<IList<LiquidityConfigurationDTO>>> LiquidityConfigurations([FromQuery] int listingId)
        {
            var result = await _repository.GetLiquidityConfigurations(GetUserId(), listingId);
            return Ok(result);
        }
        [HttpGet, ActionName("liquidity-stats")]
        public async Task<ActionResult<LiquidityStatsResponse.Root>> LiquidityStats([FromQuery] int listingId)
        {
            var result = await _repository.GetTokenLiquidityStatsAsync(GetUserId(), listingId);
            return Ok(result);
        }
        [HttpPost, ActionName("add-liquidity")]
        public async Task<ActionResult<DefaultResponse>> AddLiquidity([FromForm] LiquidityOperationRequest request)
        {
            try
            {
                await _repository.AddLiquidityAsync(GetUserId(), request);
                return Ok(new DefaultResponse { Success = true, Message = "Liquidity addition request submitted successfully." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding liquidity for user {UserId}", GetUserId());
                return BadRequest(new DefaultResponse { Success = false, Message = ex.Message });
            }
        }

        [HttpPost, ActionName("remove-liquidity")]
        public async Task<ActionResult<DefaultResponse>> RemoveLiquidity([FromForm] LiquidityOperationRequest request)
        {
            try
            {
                await _repository.RemoveLiquidityAsync(GetUserId(), request);
                return Ok(new DefaultResponse { Success = true, Message = "Liquidity removal request submitted successfully." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error removing liquidity for user {UserId}", GetUserId());
                return BadRequest(new DefaultResponse { Success = false, Message = ex.Message });
            }
        }

        [HttpGet, ActionName("open-orders")]
        public async Task<ActionResult<List<OrderDto>>> GetOpenOrders(
            [FromQuery] TradeOrderStatus? status,
            [FromQuery] DateTime? startDate,
            [FromQuery] DateTime? endDate,
            [FromQuery] Trading.Models.Trade.Side? side,
            [FromQuery] int listingId,
            [FromQuery] int pairId)
        {
            var filter = new OrderFilterDto
            {
                Status = status,
                StartDate = startDate,
                EndDate = endDate,
                Side = side,
                ListingId = listingId,
                PairId = pairId
            };

            var result = await _repository.GetOpenOrdersAsync(GetUserId(), filter);
            return Ok(result);
        }

        [HttpGet, ActionName("open-orders-export")]
        public async Task<IActionResult> ExportOpenOrders(
            [FromQuery] TradeOrderStatus? status,
            [FromQuery] DateTime? startDate,
            [FromQuery] DateTime? endDate,
            [FromQuery] Trading.Models.Trade.Side? side,
            [FromQuery] int listingId,
            [FromQuery] int pairId)
        {
            var filter = new OrderFilterDto
            {
                Status = status,
                StartDate = startDate,
                EndDate = endDate,
                Side = side,
                ListingId = listingId,
                PairId = pairId
            };

            var csvBytes = await _repository.ExportOpenOrdersAsync(GetUserId(), filter);
            return File(csvBytes, "text/csv", $"open_orders_{DateTime.Now:yyyyMMddHHmmss}.csv");
        }

        [HttpGet, ActionName("orders-history")]
        public async Task<ActionResult<List<OrderDto>>> GetOrdersHistory(
            [FromQuery] TradeOrderStatus? status,
            [FromQuery] DateTime? startDate,
            [FromQuery] DateTime? endDate,
            [FromQuery] Trading.Models.Trade.Side? side,
            [FromQuery] int listingId,
            [FromQuery] int pairId,
            [FromQuery] int limit,
            [FromQuery] int skip)
        {
            if (limit > 1000)
                return BadRequest("Limit cannot exceed 1000.");
            var filter = new OrderFilterDto
            {
                Status = status,
                StartDate = startDate,
                EndDate = endDate,
                Side = side,
                ListingId = listingId,
                PairId = pairId
            };

            var result = await _repository.GetOrdersHistoryAsync(GetUserId(), filter, Limit: limit, Skip: skip);
            return Ok(result);
        }

        [HttpGet, ActionName("orders-history-export")]
        public async Task<IActionResult> ExportOrdersHistory(
            [FromQuery] TradeOrderStatus? status,
            [FromQuery] DateTime? startDate,
            [FromQuery] DateTime? endDate,
            [FromQuery] Trading.Models.Trade.Side? side,
            [FromQuery] int listingId,
            [FromQuery] int pairId,
            [FromQuery] int limit,
            [FromQuery] int skip)
        {
            if (limit > 1000)
                return BadRequest("Limit cannot exceed 1000.");
            var filter = new OrderFilterDto
            {
                Status = status,
                StartDate = startDate,
                EndDate = endDate,
                Side = side,
                ListingId = listingId,
                PairId = pairId
            };

            var csvBytes = await _repository.ExportOrdersHistoryAsync(GetUserId(), filter, Limit: limit, Skip: skip);
            return File(csvBytes, "text/csv", $"orders_history_{DateTime.Now:yyyyMMddHHmmss}.csv");
        }

        [HttpGet, ActionName("trade-history")]
        public async Task<ActionResult<List<TradeHistoryDto>>> GetTradeHistory(
            [FromQuery] string status,
            [FromQuery] DateTime? startDate,
            [FromQuery] DateTime? endDate,
            [FromQuery] Trading.Models.Trade.Side? side,
            [FromQuery] int listingId,
            [FromQuery] int pairId,
            [FromQuery] int limit,
            [FromQuery] int skip)
        {
            if (limit > 1000)
                return BadRequest("Limit cannot exceed 1000.");
            var filter = new TradeHistoryFilterDto
            {
                StartDate = startDate,
                EndDate = endDate,
                Side = side,
                ListingId = listingId,
                PairId = pairId
            };

            var result = await _repository.GetTradeHistoryAsync(GetUserId(), filter, Limit: limit, Skip: skip);
            return Ok(result);
        }

        [HttpGet, ActionName("trade-history-export")]
        public async Task<IActionResult> ExportTradeHistory(
            [FromQuery] DateTime? startDate,
            [FromQuery] DateTime? endDate,
            [FromQuery] Trading.Models.Trade.Side? side,
            [FromQuery] int listingId,
            [FromQuery] int pairId,
            [FromQuery] int limit,
            [FromQuery] int skip)
        {
            if (limit > 1000)
                return BadRequest("Limit cannot exceed 1000.");
            var filter = new TradeHistoryFilterDto
            {
                StartDate = startDate,
                EndDate = endDate,
                Side = side,
                ListingId = listingId,
                PairId = pairId
            };

            var csvBytes = await _repository.ExportTradeHistoryAsync(GetUserId(), filter, Limit: limit, Skip: skip);
            return File(csvBytes, "text/csv", $"trade_history_{DateTime.Now:yyyyMMddHHmmss}.csv");
        }

        [HttpGet, ActionName("liquidity-actions")]
        public async Task<ActionResult<List<LiquidityActionDto>>> GetLiquidityActions(
            [FromQuery] LiquidityActionStatus? status,
            [FromQuery] DateTime? startDate,
            [FromQuery] DateTime? endDate,
            [FromQuery] int listingId,
            [FromQuery] int limit,
            [FromQuery] int skip)
        {
            if (limit > 1000)
                return BadRequest("Limit cannot exceed 1000.");
            var filter = new LiquidityActionFilterDto
            {
                Status = status,
                StartDate = startDate,
                EndDate = endDate
            };
            var UserId = GetUserId();
            var result = await _repository.GetLiquidityActionsAsync(UserId, listingId, filter, Limit: limit, Skip: skip);
            return Ok(result);
        }

        [HttpGet, ActionName("liquidity-action-export")]
        public async Task<IActionResult> ExportLiquidityActions(
            [FromQuery] LiquidityActionStatus? status,
            [FromQuery] DateTime? startDate,
            [FromQuery] DateTime? endDate,
            [FromQuery] int listingId,
            [FromQuery] int limit,
            [FromQuery] int skip)
        {
            if (limit > 1000)
                return BadRequest("Limit cannot exceed 1000.");
            var filter = new LiquidityActionFilterDto
            {
                Status = status,
                StartDate = startDate,
                EndDate = endDate
            };
            var UserId = GetUserId();
            var csvBytes = await _repository.ExportLiquidityActionsAsync(UserId, listingId, filter, Limit: limit, Skip: skip);
            return File(csvBytes, "text/csv", $"liquidity_actions_{DateTime.Now:yyyyMMddHHmmss}.csv");
        }
    }
}
