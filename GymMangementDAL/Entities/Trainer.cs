using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GymMangementDAL.Entities.Enums;

namespace GymMangementDAL.Entities
{
    public class Trainer : GymUser
    {
        //HireDate - CreatedAt
        public Specialties Specialties { get; set; }
        #region RelationShips
        #region Trainer - Session
        public ICollection<Session> Sessions { get; set; } = null!;    
        #endregion
        #endregion
    }
}