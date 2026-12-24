using Microsoft.Data.SqlClient;
using SAFQA_BL.Models.Bidding;
using SAFQA_DL.Interfaces;
using SAFQA_DL.Models.Bidding;
using System.Data;

namespace SAFQA_DL.Repositories;

public sealed class BiddingRepository : IBiddingRepository
{
    private readonly IDbConnectionFactory _factory;

    public BiddingRepository(IDbConnectionFactory factory)
        => _factory = factory;

    private SqlCommand Proc(SqlConnection c, string name)
        => new(name, c)
        {
            CommandType = CommandType.StoredProcedure
        };

    private static void AddInt(
        SqlCommand c,
        string name,
        int value
    )
        => c.Parameters.Add(name, SqlDbType.Int).Value = value;

    private static void AddLong(
        SqlCommand c,
        string name,
        long value
    )
        => c.Parameters.Add(name, SqlDbType.BigInt).Value = value;

    private static void AddText(
        SqlCommand c,
        string name,
        string value,
        int size
    )
        => c.Parameters.Add(
            name,
            SqlDbType.NVarChar,
            size
        ).Value = value;

    public async Task<BiddingRoundCreated> CreateRoundAsync(
        int orderId,
        int adminUserId
    )
    {
        await using var c = _factory.CreateConnection();

        await using var cmd = Proc(
            c,
            "dbo.USP_Bidding_Admin_CreateRound"
        );

        AddInt(cmd, "@OrderId", orderId);
        AddInt(cmd, "@AdminUserId", adminUserId);

        await c.OpenAsync();

        await using var r = await cmd.ExecuteReaderAsync();

        if (!await r.ReadAsync())
            throw new InvalidOperationException(
                "Round creation returned no result."
            );

        return new BiddingRoundCreated
        {
            RoundId = r.GetInt32(
                r.GetOrdinal("RoundId")
            ),

            RoundNumber = r.GetInt32(
                r.GetOrdinal("RoundNumber")
            )
        };
    }

    public async Task ActivateRoundAsync(
        int roundId,
        int adminUserId
    )
    {
        await using var c = _factory.CreateConnection();

        await using var cmd = Proc(
            c,
            "dbo.USP_Bidding_Admin_ActivateRound"
        );

        AddInt(cmd, "@RoundId", roundId);
        AddInt(cmd, "@AdminUserId", adminUserId);

        await c.OpenAsync();

        await cmd.ExecuteNonQueryAsync();
    }

    public async Task<List<TraderOpenRoundItemData>>GetOpenRoundsForTraderAsync(int traderUserId)
    {
        var list = new List<TraderOpenRoundItemData>();

        await using var c = _factory.CreateConnection();

        await using var cmd = Proc(c,"dbo.USP_Bidding_Trader_GetOpenRounds");

        AddInt(cmd, "@TraderUserId", traderUserId);

        await c.OpenAsync();

        await using var r = await cmd.ExecuteReaderAsync();

        while (await r.ReadAsync())
        {
            list.Add(new TraderOpenRoundItemData
            {
                RoundId = r.GetInt32(r.GetOrdinal("RoundId")),

                OrderId = r.GetInt32(r.GetOrdinal("OrderId")),

                RoundNumber = r.GetInt32(r.GetOrdinal("RoundNumber")),

                ActivatedAt = r.IsDBNull(r.GetOrdinal("ActivatedAt"))? null: r.GetDateTime(r.GetOrdinal("ActivatedAt")),

                ExpiresAt = r.IsDBNull(r.GetOrdinal("ExpiresAt"))? null: r.GetDateTime(r.GetOrdinal("ExpiresAt")),

                RoundItemId = r.GetInt32(r.GetOrdinal("RoundItemId")),

                OrderItemId = r.GetInt32(r.GetOrdinal("OrderItemId")),

                ProductName = r.GetString(r.GetOrdinal("ProductName")),

                UnitName = r.GetString(r.GetOrdinal("UnitName")),

                RequestedQuantity = r.GetDecimal(r.GetOrdinal("RequestedQuantity")),

                LowestCompetitorPrice = r.IsDBNull(r.GetOrdinal("LowestCompetitorPrice"))? null: r.GetDecimal(r.GetOrdinal("LowestCompetitorPrice")),

                MyCurrentPrice = r.IsDBNull(r.GetOrdinal("MyCurrentPrice"))? null: r.GetDecimal(r.GetOrdinal("MyCurrentPrice"))
            });
        }

        return list;
    }

