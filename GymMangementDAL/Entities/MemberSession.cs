using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GymMangementDAL.Entities
{
    public class MemberSession : BaseEntity
    {
        //BookingDate - CreatedAt
        public bool IsAttended { get; set; }
        public int MemberId { get; set; }
        public int SessionId { get; set; }
        public Member Member { get; set; } = null!;

        public Session Session { get; set; } = null!;

    }
}