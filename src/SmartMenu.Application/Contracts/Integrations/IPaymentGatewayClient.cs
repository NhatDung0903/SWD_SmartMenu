using System;
using System.Threading;
using System.Threading.Tasks;
using SmartMenu.Domain.DomainModel.Payments;

namespace SmartMenu.Application.Contracts.Integrations;

public interface IPaymentGatewayClient
{
    Task<PaymentIntent> CreatePaymentAsync(Guid intentId, decimal amount, string currency, CancellationToken cancellationToken = default);
    Task HandleCallbackAsync(string payloadJson, CancellationToken cancellationToken = default);
}
