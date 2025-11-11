using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TokenManagementAPI.Dtos.TokenListing;
using TokenManagementAPI.Helpers;
using TokenManagementShared.Models.ListingRequest;
using TokenManagementShared.Repositories.PricingPlan;
using TokenManagementShared.Repositories.TokenListingRequest;
using TokenManagementShared.Services.FileStorage;

namespace TokenManagementAPI.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    [Authorize]
    public class TokenListingController : BaseController
    {
        private readonly ITokenListingRequestRepository _repository;
        private readonly ILogger<TokenListingController> _logger;
        private readonly IFileStorage _fileStorage;
        private readonly IPricingPlanRepository _pricingPlanRepository;

        public TokenListingController(
            ITokenListingRequestRepository repository,
            ILogger<TokenListingController> logger,
            IFileStorage fileStorage,
            IPricingPlanRepository pricingPlanRepository)
        {
            _repository = repository;
            _logger = logger;
            _fileStorage = fileStorage;
            _pricingPlanRepository = pricingPlanRepository;
        }

        /// <summary>
        /// Upload a file to AWS S3
        /// </summary>
        /// <param name="file">The file to upload</param>
        /// <param name="folderPath">Optional folder path in S3 bucket</param>
        /// <returns>Upload file response with unique filename</returns>
        [HttpPost, ActionName("upload-file")]
        public async Task<ActionResult<TokenListingRequestRepository.UploadFileResponse>> UploadFile(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest(new { message = "No file provided or file is empty" });
            }

            // Validate file size (e.g., max 10MB)
            const long maxFileSize = 10 * 1024 * 1024; // 10MB
            if (file.Length > maxFileSize)
            {
                return BadRequest(new { message = "File size exceeds 10MB limit" });
            }
            return await _repository.UploadFile(file);
        }

        /// <summary>
        /// Get a pre-signed URL for accessing a file
        /// </summary>
        [HttpGet, ActionName("get-file-url")]
        public async Task<ActionResult<TokenListingRequestRepository.FileAccessResponse>> GetFileUrl([FromQuery] int ListingId)
        {
            return await _repository.GetFileAccessUrl(ListingId, GetUserId());
        }

        /// <summary>
        /// Add a new token listing request
        /// </summary>
        /// <param name="request">Token listing request data</param>
        /// <returns>Created token listing request</returns>
        [HttpPost, ActionName("add-new-request")]
        public async Task<ActionResult<AddTokenListingRequestResponse>> AddNewRequest([FromBody] CreateTokenListingRequestDto request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            int userId = GetUserId();

            var tokenListingRequest = request.ToTokenListingRequest(userId);

            var createdRequest = await _repository.CreateAsync(tokenListingRequest);

            _logger.LogInformation("Token listing request created successfully for user {UserId} with ID {RequestId}",
                userId, createdRequest.Id);

            return Ok(new AddTokenListingRequestResponse()
            {
                RequestId = createdRequest.Id
            });
        }

        /// <summary>
        /// Get all token listing requests for the current user
        /// </summary>
        /// <returns>List of token listing requests</returns>
        [HttpGet, ActionName("list-requests")]
        public async Task<ActionResult<List<TokenListingRequest>>> ListRequests()
        {
            // Get current user ID from JWT token
            int userId = GetUserId();

            var requests = await _repository.GetByUserIdAsync(userId);

            _logger.LogInformation("Retrieved {Count} token listing requests for user {UserId}",
                requests.Count, userId);

            return Ok(requests);
        }

        /// <summary>
        /// Get a specific token listing request by ID
        /// </summary>
        /// <param name="id">Request ID</param>
        /// <returns>Token listing request</returns>
        [HttpGet, ActionName("request-by-id")]
        public async Task<ActionResult<TokenListingRequest>> GetRequestById(int id)
        {
            var request = await _repository.GetByIdAsync(id, GetUserId());
            if (request == null || request.UserId != GetUserId())
            {
                return NotFound(new { message = "Token listing request not found" });
            }
            return Ok(request);
        }

        /// <summary>
        /// Update an existing token listing request
        /// </summary>
        /// <param name="request">Updated token listing request data</param>
        /// <returns>Updated token listing request</returns>
        [HttpPost, ActionName("update-request")]
        public async Task<ActionResult<TokenListingRequest>> UpdateRequest([FromBody] UpdateTokenListingRequestDto request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            int userId = GetUserId();

            var tokenListingRequest = request.ToTokenListingRequest(userId);
            var updatedRequest = await _repository.UpdateAsync(tokenListingRequest, userId);
            _logger.LogInformation("Token listing request updated successfully for user {UserId} with ID {RequestId}",
                userId, updatedRequest.Id);
            return Ok(updatedRequest);
        }

        /// <summary>
        /// Get all active pricing plans
        /// </summary>
        /// <returns>List of active pricing plans with their prices</returns>
        [HttpGet, ActionName("pricing-plans")]
        [AllowAnonymous]
        public async Task<ActionResult<List<TokenManagementShared.Models.PricingPlan>>> GetPricingPlans()
        {
            var plans = await _pricingPlanRepository.GetAllActivePlansAsync();

            _logger.LogInformation("Retrieved {Count} active pricing plans", plans.Count);

            return Ok(plans);
        }

        /// <summary>
        /// Get approved tokens for the current user
        /// </summary>
        /// <returns>List of approved tokens with Id, TokenName, and TokenSymbol</returns>
        [HttpGet, ActionName("get-my-tokens")]
        public async Task<ActionResult<List<TokenListingRequestRepository.ApprovedTokenResponse>>> GetMyTokens()
        {
            int userId = GetUserId();

            var approvedTokens = await _repository.GetApprovedTokensByUserIdAsync(userId);

            _logger.LogInformation("Retrieved {Count} approved tokens for user {UserId}",
                approvedTokens.Count, userId);

            return Ok(approvedTokens);
        }

        /// <summary>
        /// Get approved tokens list with stats
        /// </summary>
        [HttpGet, ActionName("get-my-tokens-list")]
        public async Task<ActionResult<List<TokenListingRequestRepository.TokenListingResponse>>> GetMyTokensList()
        {
            int userId = GetUserId();

            var approvedTokens = await _repository.GetMyTokenListings(userId);

            _logger.LogInformation("Retrieved {Count} approved tokens for user {UserId}",
                approvedTokens.Count, userId);

            return Ok(approvedTokens);
        }
        [HttpPost, ActionName("pay-token-listing")]
        public async Task<ActionResult<DefaultResponse>> PayTokenListing([FromBody] PayTokenListingRequest req)
        {
            int userId = GetUserId();
            await _repository.PayTokenListing(userId, req.RequestId, req.PricingPlanId, IsAnnualSelected: req.IsAnnualSelected);

            _logger.LogInformation($"Paid for {req.RequestId} listing by {userId}");

            return Ok(new DefaultResponse()
            {
                Success = true
            });
        }
        public class PayTokenListingRequest
        {
            public int RequestId { get; set; }
            public int PricingPlanId { get; set; }
            public bool IsAnnualSelected { get; set; }
        }
        public class AddTokenListingRequestResponse
        {
            public int RequestId { get; set; }
        }
    }
}
