using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GymMangementDAL.Entities
{
    //1-1 Relationship with member [Shard PK]
    public class HealthRecord : BaseEntity
    {
        public decimal Height { get; set; }
        public decimal Width { get; set; }
        public string BloodType { get; set; } = null!;
        public string? Note { get; set; }
    }
}