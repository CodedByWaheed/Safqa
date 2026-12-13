using System.ComponentModel.DataAnnotations;

namespace SAFQA_BL.DTOs.Cart;

public class UpdateCartItemRequest
{
    [Range(typeof(decimal), "0.01", "99999999.99")]
    public decimal Quantity { get; set; }
}