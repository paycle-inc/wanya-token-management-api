using System.ComponentModel.DataAnnotations;
using TokenManagementShared.Models.ListingRequest;

namespace TokenManagementAPI.Dtos.TokenListing
{
    public class CreateTokenListingRequestDto
    {
        [Required, MaxLength(100)]
        public string TokenName { get; set; }

        [Required, MaxLength(20)]
        public string TokenSymbol { get; set; }

        [Required, Url, MaxLength(500)]
        public string WebsiteUrl { get; set; }

        [Url, MaxLength(500)]
        public string WhitepaperLink { get; set; }

        [MaxLength(50)]
        public string SubmitterRole { get; set; }

        [Required]
        public string ProjectDescription { get; set; }

        public string ProjectUniqueness { get; set; }

        public string ProjectRoadmap { get; set; }

        public string TokenUtility { get; set; }

        [Required, Url, MaxLength(500)]
        public string ExplorerLink { get; set; }

        [Required]
        public IList<BlockchainPlatformDto> Contracts { get; set; }

        public string DistributionSchedule { get; set; }

        [Required]
        public DateTime TokenGenerationDate { get; set; }

        public long? MaxSupplyAmount { get; set; }

        [Required]
        public long TotalSupplyAmount { get; set; }

        public List<WalletDto> BurnedWallets { get; set; }

        [Required]
        /// <summary>
        /// Send -1 if the circulating supply is not known
        /// </summary>
        public long CirculatingSupplyAmount { get; set; }

        public string AdditionalSupplyInfo { get; set; }

        [Url, MaxLength(300)]
        public string TwitterProfileLink { get; set; }

        [Url, MaxLength(300)]
        public string TelegramChannelLink { get; set; }

        [Url, MaxLength(300)]
        public string FacebookProfileLink { get; set; }

        [Url, MaxLength(300)]
        public string YoutubeChannelLink { get; set; }

        [Url, MaxLength(300)]
        public string SubredditProfileLink { get; set; }

        [Url, MaxLength(300)]
        public string TiktokProfileLink { get; set; }

        [Url, MaxLength(300)]
        public string InstagramProfileLink { get; set; }

        [Url, MaxLength(300)]
        public string LinkedinProfileLink { get; set; }

        [Url, MaxLength(200)]
        public string DiscordInvitationUrl { get; set; }

        [Url, MaxLength(300)]
        public string MediumUrl { get; set; }
        [Url, MaxLength(300)]
        public string CmcUrl { get; set; }
        [Url, MaxLength(300)]
        public string CoingeckoUrl { get; set; }
        [Url, MaxLength(300)]
        public string SourceUrl { get; set; }

        [MaxLength(500)]
        public string Logo { get; set; }

        public List<WalletDto> LockedWallets { get; set; }

        public List<CreateAllocationDto> Allocations { get; set; }
        public TokenListingRequest ToTokenListingRequest(int UserId)
        {
            return new TokenListingRequest
            {
                UserId = UserId,
                TokenName = TokenName,
                TokenSymbol = TokenSymbol,
                WebsiteUrl = WebsiteUrl,
                WhitepaperLink = WhitepaperLink,
                SubmitterRole = SubmitterRole,
                ProjectDescription = ProjectDescription,
                ProjectUniqueness = ProjectUniqueness,
                ProjectRoadmap = ProjectRoadmap,
                TokenUtility = TokenUtility,
                ExplorerLink = ExplorerLink,
                DistributionSchedule = DistributionSchedule,
                TokenGenerationDate = TokenGenerationDate,
                MaxSupplyAmount = MaxSupplyAmount,
                TotalSupplyAmount = TotalSupplyAmount,
                BurnedWallets = BurnedWallets?.Select(bw => new TokenListingBurnedWallet
                {
                    WalletDescription = bw.WalletDescription,
                    ChainId = bw.ChainId,
                    WalletAddress = bw.WalletAddress,
                    WalletBalance = bw.WalletBalance,
                    OwnedBy = bw.OwnedBy
                }).ToList() ?? new List<TokenListingBurnedWallet>(),
                CirculatingSupplyAmount = CirculatingSupplyAmount,
                AdditionalSupplyInfo = AdditionalSupplyInfo,
                TwitterProfileLink = TwitterProfileLink,
                TelegramChannelLink = TelegramChannelLink,
                FacebookProfileLink = FacebookProfileLink,
                YoutubeChannelLink = YoutubeChannelLink,
                SubredditProfileLink = SubredditProfileLink,
                TiktokProfileLink = TiktokProfileLink,
                InstagramProfileLink = InstagramProfileLink,
                LinkedinProfileLink = LinkedinProfileLink,
                DiscordInvitationUrl = DiscordInvitationUrl,
                MediumUrl = MediumUrl,
                Logo = Logo,
                SourceUrl = SourceUrl,
                CmcUrl = CmcUrl,
                CoingeckoUrl = CoingeckoUrl,
                LockedWallets = LockedWallets?.Select(lw => new TokenListingLockedWallet
                {
                    WalletDescription = lw.WalletDescription,
                    ChainId = lw.ChainId,
                    WalletAddress = lw.WalletAddress,
                    WalletBalance = lw.WalletBalance,
                    OwnedBy = lw.OwnedBy
                }).ToList() ?? new List<TokenListingLockedWallet>(),
                Allocations = Allocations?.Select(a => new TokenListingAllocation
                {
                    AllocationName = a.AllocationName,
                    PercentageOfAllocation = a.PercentageOfAllocation,
                    TgePercentage = a.TgePercentage,
                    CliffPeriod = a.CliffPeriod,
                    VestingPeriod = a.VestingPeriod,
                    FrequencyReleaseSchedule = a.FrequencyReleaseSchedule
                }).ToList() ?? new List<TokenListingAllocation>(),
                Contracts = Contracts?.Select(c => new TokenListingContract
                {
                    ChainId = c.ChainId,
                    ContractAddress = c.ContractAddress,
                    Decimals = c.Decimals
                }).ToList() ?? new List<TokenListingContract>()
            };
        }
    }

    public class BlockchainPlatformDto
    {
        public int ChainId { get; set; }

        [MaxLength(120)]
        public string ContractAddress { get; set; }

        public int? Decimals { get; set; }
    }

    public class WalletDto
    {
        [Required]
        public string WalletDescription { get; set; }

        [Required]
        public int ChainId { get; set; }

        [Required]
        public string WalletAddress { get; set; }

        [Required]
        public long WalletBalance { get; set; }

        [Required]
        public string OwnedBy { get; set; }
    }

    public class CreateAllocationDto
    {
        [Required]
        public string AllocationName { get; set; }

        [Required]
        public decimal PercentageOfAllocation { get; set; }

        [Required]
        public decimal TgePercentage { get; set; }

        [Required]
        public int CliffPeriod { get; set; }

        [Required]
        public int VestingPeriod { get; set; }

        [Required]
        public string FrequencyReleaseSchedule { get; set; }
    }
}
