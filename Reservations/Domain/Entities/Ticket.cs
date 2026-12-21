using BuildingBlocks.Abstractions;
using Reservation.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Reservation.Domain.Entities;

public class Ticket: IEntity
{
    public int Id { get; set; }

    public int ReservationItemId { get; set; }

    public string TicketCode { get; set; } = null!;

    public TicketStatus Status { get; set; }

    public DateTimeOffset IssuedAt { get; set; }

    public DateTimeOffset? UsedAt { get; set; }

    // Navigation Properties

    public ReservationItem ReservationItem { get; set; } = null!;
}