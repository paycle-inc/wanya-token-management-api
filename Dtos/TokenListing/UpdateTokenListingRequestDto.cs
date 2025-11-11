using System.ComponentModel.DataAnnotations;
using TokenManagementShared.Models.ListingRequest;

namespace TokenManagementAPI.Dtos.TokenListing
{
    public class UpdateTokenListingRequestDto : CreateTokenListingRequestDto
    {
        [Required]
        public int RequestId { get; set; }
        public new TokenListingRequest ToTokenListingRequest(int UserId)
        {
            var req = base.ToTokenListingRequest(UserId);
            req.Id = RequestId;
            return req;
        }
    }
}