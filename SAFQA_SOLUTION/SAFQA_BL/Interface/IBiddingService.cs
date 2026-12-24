using SAFQA_BL.Models.Bidding;

namespace SAFQA_BL.Interface;

public interface IBiddingService
{
    Task<BiddingRoundCreated> CreateRoundAsync(
        int orderId,
        int adminUserId
    );

    Task ActivateRoundAsync(
        int roundId,
        int adminUserId
    );

    Task<List<TraderOpenRoundItem>> GetOpenRoundsForTraderAsync(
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
        RecordQuoteDecisionRequest request
    );

    Task<CustomerQuoteView?> GetCustomerQuoteAsync(
        long quoteId,
        int customerUserId
    );
}