    public async Task<long> SaveBidItemAsync(
        int traderUserId,
        SaveBidItemRequest request
    )
    {
        await using var c = _factory.CreateConnection();

        await using var cmd = Proc(
            c,
            "dbo.USP_Bidding_Trader_SaveBidItem"
        );

        AddInt(cmd, "@TraderUserId", traderUserId);
        AddInt(cmd, "@RoundId", request.RoundId);
        AddInt(cmd, "@OrderItemId", request.OrderItemId);

        var price = cmd.Parameters.Add(
            "@OfferedUnitPrice",
            SqlDbType.Decimal
        );

        price.Precision = 12;
        price.Scale = 2;
        price.Value = request.OfferedUnitPrice;

        await c.OpenAsync();

        return Convert.ToInt64(
            await cmd.ExecuteScalarAsync()
        );
    }

    public async Task WithdrawBidItemAsync(
        int traderUserId,
        WithdrawBidItemRequest request
    )
    {
        await using var c = _factory.CreateConnection();

        await using var cmd = Proc(
            c,
            "dbo.USP_Bidding_Trader_WithdrawBidItem"
        );

        AddInt(cmd, "@TraderUserId", traderUserId);
        AddInt(cmd, "@RoundId", request.RoundId);
        AddInt(cmd, "@OrderItemId", request.OrderItemId);

        await c.OpenAsync();

        await cmd.ExecuteNonQueryAsync();
    }

    public async Task<List<MyBidItemView>> GetMyBidsAsync(
        int roundId,
        int traderUserId
    )
    {
        var list = new List<MyBidItemView>();

        await using var c = _factory.CreateConnection();

        await using var cmd = Proc(
            c,
            "dbo.USP_Bidding_Trader_GetMyBids"
        );

        AddInt(cmd, "@RoundId", roundId);
        AddInt(cmd, "@TraderUserId", traderUserId);

        await c.OpenAsync();

        await using var r = await cmd.ExecuteReaderAsync();

        while (await r.ReadAsync())
        {
            list.Add(new MyBidItemView
            {
                OrderItemId = r.GetInt32(
                    r.GetOrdinal("OrderItemId")
                ),

                ProductName = r.GetString(
                    r.GetOrdinal("ProductName")
                ),

                UnitName = r.GetString(
                    r.GetOrdinal("UnitName")
                ),

                RequestedQuantity = r.GetDecimal(
                    r.GetOrdinal("RequestedQuantity")
                ),

                OfferedUnitPrice = r.IsDBNull(
                    r.GetOrdinal("OfferedUnitPrice")
                )
                    ? null
                    : r.GetDecimal(
                        r.GetOrdinal("OfferedUnitPrice")
                    ),

                BidItemStatus = r.GetByte(
                    r.GetOrdinal("BidItemStatus")
                ),

                SubmittedAt = r.GetDateTime(
                    r.GetOrdinal("SubmittedAt")
                ),

                LastUpdatedAt = r.GetDateTime(
                    r.GetOrdinal("LastUpdatedAt")
                )
            });
        }

        return list;
    }

