using System;
using System.Threading;
using System.Threading.Tasks;
using SmartMenu.Domain.DomainModel.Payments;

namespace SmartMenu.Application.Contracts.Payments;

public interface IPaymentService
{
    Task<PaymentIntent> CreateIntentAsync(Guid orderId, decimal amount, string currency, string provider, CancellationToken cancellationToken = default);
    Task<PaymentIntent> UpdateStatusAsync(Guid intentId, PaymentStatus status, string gatewayTransactionId, CancellationToken cancellationToken = default);
}
