using Microsoft.Data.SqlClient;
using SAFQA_BL.Exceptions;
using SAFQA_BL.Interface;
using SAFQA_BL.Models;
using SAFQA_DL.Interfaces;
using SAFQA_DL.Models;

namespace SAFQA_BL.Services;

public class DeliveryAddressService : IDeliveryAddressService
{
    private readonly IDeliveryAddressRepository _repository;

    public DeliveryAddressService(
        IDeliveryAddressRepository repository)
    {
        _repository = repository;
    }

    public Task<DeliveryAddressModel?> GetMyAddressAsync(int userId)
    {
        if (userId <= 0)
            throw new ArgumentException("Invalid customer identity.");

        return _repository.GetByUserIdAsync(userId);
    }

    public Task<(DeliveryAddressModel Address, bool WasCreated)> SaveAddressAsync(int userId,DeliveryAddressRequestModel request)
    {
        if (userId <= 0)
            throw new ArgumentException("Invalid customer identity.");

        ValidateRequest(request);

        var address = new DeliveryAddressModel
        {
            City = request.City.Trim(),
            Area = request.Area.Trim(),
            DetailedAddress = request.DetailedAddress.Trim(),
            AddressNotes = string.IsNullOrWhiteSpace(request.AddressNotes)
                ? null
                : request.AddressNotes.Trim()
        };
        try
        {

        return _repository.UpsertAsync(userId, address);
        }
        catch (SqlException ex)
        {
            var mappedException = SqlExceptionMapper.Map(ex);

            if (mappedException is not null)
                throw mappedException;

            throw;
        }
    }

    private static void ValidateRequest(
        DeliveryAddressRequestModel request)
    {
        if (string.IsNullOrWhiteSpace(request.City))
            throw new ArgumentException("City is required.");

        if (request.City.Trim().Length > 100)
            throw new ArgumentException(
                "City cannot exceed 100 characters.");

        if (string.IsNullOrWhiteSpace(request.Area))
            throw new ArgumentException("Area is required.");

        if (request.Area.Trim().Length > 100)
            throw new ArgumentException(
                "Area cannot exceed 100 characters.");

        if (string.IsNullOrWhiteSpace(request.DetailedAddress))
            throw new ArgumentException(
                "Detailed address is required.");

        if (request.DetailedAddress.Trim().Length > 300)
            throw new ArgumentException(
                "Detailed address cannot exceed 300 characters.");

        if (request.AddressNotes?.Length > 500)
            throw new ArgumentException(
                "Address notes cannot exceed 500 characters.");
    }
}