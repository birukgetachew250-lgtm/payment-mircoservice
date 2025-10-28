using Microsoft.EntityFrameworkCore;

namespace PaymentService.Repositories;

public class PaymentRepository : IPaymentRepository
{
    private readonly Data.PaymentDbContext _db;

    public PaymentRepository(Data.PaymentDbContext db)
    {
        _db = db;
    }

    public async Task CreateAsync(Data.Payment payment, CancellationToken cancellationToken = default)
    {
        _db.Payments.Add(payment);
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task<Data.Payment?> GetByIdAsync(string id, CancellationToken cancellationToken = default)
    {
        return await _db.Payments.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }
}
