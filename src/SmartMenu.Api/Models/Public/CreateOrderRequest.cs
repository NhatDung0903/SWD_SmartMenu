using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SmartMenu.Api.Models.Public;

public sealed class CreateOrderRequest
{
    [Required]
    public Guid PlaylistId { get; set; }

    [Required]
    [StringLength(150)]
    public string CustomerName { get; set; } = string.Empty;

    [EmailAddress]
    [StringLength(200)]
    public string CustomerEmail { get; set; } = string.Empty;

    [StringLength(30)]
    public string CustomerPhone { get; set; } = string.Empty;

    [StringLength(500)]
    public string Notes { get; set; } = string.Empty;

    [MinLength(1, ErrorMessage = "Đơn hàng cần ít nhất một sản phẩm.")]
    public List<CreateOrderItemRequest> Items { get; set; } = new();
}

public sealed class CreateOrderItemRequest
{
    [Required]
    public Guid ProductId { get; set; }

    [Range(1, 20)]
    public int Quantity { get; set; } = 1;
}
