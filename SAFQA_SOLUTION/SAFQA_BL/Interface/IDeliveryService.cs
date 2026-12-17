using SAFQA_DL.Models;
using SAFQA_DL.Models.Reports;

namespace SAFQA_BL.Interface;

public interface IDeliveryService
{
    Task<List<DeliveryModel>> GetDeliveriesAsync(
        int actorUserId, byte? status, DateTime? fromDate,
        DateTime? toDate, string? search, int page, int pageSize);

    Task<DeliveryModel?> GetDeliveryByOrderAsync(int orderId, int actorUserId);

    Task AssignDeliveryAsync(
        int orderId, string courierName, string courierPhone,
        int actorUserId, string ipAddress);

    Task SetDeliveryStatusAsync(
        int deliveryId, byte status, string? notes,
        int actorUserId, string ipAddress);



   
}