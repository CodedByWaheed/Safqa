namespace SAFQA_BL.DTOs.UserDTO;

public sealed record AdminCreateCustomerDto(string FullName,string Email,string Password,string? Phone);