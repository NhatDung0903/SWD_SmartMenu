using System;
using System.Threading;
using System.Threading.Tasks;
using SmartMenu.Application.Contracts.Integrations;
using SmartMenu.Domain.DomainModel.Payments;

namespace SmartMenu.Infrastructure.Services.Integrations;

public class PaymentGatewayClient : IPaymentGatewayClient
{
    public Task<PaymentIntent> CreatePaymentAsync(Guid intentId, decimal amount, string currency, CancellationToken cancellationToken = default)
        => throw new NotImplementedException();

    public Task HandleCallbackAsync(string payloadJson, CancellationToken cancellationToken = default)
        => throw new NotImplementedException();
}