    public async Task<List<BiddingRoundItemView>>
        GetAdminResultsAsync(int roundId)
    {
        var list = new List<BiddingRoundItemView>();

        await using var c = _factory.CreateConnection();

        await using var cmd = Proc(
            c,
            "dbo.USP_Bidding_Admin_GetRoundResults"
        );

        AddInt(cmd, "@RoundId", roundId);

        await c.OpenAsync();

        await using var r = await cmd.ExecuteReaderAsync();

        while (await r.ReadAsync())
        {
            list.Add(new BiddingRoundItemView
            {
                RoundId = r.GetInt32(
                    r.GetOrdinal("RoundId")
                ),

                OrderId = r.GetInt32(
                    r.GetOrdinal("OrderId")
                ),

                RoundStatus = r.GetByte(
                    r.GetOrdinal("RoundStatus")
                ),

                ActivatedAt = r.IsDBNull(
                    r.GetOrdinal("ActivatedAt")
                )
                    ? null
                    : r.GetDateTime(
                        r.GetOrdinal("ActivatedAt")
                    ),

                ExpiresAt = r.IsDBNull(
                    r.GetOrdinal("ExpiresAt")
                )
                    ? null
                    : r.GetDateTime(
                        r.GetOrdinal("ExpiresAt")
                    ),

                OrderItemId = r.GetInt32(
                    r.GetOrdinal("OrderItemId")
                ),

                ProductName = r.GetString(
                    r.GetOrdinal("ProductName")
                ),

                UnitName = r.GetString(
                    r.GetOrdinal("UnitName")
                ),

                RequestedQuantity = r.GetDecimal(
                    r.GetOrdinal("RequestedQuantity")
                ),

                SupplierId = r.IsDBNull(
                    r.GetOrdinal("SupplierId")
                )
                    ? null
                    : r.GetInt32(
                        r.GetOrdinal("SupplierId")
                    ),

                SupplierName = r.IsDBNull(
                    r.GetOrdinal("SupplierName")
                )
                    ? null
                    : r.GetString(
                        r.GetOrdinal("SupplierName")
                    ),

                BidItemId = r.IsDBNull(
                    r.GetOrdinal("BidItemId")
                )
                    ? null
                    : r.GetInt64(
                        r.GetOrdinal("BidItemId")
                    ),

                OfferedUnitPrice = r.IsDBNull(
                    r.GetOrdinal("OfferedUnitPrice")
                )
                    ? null
                    : r.GetDecimal(
                        r.GetOrdinal("OfferedUnitPrice")
                    ),

                SubmittedAt = r.IsDBNull(
                    r.GetOrdinal("SubmittedAt")
                )
                    ? null
                    : r.GetDateTime(
                        r.GetOrdinal("SubmittedAt")
                    ),

                BidItemStatus = r.IsDBNull(
                    r.GetOrdinal("BidItemStatus")
                )
                    ? null
                    : r.GetByte(
                        r.GetOrdinal("BidItemStatus")
                    ),

                PriceRank = r.IsDBNull(
                    r.GetOrdinal("PriceRank")
                )
                    ? null
                    : Convert.ToInt32(r["PriceRank"])
            });
        }

        return list;
    }

    public async Task<BiddingRoundResult> CloseRoundAsync(
        int roundId,
        int adminUserId,
        bool closeEarly
    )
    {
        await using var c = _factory.CreateConnection();

        await using var cmd = Proc(
            c,
            "dbo.USP_Bidding_Admin_CloseRound"
        );

        AddInt(cmd, "@RoundId", roundId);
        AddInt(cmd, "@AdminUserId", adminUserId);

        cmd.Parameters.Add(
            "@CloseEarly",
            SqlDbType.Bit
        ).Value = closeEarly;

        await c.OpenAsync();

        await using var r = await cmd.ExecuteReaderAsync();

        if (!await r.ReadAsync())
            throw new InvalidOperationException(
                "Close round returned no result."
            );

        return new BiddingRoundResult
        {
            IsComplete = r.GetBoolean(
                r.GetOrdinal("IsComplete")
            ),

            RequiresLegacyFallback = r.GetBoolean(
                r.GetOrdinal("RequiresLegacyFallback")
            )
        };
    }

    public async Task ExcludeBidItemAsync(
        int roundId,
        long bidItemId,
        int adminUserId,
        string reason
    )
    {
        await using var c = _factory.CreateConnection();

        await using var cmd = Proc(
            c,
            "dbo.USP_Bidding_Admin_ExcludeBidItem"
        );

        AddInt(cmd, "@RoundId", roundId);
        AddLong(cmd, "@BidItemId", bidItemId);
        AddInt(cmd, "@AdminUserId", adminUserId);
        AddText(cmd, "@Reason", reason, 500);

        await c.OpenAsync();

        await cmd.ExecuteNonQueryAsync();
    }

    public async Task CancelRoundAsync(
        int roundId,
        int adminUserId,
        string reason
    )
    {
        await using var c = _factory.CreateConnection();

        await using var cmd = Proc(
            c,
            "dbo.USP_Bidding_Admin_CancelRound"
        );

        AddInt(cmd, "@RoundId", roundId);
        AddInt(cmd, "@AdminUserId", adminUserId);
        AddText(cmd, "@Reason", reason, 500);

        await c.OpenAsync();

        await cmd.ExecuteNonQueryAsync();
    }

