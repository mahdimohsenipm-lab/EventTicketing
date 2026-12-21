using BuildingBlocks.Abstractions;
using Event.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Event.Domain.Entities
{
  

    public class Events:IEntity
    {
        public int Id { get; set; }

        public string Title { get; set; } = null!;

        public string Description { get; set; } = null!;

        public string? ImageUrl { get; set; }

        public DateTimeOffset StartDate { get; set; }

        public DateTimeOffset EndDate { get; set; }

        public string Location { get; set; } = null!;

        public string? Address { get; set; }

        public int Capacity { get; set; }

        public int CreatedByUserId { get; set; }

        public DateTimeOffset CreatedAt { get; set; }

        public DateTimeOffset? UpdatedAt { get; set; }

        public EventStatus Status { get; set; }

        public bool IsDeleted { get; set; }

        // Navigation Properties

        public ICollection<TicketType> TicketTypes { get; set; }
            = new List<TicketType>();
    }
}
