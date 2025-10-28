using System;
using System.ComponentModel.DataAnnotations;

namespace PaymentService.Data;

public class Payment
{
    [Key]
    public string Id { get; set; } = Guid.NewGuid().ToString();

    public decimal Amount { get; set; }

    public string Currency { get; set; } = string.Empty;

    public string UserId { get; set; } = string.Empty;

    public string Status { get; set; } = "Created";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
