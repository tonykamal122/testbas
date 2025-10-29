using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GymMangementDAL.Entities
{
    public class Plan : BaseEntity
    {
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public int DurationDays { get; set; }
        public int Price { get; set; }
        public bool IsActive { get; set; }
        #region Relationships
        #region Plan - Membership
        public ICollection<Membership> PlanMembers { get; set; } = null!;
            
        #endregion

        #endregion
    }
}