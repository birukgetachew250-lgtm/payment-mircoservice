namespace PaymentService.Services;

public interface IPaymentService
{
    Task<Data.Payment> CreatePaymentAsync(Data.Payment payment, CancellationToken cancellationToken = default);
    Task<Data.Payment?> GetPaymentAsync(string id, CancellationToken cancellationToken = default);
}
