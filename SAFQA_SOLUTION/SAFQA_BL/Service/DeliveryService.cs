using Microsoft.Data.SqlClient;
using SAFQA_BL.Exceptions;
using SAFQA_BL.Interface;
using SAFQA_DL.Interfaces;
using SAFQA_DL.Models;
using SAFQA_DL.Models.Reports;
using SAFQA_DL.Repositories;

namespace SAFQA_BL.Services;

public class DeliveryService : IDeliveryService
{
    private readonly IDeliveryRepository _repository;

    public DeliveryService(IDeliveryRepository repository)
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

    public Task<List<DeliveryModel>> GetDeliveriesAsync(
        int actorUserId, byte? status, DateTime? fromDate,
        DateTime? toDate, string? search, int page, int pageSize)
    {
        ValidateActor(actorUserId);
        ValidatePeriod(fromDate, toDate);
        ValidatePage(page, pageSize);

        if (status.HasValue && (status < 1 || status > 6))
            throw new ArgumentException("Invalid delivery status.");

        search = string.IsNullOrWhiteSpace(search)
            ? null
            : search.Trim();

        return _repository.GetDeliveriesAsync(
            actorUserId, status, fromDate, toDate,
            search, page, pageSize);
    }

    public Task<DeliveryModel?> GetDeliveryByOrderAsync(
        int orderId, int actorUserId)
    {
        ValidateActor(actorUserId);

        if (orderId <= 0)
            throw new ArgumentException("Invalid order ID.");

        return _repository.GetDeliveryByOrderAsync(orderId, actorUserId);
    }

    public Task AssignDeliveryAsync(
        int orderId, string courierName, string courierPhone,
        int actorUserId, string ipAddress)
    {
        ValidateActor(actorUserId);

        if (orderId <= 0)
            throw new ArgumentException("Invalid order ID.");

        if (string.IsNullOrWhiteSpace(courierName) ||
            courierName.Trim().Length > 150)
            throw new ArgumentException("Valid courier name is required.");

        if (string.IsNullOrWhiteSpace(courierPhone) ||
            courierPhone.Trim().Length > 20)
            throw new ArgumentException("Valid courier phone is required.");
        try
        {

            return _repository.AssignDeliveryAsync(
                orderId, courierName.Trim(), courierPhone.Trim(),
                actorUserId, ipAddress);
        }
        catch (SqlException ex)
        {
            var mappedException = SqlExceptionMapper.Map(ex);

            if (mappedException is not null)
                throw mappedException;

            throw;
        }
    }

    public Task SetDeliveryStatusAsync(
        int deliveryId, byte status, string? notes,
        int actorUserId, string ipAddress)
    {
        ValidateActor(actorUserId);

        if (deliveryId <= 0)
            throw new ArgumentException("Invalid delivery ID.");

        if (status is not (3 or 4 or 5 or 6))
            throw new ArgumentException("Invalid delivery status transition.");

        if (status == 5 && string.IsNullOrWhiteSpace(notes))
            throw new ArgumentException(
                "Notes are required when delivery fails.");

        if (notes?.Length > 500)
            throw new ArgumentException(
                "Notes cannot exceed 500 characters.");
        try
        {

            return _repository.SetDeliveryStatusAsync(
                deliveryId, status,
                string.IsNullOrWhiteSpace(notes) ? null : notes.Trim(),
                actorUserId, ipAddress);
        }
        catch (SqlException ex)
        {
            var mappedException = SqlExceptionMapper.Map(ex);

            if (mappedException is not null)
                throw mappedException;

            throw;
        }
    }

    
}