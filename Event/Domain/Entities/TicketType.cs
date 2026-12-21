using BuildingBlocks.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Event.Domain.Entities;

public class TicketType: IEntity
{
    public int Id { get; set; }

    public int EventId { get; set; }

    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public decimal Price { get; set; }

    public int Capacity { get; set; }

    public bool IsActive { get; set; }

    public bool IsDeleted { get; set; }

    // Navigation Properties

    public Events Event { get; set; } = null!;
}