    public async Task<BiddingQuoteResult> CreateQuoteAsync(
        int roundId,
        int adminUserId,
        CreateCustomerQuoteRequest request
    )
    {
        await using var c = _factory.CreateConnection();

        await using var cmd = Proc(
            c,
            "dbo.USP_Bidding_Admin_CreateCustomerQuote"
        );

        AddInt(cmd, "@RoundId", roundId);
        AddInt(cmd, "@AdminUserId", adminUserId);

        var percentage = cmd.Parameters.Add(
            "@PlatformPercentage",
            SqlDbType.Decimal
        );

        percentage.Precision = 7;
        percentage.Scale = 4;
        percentage.Value = request.PlatformPercentage;

        var delivery = cmd.Parameters.Add(
            "@DeliveryFee",
            SqlDbType.Decimal
        );

        delivery.Precision = 10;
        delivery.Scale = 2;
        delivery.Value = request.DeliveryFee;

        await c.OpenAsync();

        await using var r = await cmd.ExecuteReaderAsync();

        if (!await r.ReadAsync())
            throw new InvalidOperationException(
                "Quote creation returned no result."
            );

        return new BiddingQuoteResult
        {
            QuoteId = r.GetInt64(
                r.GetOrdinal("QuoteId")
            ),

            QuoteNumber = r.GetString(
                r.GetOrdinal("QuoteNumber")
            ),

            Subtotal = r.GetDecimal(
                r.GetOrdinal("Subtotal")
            ),

            DeliveryFee = r.GetDecimal(
                r.GetOrdinal("DeliveryFee")
            ),

            TotalAmount = r.GetDecimal(
                r.GetOrdinal("TotalAmount")
            )
        };
    }

    public async Task SendQuoteAsync(
        long quoteId,
        int adminUserId
    )
    {
        await using var c = _factory.CreateConnection();

        await using var cmd = Proc(
            c,
            "dbo.USP_Bidding_Admin_SendCustomerQuote"
        );

        AddLong(cmd, "@QuoteId", quoteId);
        AddInt(cmd, "@AdminUserId", adminUserId);

        await c.OpenAsync();

        await cmd.ExecuteNonQueryAsync();
    }

    public async Task RecordQuoteDecisionAsync(long quoteId,int adminUserId,RecordQuoteDecisionRequest request , string sellerName)
    {
        await using var c = _factory.CreateConnection();

        await using var cmd = Proc(c,"dbo.USP_Bidding_Admin_RecordQuoteDecision");

        AddLong(cmd, "@QuoteId", quoteId);
        AddInt(cmd, "@AdminUserId", adminUserId);

        cmd.Parameters.Add("@Approved",SqlDbType.Bit).Value = request.Approved;

        cmd.Parameters.Add("@Reason",SqlDbType.NVarChar,500).Value = (object?)request.Reason ?? DBNull.Value;

        cmd.Parameters.Add("@SellerName", SqlDbType.NVarChar, 150).Value = sellerName;
        await c.OpenAsync();

        await cmd.ExecuteNonQueryAsync();
    }

    public async Task<CustomerQuoteView?> GetCustomerQuoteAsync(
        long quoteId,
        int customerUserId
    )
    {
        await using var c = _factory.CreateConnection();

        await using var cmd = Proc(
            c,
            "dbo.USP_Bidding_Customer_GetQuote"
        );

        AddLong(cmd, "@QuoteId", quoteId);
        AddInt(cmd, "@CustomerUserId", customerUserId);

        await c.OpenAsync();

        await using var r = await cmd.ExecuteReaderAsync();

        if (!await r.ReadAsync())
            return null;

        var result = new CustomerQuoteView
        {
            Header = new CustomerQuoteHeaderView
            {
                QuoteId = r.GetInt64(
                    r.GetOrdinal("QuoteId")
                ),

                QuoteNumber = r.GetString(
                    r.GetOrdinal("QuoteNumber")
                ),

                QuoteStatus = r.GetByte(
                    r.GetOrdinal("QuoteStatus")
                ),

                CreatedAt = r.GetDateTime(
                    r.GetOrdinal("CreatedAt")
                ),

                SentAt = r.IsDBNull(
                    r.GetOrdinal("SentAt")
                )
                    ? null
                    : r.GetDateTime(
                        r.GetOrdinal("SentAt")
                    ),

                Subtotal = r.GetDecimal(
                    r.GetOrdinal("Subtotal")
                ),

                DeliveryFee = r.GetDecimal(
                    r.GetOrdinal("DeliveryFee")
                ),

                TotalAmount = r.GetDecimal(
                    r.GetOrdinal("TotalAmount")
                )
            }
        };

        await r.NextResultAsync();

        while (await r.ReadAsync())
        {
            result.Items.Add(new CustomerQuoteItemView
            {
                ProductName = r.GetString(
                    r.GetOrdinal("ProductName")
                ),

                UnitName = r.GetString(
                    r.GetOrdinal("UnitName")
                ),

                Quantity = r.GetDecimal(
                    r.GetOrdinal("Quantity")
                ),

                CustomerUnitPrice = r.GetDecimal(
                    r.GetOrdinal("CustomerUnitPrice")
                ),

                LineTotal = r.GetDecimal(
                    r.GetOrdinal("LineTotal")
                )
            });
        }

        return result;
    }
}