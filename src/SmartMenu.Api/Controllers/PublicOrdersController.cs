using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using SmartMenu.Api.Models.Public;
using SmartMenu.Application.Contracts.Orders;

namespace SmartMenu.Api.Controllers;

[ApiController]
[Route("api/public/orders")]
[AllowAnonymous]
public sealed class PublicOrdersController : ControllerBase
{
    private readonly IOrderService _orderService;
    private readonly ILogger<PublicOrdersController> _logger;

    public PublicOrdersController(IOrderService orderService, ILogger<PublicOrdersController> logger)
    {
        _orderService = orderService;
        _logger = logger;
    }

    [HttpPost]
    public async Task<ActionResult<object>> CreateAsync([FromBody] CreateOrderRequest request, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        if (request.Items is null || request.Items.Count == 0)
        {
            return BadRequest(new ProblemDetails
            {
                Title = "Dữ liệu không hợp lệ",
                Detail = "Đơn hàng cần ít nhất một sản phẩm."
            });
        }

        try
        {
            var order = await _orderService.CreateAsync(
                request.PlaylistId,
                request.CustomerName,
                request.CustomerEmail,
                request.CustomerPhone,
                request.Notes,
                request.Items.Select(i => (i.ProductId, i.Quantity)).ToList(),
                cancellationToken);

            var response = new
            {
                order.Id,
                order.TotalAmount,
                order.CreatedAt
            };

            return Created($"/api/public/orders/{order.Id}", response);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Không thể tạo đơn hàng công khai cho playlist {PlaylistId}", request.PlaylistId);
            return BadRequest(new ProblemDetails
            {
                Title = "Không thể tạo đơn hàng",
                Detail = ex.Message
            });
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning(ex, "Dữ liệu không hợp lệ khi tạo đơn hàng công khai");
            return BadRequest(new ProblemDetails
            {
                Title = "Dữ liệu không hợp lệ",
                Detail = ex.Message
            });
        }
    }
}
