using SmartMenu.Domain.DomainModel.Common;

namespace SmartMenu.Domain.DomainModel.Payments;

public class PaymentIntent : BaseEntity, IAggregateRoot
{
    public Guid OrderId { get; private set; }
    public decimal Amount { get; private set; }
    public string Currency { get; private set; } = "VND";
    public PaymentStatus PaymentState { get; private set; } = PaymentStatus.Pending;
    public string GatewayTransactionId { get; private set; } = string.Empty;
    public string Provider { get; private set; } = "ZaloPay";

    public PaymentIntent(Guid orderId, decimal amount, string currency, string provider)
    {
        OrderId = orderId;
        Amount = amount;
        Currency = currency;
        Provider = provider;
    }

    public void UpdateStatus(PaymentStatus status, string transactionId)
    {
        PaymentState = status;
        GatewayTransactionId = transactionId;
        MarkUpdated();
    }
}

public enum PaymentStatus
{
    Pending = 0,
    Completed = 1,
    Failed = 2,
    Cancelled = 3
}
