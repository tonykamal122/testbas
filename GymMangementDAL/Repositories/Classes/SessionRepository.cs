using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GymMangementDAL.Data.Contexts;
using GymMangementDAL.Entities;
using GymMangementDAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymMangementDAL.Repositories.Classes
{
    public class SessionRepository : GenericRepository<Session>, ISessionRepository
    {
        private readonly GymDbContext dbContext;

        public SessionRepository(GymDbContext dbContext) : base(dbContext)
        {
            this.dbContext = dbContext;
        }
        public IEnumerable<Session> GetAllSessionsWithTrainerAndCategory() =>
        dbContext.Sessions.Include(it => it.SessionCategory)
                          .Include(it => it.TrainerSession)
                          .ToList();

        public int GetCountOfBookdSlots(int SessionId) => dbContext.MemberSessions.Count(x => x.SessionId == SessionId);

        public Session? GetSessionsWithTrainerAndCategory(int SessionId) => dbContext.Sessions.Include(it => it.SessionCategory)
                          .Include(it => it.TrainerSession)
                          .FirstOrDefault(it => it.Id == SessionId);

    }
}