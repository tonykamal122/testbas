using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GymMangementDAL.Entities
{
    public class Member : GymUser
    {
        //JoinedAt - CreatedAt
        public string? Photo { get; set; }
        #region RelationShips

        #region Member - HealthRecord
        public HealthRecord HealthRecord { get; set; } = null!;

        #endregion

        #region Membership - Member
        public ICollection<Membership> Memberships { get; set; } = null!;

        #endregion
        #region MemberSession - Member
        public ICollection<MemberSession> MemberSessions { get; set; } = null!;

        #endregion
        #endregion
    }
}