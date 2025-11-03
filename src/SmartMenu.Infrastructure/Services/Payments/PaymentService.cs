using System;
using System.Threading;
using System.Threading.Tasks;
using SmartMenu.Application.Contracts.Payments;
using SmartMenu.Domain.DomainModel.Payments;

namespace SmartMenu.Infrastructure.Services.Payments;

public class PaymentService : IPaymentService
{
    public Task<PaymentIntent> CreateIntentAsync(Guid orderId, decimal amount, string currency, string provider, CancellationToken cancellationToken = default)
        => throw new NotImplementedException();

    public Task<PaymentIntent> UpdateStatusAsync(Guid intentId, PaymentStatus status, string gatewayTransactionId, CancellationToken cancellationToken = default)
        => throw new NotImplementedException();
}
