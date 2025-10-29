using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GymMangementDAL.Entities
{
    public class Session : BaseEntity
    {
        public string Description { get; set; } = null!;
        public int Capacity { get; set; }
        public DateTime StartAt { get; set; }
        public DateTime EndAt { get; set; }

        #region Relationships
        #region Session - Category
        public int CategoryId { get; set; }
        public Category SessionCategory { get; set; } = null!;
        #endregion
        #region Session - Trainer
        public int TrainerId { get; set; }
        public Trainer TrainerSession { get; set; } = null!;
        #endregion
        #region Session - MemberSession
        public ICollection<MemberSession> SessionsMembers { get; set; } = null!;
            
        #endregion
        #endregion
    }
}