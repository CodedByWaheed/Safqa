using SAFQA_DL.Models;
using SAFQA_DL.Models.Reports;

namespace SAFQA_DL.Interfaces;

public interface IDeliveryRepository
{
    Task<List<DeliveryModel>> GetDeliveriesAsync(
        int actorUserId,
        byte? deliveryStatus,
        DateTime? fromDate,
        DateTime? toDate,
        string? search,
        int page,
        int pageSize);

    Task<DeliveryModel?> GetDeliveryByOrderAsync(
        int orderId,
        int actorUserId);

    Task AssignDeliveryAsync(
        int orderId,
        string courierName,
        string courierPhone,
        int actorUserId,
        string ipAddress);

    Task SetDeliveryStatusAsync(
        int deliveryId,
        byte newStatus,
        string? notes,
        int actorUserId,
        string ipAddress);

   
}