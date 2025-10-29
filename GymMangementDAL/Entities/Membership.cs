using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GymMangementDAL.Entities
{
    public class Membership : BaseEntity
    {
        //StartDate - CreatedAt
        #region Relationships
        #region Membership - Member
        public Member Member { get; set; } = null!;
        public int MemberId { get; set; }
        #endregion
        #region Membership - Plan
        public int PlanId { get; set; }
        public Plan Plan { get; set; } = null!;
        #endregion
        #endregion
        public DateTime EndDate { get; set; }
        //Readonly Property [Computed Property]
        public string Status
        {
            get
            {
                if (EndDate <= DateTime.Now)
                    return "Expired";
                else return "Active";
            }
        }
    }
}