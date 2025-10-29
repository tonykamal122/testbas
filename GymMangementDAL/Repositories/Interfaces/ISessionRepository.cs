using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GymMangementDAL.Entities;

namespace GymMangementDAL.Repositories.Interfaces
{
    public interface ISessionRepository : IGenericRepository<Session>
    {
        IEnumerable<Session> GetAllSessionsWithTrainerAndCategory();
        int GetCountOfBookdSlots(int SessionId);
        Session? GetSessionsWithTrainerAndCategory(int SessionId);
    }
}