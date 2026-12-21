using BuildingBlocks.Abstractions;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Identity.Domain.Entities
{
    

    public class User : IdentityUser<int>,IEntity
    {
        public bool IsDeleted { get; set; }

    }
}
