using BuildingBlocks.Abstractions;
using Reservation.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace Reservation.Domain.Entities;

public class Reservations: IEntity
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public string ReservationNumber { get; set; } = null!;

    public decimal TotalPrice { get; set; }

    public ReservationStatus Status { get; set; }

    public DateTimeOffset ExpiresAt { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    // Navigation Properties

    public ICollection<ReservationItem> Items { get; set; }
        = new List<ReservationItem>();
}