using SAFQA_BL.Interface;
using SAFQA_DL.Interfaces;
using SAFQA_DL.Models.Reports;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SAFQA_BL.Service
{
    public class ReportsService : IReportsService
    {
        private readonly IReportsRepository _repository;

        public ReportsService(IReportsRepository repository)
        {
            _repository = repository;
        }

        private static void ValidateActor(int actorUserId)
        {
            if (actorUserId <= 0)
                throw new ArgumentException("Invalid admin identity.");
        }

        private static void ValidatePeriod(DateTime? fromDate, DateTime? toDate)
        {
            if (fromDate.HasValue && toDate.HasValue &&
                fromDate.Value.Date > toDate.Value.Date)
            {
                throw new ArgumentException(
                    "FromDate cannot be after ToDate.");
            }
        }

        private static void ValidatePage(int page, int pageSize)
        {
            if (page < 1)
                throw new ArgumentException("Page must be greater than zero.");

            if (pageSize < 1 || pageSize > 100)
                throw new ArgumentException("PageSize must be between 1 and 100.");
        }
        public Task<OrdersTotalReportModel> GetOrdersTotalAsync(
        int actorUserId, DateTime? fromDate, DateTime? toDate)
        {
            ValidateActor(actorUserId);
            ValidatePeriod(fromDate, toDate);
            return _repository.GetOrdersTotalAsync(actorUserId, fromDate, toDate);
        }

        public Task<List<OrdersByStatusReportModel>> GetOrdersByStatusAsync(
            int actorUserId, DateTime? fromDate, DateTime? toDate)
        {
            ValidateActor(actorUserId);
            ValidatePeriod(fromDate, toDate);
            return _repository.GetOrdersByStatusAsync(actorUserId, fromDate, toDate);
        }

        public Task<OrdersValueReportModel> GetOrdersValueAsync(
            int actorUserId, DateTime? fromDate, DateTime? toDate)
        {
            ValidateActor(actorUserId);
            ValidatePeriod(fromDate, toDate);
            return _repository.GetOrdersValueAsync(actorUserId, fromDate, toDate);
        }

        public Task<PurchasesTotalReportModel> GetPurchasesTotalAsync(
            int actorUserId, DateTime? fromDate, DateTime? toDate)
        {
            ValidateActor(actorUserId);
            ValidatePeriod(fromDate, toDate);
            return _repository.GetPurchasesTotalAsync(actorUserId, fromDate, toDate);
        }

        public Task<InitialProductMarginReportModel> GetInitialProductMarginAsync(
            int actorUserId, DateTime? fromDate, DateTime? toDate)
        {
            ValidateActor(actorUserId);
            ValidatePeriod(fromDate, toDate);
            return _repository.GetInitialProductMarginAsync(actorUserId, fromDate, toDate);
        }

        public Task<List<TopProductReportModel>> GetTopProductsAsync(
            int actorUserId, DateTime? fromDate, DateTime? toDate)
        {
            ValidateActor(actorUserId);
            ValidatePeriod(fromDate, toDate);
            return _repository.GetTopProductsAsync(actorUserId, fromDate, toDate);
        }

        public Task<List<PurchasesBySupplierReportModel>> GetPurchasesBySupplierAsync(
            int actorUserId, DateTime? fromDate, DateTime? toDate)
        {
            ValidateActor(actorUserId);
            ValidatePeriod(fromDate, toDate);
            return _repository.GetPurchasesBySupplierAsync(actorUserId, fromDate, toDate);
        }

        public Task<RevenueBreakdownReportModel> GetRevenueBreakdownAsync(
            int actorUserId, DateTime? fromDate, DateTime? toDate)
        {
            ValidateActor(actorUserId);
            ValidatePeriod(fromDate, toDate);
            return _repository.GetRevenueBreakdownAsync(actorUserId, fromDate, toDate);
        }
    }
}
