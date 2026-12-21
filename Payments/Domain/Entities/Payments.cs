using BuildingBlocks.Abstractions;
using Payment.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Payment.Domain.Entities;

public class Payments: IEntity
{
    public int Id { get; set; }

    public int ReservationId { get; set; }

    public int UserId { get; set; }

    public decimal Amount { get; set; }

    public string? TrackingNumber { get; set; }

    public string? TransactionNumber { get; set; }

    public PaymentStatus Status { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset? PaidAt { get; set; }
}
