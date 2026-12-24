using SAFQA_BL.Models.Bidding;
using SAFQA_DL.Models.Bidding;

namespace SAFQA_DL.Interfaces;

public interface IBiddingRepository
{
    Task<BiddingRoundCreated> CreateRoundAsync(
        int orderId,
        int adminUserId
    );

    Task ActivateRoundAsync(
        int roundId,
        int adminUserId
    );

    Task<List<TraderOpenRoundItemData>> GetOpenRoundsForTraderAsync(
        int traderUserId
    );

    Task<long> SaveBidItemAsync(
        int traderUserId,
        SaveBidItemRequest request
    );

    Task WithdrawBidItemAsync(
        int traderUserId,
        WithdrawBidItemRequest request
    );

    Task<List<MyBidItemView>> GetMyBidsAsync(
        int roundId,
        int traderUserId
    );

    Task<List<BiddingRoundItemView>> GetAdminResultsAsync(
        int roundId
    );

    Task<BiddingRoundResult> CloseRoundAsync(
        int roundId,
        int adminUserId,
        bool closeEarly
    );

    Task ExcludeBidItemAsync(
        int roundId,
        long bidItemId,
        int adminUserId,
        string reason
    );

    Task CancelRoundAsync(
        int roundId,
        int adminUserId,
        string reason
    );

    Task<BiddingQuoteResult> CreateQuoteAsync(
        int roundId,
        int adminUserId,
        CreateCustomerQuoteRequest request
    );

    Task SendQuoteAsync(
        long quoteId,
        int adminUserId
    );

    Task RecordQuoteDecisionAsync(
        long quoteId,
        int adminUserId,
        RecordQuoteDecisionRequest request,
        string sellerName
    );

    Task<CustomerQuoteView?> GetCustomerQuoteAsync(
        long quoteId,
        int customerUserId
    );
}