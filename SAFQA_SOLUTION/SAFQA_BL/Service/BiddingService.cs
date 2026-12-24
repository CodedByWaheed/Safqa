using SAFQA_BL.Interface;
using SAFQA_BL.Models.Bidding;
using SAFQA_DL.Interfaces;
using Microsoft.Extensions.Configuration;
namespace SAFQA_BL.Service;

public sealed class BiddingService : IBiddingService
{
    private readonly IBiddingRepository _repository;
    private readonly IConfiguration _configuration;

    public BiddingService(IBiddingRepository repository, IConfiguration configuration)
    {
        _repository = repository;
        _configuration = configuration;
    }

    public Task<BiddingRoundCreated> CreateRoundAsync(int orderId,int adminUserId)
    {
        if (orderId <= 0)
            throw new ArgumentException("Invalid order ID.");

        return _repository.CreateRoundAsync(orderId,adminUserId);
    }

    public Task ActivateRoundAsync(
        int roundId,
        int adminUserId
    )
    {
        if (roundId <= 0)
            throw new ArgumentException("Invalid round ID.");

        return _repository.ActivateRoundAsync(
            roundId,
            adminUserId
        );
    }

    public async Task<List<TraderOpenRoundItem>>GetOpenRoundsForTraderAsync(int traderUserId)
    {
        Positive(traderUserId, nameof(traderUserId));

        var data = await _repository.GetOpenRoundsForTraderAsync(traderUserId);

        return data.Select(x => new TraderOpenRoundItem
        {
            RoundId = x.RoundId,

            OrderId = x.OrderId,

            RoundNumber = x.RoundNumber,

            ActivatedAt = x.ActivatedAt,

            ExpiresAt = x.ExpiresAt,

            RoundItemId = x.RoundItemId,

            OrderItemId = x.OrderItemId,

            ProductName = x.ProductName,

            UnitName = x.UnitName,

            RequestedQuantity = x.RequestedQuantity,

            LowestCompetitorPrice = x.LowestCompetitorPrice,

            MyCurrentPrice = x.MyCurrentPrice

        }).ToList();
    }
    public Task<long> SaveBidItemAsync(
        int traderUserId,
        SaveBidItemRequest request
    )
    {
        if (request.RoundId <= 0)
            throw new ArgumentException("Invalid round ID.");

        if (request.OrderItemId <= 0)
            throw new ArgumentException("Invalid order item ID.");

        if (request.OfferedUnitPrice < 0)
            throw new ArgumentException("Price cannot be negative.");

        return _repository.SaveBidItemAsync(
            traderUserId,
            request
        );
    }

    public Task WithdrawBidItemAsync(
        int traderUserId,
        WithdrawBidItemRequest request
    )
    {
        if (request.RoundId <= 0 || request.OrderItemId <= 0)
            throw new ArgumentException("Invalid identifiers.");

        return _repository.WithdrawBidItemAsync(
            traderUserId,
            request
        );
    }

    public Task<List<MyBidItemView>> GetMyBidsAsync(
        int roundId,
        int traderUserId
    )
    {
        return _repository.GetMyBidsAsync(
            roundId,
            traderUserId
        );
    }

    public Task<List<BiddingRoundItemView>> GetAdminResultsAsync(
        int roundId
    )
    {
        return _repository.GetAdminResultsAsync(roundId);
    }

    public Task<BiddingRoundResult> CloseRoundAsync(
        int roundId,
        int adminUserId,
        bool closeEarly
    )
    {
        if (roundId <= 0)
            throw new ArgumentException("Invalid round ID.");

        return _repository.CloseRoundAsync(
            roundId,
            adminUserId,
            closeEarly
        );
    }

    public Task ExcludeBidItemAsync(
        int roundId,
        long bidItemId,
        int adminUserId,
        string reason
    )
    {
        if (string.IsNullOrWhiteSpace(reason))
            throw new ArgumentException("Reason is required.");

        return _repository.ExcludeBidItemAsync(
            roundId,
            bidItemId,
            adminUserId,
            reason
        );
    }

    public Task CancelRoundAsync(
        int roundId,
        int adminUserId,
        string reason
    )
    {
        if (string.IsNullOrWhiteSpace(reason))
            throw new ArgumentException("Reason is required.");

        return _repository.CancelRoundAsync(
            roundId,
            adminUserId,
            reason
        );
    }

    public Task<BiddingQuoteResult> CreateQuoteAsync(
        int roundId,
        int adminUserId,
        CreateCustomerQuoteRequest request
    )
    {
        if (request.PlatformPercentage < 0 ||
            request.PlatformPercentage > 100)
        {
            throw new ArgumentException(
                "Platform percentage must be between 0 and 100."
            );
        }

        if (request.DeliveryFee < 0)
            throw new ArgumentException("Delivery fee cannot be negative.");

        return _repository.CreateQuoteAsync(
            roundId,
            adminUserId,
            request
        );
    }

    public Task SendQuoteAsync(
        long quoteId,
        int adminUserId
    )
    {
        if (quoteId <= 0)
            throw new ArgumentException("Invalid quote ID.");

        return _repository.SendQuoteAsync(
            quoteId,
            adminUserId
        );
    }

    public Task RecordQuoteDecisionAsync(long quoteId,int adminUserId,RecordQuoteDecisionRequest request)
    {
        if (quoteId <= 0) throw new ArgumentException("Invalid quote ID.");

        if (!request.Approved && string.IsNullOrWhiteSpace(request.Reason))
        {
            throw new ArgumentException(
                "Rejection reason is required."
            );
        }
        string sellerName = _configuration["Orders:SellerName"]?? throw new InvalidOperationException("Orders:SellerName is missing from configuration.");

        return _repository.RecordQuoteDecisionAsync(quoteId,adminUserId,request, sellerName);
    }

    public Task<CustomerQuoteView?> GetCustomerQuoteAsync(long quoteId,int customerUserId)
    {
        return _repository.GetCustomerQuoteAsync(quoteId,customerUserId);
    }

    private static void Positive(int value, string name)
    {
        if (value <= 0)
            throw new ArgumentException($"{name} must be greater than zero.");
    }
}