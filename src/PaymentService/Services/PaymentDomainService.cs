namespace PaymentService.Services;

public class PaymentDomainService : IPaymentService
{
    private readonly Repositories.IPaymentRepository _repository;

    public PaymentDomainService(Repositories.IPaymentRepository repository)
    {
        _repository = repository;
    }

    public async Task<Data.Payment> CreatePaymentAsync(Data.Payment payment, CancellationToken cancellationToken = default)
    {
        // Basic business logic: ensure Id and CreatedAt are set
        if (string.IsNullOrEmpty(payment.Id)) payment.Id = Guid.NewGuid().ToString();
        payment.CreatedAt = payment.CreatedAt == default ? DateTime.UtcNow : payment.CreatedAt;
        await _repository.CreateAsync(payment, cancellationToken);
        return payment;
    }

    public async Task<Data.Payment?> GetPaymentAsync(string id, CancellationToken cancellationToken = default)
    {
        return await _repository.GetByIdAsync(id, cancellationToken);
    }
}
