using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class Owner : BaseEntity
    {              
        public string? Address { get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
    }
}
