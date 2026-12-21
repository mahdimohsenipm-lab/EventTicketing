using BuildingBlocks.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace Reservation.Domain.Entities;

public class ReservationItem: IEntity
{
    public int Id { get; set; }

    public int ReservationId { get; set; }

    public int TicketTypeId { get; set; }

    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public decimal TotalPrice { get; set; }

    // Navigation Properties

    public Reservations Reservation { get; set; } = null!;

    public ICollection<Ticket> Tickets { get; set; }
        = new List<Ticket>();
}