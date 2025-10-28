using Grpc.Core;
using PaymentService.Protos;

namespace PaymentService.Grpc;

public class GrpcPaymentService : global::PaymentService.Protos.PaymentService.PaymentServiceBase
{
    private readonly Services.IPaymentService _service;

    public GrpcPaymentService(Services.IPaymentService service)
    {
        _service = service;
    }

    public override async Task<PaymentResponse> CreatePayment(PaymentRequest request, ServerCallContext context)
    {
        var entity = new Data.Payment
        {
            Id = string.IsNullOrEmpty(request.Id) ? Guid.NewGuid().ToString() : request.Id,
            Amount = Convert.ToDecimal(request.Amount),
            Currency = request.Currency ?? string.Empty,
            UserId = request.UserId ?? string.Empty,
            Status = "Created",
            CreatedAt = DateTime.UtcNow
        };

        var created = await _service.CreatePaymentAsync(entity, context.CancellationToken);

        return new PaymentResponse
        {
            Id = created.Id,
            Amount = Convert.ToDouble(created.Amount),
            Currency = created.Currency,
            Status = created.Status,
            CreatedAt = created.CreatedAt.ToString("o")
        };
    }

    public override async Task<GetPaymentResponse> GetPayment(GetPaymentRequest request, ServerCallContext context)
    {
        var payment = await _service.GetPaymentAsync(request.Id, context.CancellationToken);
        var response = new GetPaymentResponse();
        if (payment != null)
        {
            response.Payment = new PaymentResponse
            {
                Id = payment.Id,
                Amount = Convert.ToDouble(payment.Amount),
                Currency = payment.Currency,
                Status = payment.Status,
                CreatedAt = payment.CreatedAt.ToString("o")
            };
        }

        return response;
    }
}
