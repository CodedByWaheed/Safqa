using SAFQA_DL.Models.Reports;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SAFQA_DL.Interfaces
{
    public interface IReportsRepository
    {
        Task<OrdersTotalReportModel> GetOrdersTotalAsync(
       int actorUserId, DateTime? fromDate, DateTime? toDate);

        Task<List<OrdersByStatusReportModel>> GetOrdersByStatusAsync(
            int actorUserId, DateTime? fromDate, DateTime? toDate);

        Task<OrdersValueReportModel> GetOrdersValueAsync(
            int actorUserId, DateTime? fromDate, DateTime? toDate);

        Task<PurchasesTotalReportModel> GetPurchasesTotalAsync(
            int actorUserId, DateTime? fromDate, DateTime? toDate);

        Task<InitialProductMarginReportModel> GetInitialProductMarginAsync(
            int actorUserId, DateTime? fromDate, DateTime? toDate);

        Task<List<TopProductReportModel>> GetTopProductsAsync(
            int actorUserId, DateTime? fromDate, DateTime? toDate);

        Task<List<PurchasesBySupplierReportModel>> GetPurchasesBySupplierAsync(
            int actorUserId, DateTime? fromDate, DateTime? toDate);

        Task<RevenueBreakdownReportModel> GetRevenueBreakdownAsync(
            int actorUserId, DateTime? fromDate, DateTime? toDate);
    }
}
