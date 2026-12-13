using System.ComponentModel.DataAnnotations;

namespace SAFQA_BL.DTOs.Cart;

public class AddCartItemRequest
{
    [Range(1, int.MaxValue)]
    public int ProductId { get; set; }

    [Range(typeof(decimal), "0.01", "99999999.99")]
    public decimal Quantity { get; set; }
}