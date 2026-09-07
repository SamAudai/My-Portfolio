using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class Experience : BaseEntity
    {
        public string? Date { get; set; }
        public string? Description { get; set; }
    }
}
