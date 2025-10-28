using System.Threading;

namespace PaymentService.Repositories;

public interface IPaymentRepository
{
    Task CreateAsync(Data.Payment payment, CancellationToken cancellationToken = default);
    Task<Data.Payment?> GetByIdAsync(string id, CancellationToken cancellationToken = default);
}
