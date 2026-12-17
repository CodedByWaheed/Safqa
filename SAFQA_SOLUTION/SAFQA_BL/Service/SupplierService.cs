using Microsoft.Data.SqlClient;
using SAFQA_BL.Exceptions;
using SAFQA_BL.Interface;
using SAFQA_BL.Models;
using SAFQA_DL.Interfaces;
using SAFQA_DL.Models;

namespace SAFQA_BL.Services;

public class SupplierService : ISupplierService
{
    private readonly ISupplierRepository _supplierRepository;

    public SupplierService(ISupplierRepository supplierRepository)
    {
        _supplierRepository = supplierRepository;
    }

    public async Task<SupplierListResultModel> GetAllAsync(
        string? search,
        bool? isActive,
        int page,
        int pageSize)
    {
        if (page < 1)
            throw new ArgumentException("Page must be greater than zero.");

        if (pageSize < 1 || pageSize > 100)
            throw new ArgumentException("PageSize must be between 1 and 100.");

        return await _supplierRepository.GetAllAsync(
            search, isActive, page, pageSize);
    }

    public async Task<SupplierModel?> GetByIdAsync(int supplierId)
    {
        if (supplierId <= 0)
            throw new ArgumentException("Invalid supplier ID.");

        return await _supplierRepository.GetByIdAsync(supplierId);
    }

    public async Task<int> CreateAsync(SupplierRequestModel request)
    {
        ValidateSupplier(request);

        var supplier = MapToModel(request);
        try
        {

            return await _supplierRepository.CreateAsync(supplier);
        }
        catch (SqlException ex)
        {
            var mappedException = SqlExceptionMapper.Map(ex);

            if (mappedException is not null)
                throw mappedException;

            throw;
        }
    }

    public async Task UpdateAsync(
        int supplierId,
        SupplierRequestModel request)
    {
        if (supplierId <= 0)
            throw new ArgumentException("Invalid supplier ID.");

        ValidateSupplier(request);

        var supplier = MapToModel(request);
        supplier.SupplierId = supplierId;
        try
        {

            await _supplierRepository.UpdateAsync(supplier);
        }
        catch (SqlException ex)
        {
            var mappedException = SqlExceptionMapper.Map(ex);

            if (mappedException is not null)
                throw mappedException;

            throw;
        }
    }

    public async Task UpdateStatusAsync(
        int supplierId,
        bool isActive)
    {
        if (supplierId <= 0)
            throw new ArgumentException("Invalid supplier ID.");
        try
        {

            await _supplierRepository.UpdateStatusAsync(supplierId, isActive);
        }
        catch (SqlException ex)
        {
            var mappedException = SqlExceptionMapper.Map(ex);

            if (mappedException is not null)
                throw mappedException;

            throw;
        }
    }

    private static void ValidateSupplier(SupplierRequestModel request)
    {
        if (request == null)
            throw new ArgumentException("Request body is required.");

        if (string.IsNullOrWhiteSpace(request.SupplierName))
            throw new ArgumentException("Supplier name is required.");

        if (request.SupplierName.Trim().Length > 150)
            throw new ArgumentException("Supplier name cannot exceed 150 characters.");

        if (request.Address?.Length > 300)
            throw new ArgumentException("Address cannot exceed 300 characters.");

        if (request.Notes?.Length > 1000)
            throw new ArgumentException("Notes cannot exceed 1000 characters.");

        if (request.Contacts == null || request.Contacts.Count == 0)
            throw new ArgumentException("At least one contact is required.");

        if (request.Contacts.Count(c => c.IsPrimary) > 1)
            throw new ArgumentException("Only one primary contact is allowed.");

        foreach (var contact in request.Contacts)
        {
            if (string.IsNullOrWhiteSpace(contact.Phone))
                throw new ArgumentException("Contact phone is required.");

            if (contact.Phone.Trim().Length > 20)
                throw new ArgumentException("Phone cannot exceed 20 characters.");

            if (contact.ContactName?.Length > 100)
                throw new ArgumentException("Contact name cannot exceed 100 characters.");

            if (contact.Notes?.Length > 300)
                throw new ArgumentException("Contact notes cannot exceed 300 characters.");
        }
    }

    private static SupplierModel MapToModel(SupplierRequestModel request)
    {
        return new SupplierModel
        {
            SupplierName = request.SupplierName.Trim(),
            Address = request.Address,
            Notes = request.Notes,

            Contacts = request.Contacts.Select(c => new SupplierContactModel
            {
                ContactName = c.ContactName?.Trim(),
                Phone = c.Phone.Trim(),
                IsPrimary = c.IsPrimary,
                Notes = c.Notes
            }).ToList()
        };
    }
}