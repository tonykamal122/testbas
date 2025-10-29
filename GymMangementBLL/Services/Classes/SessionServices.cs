using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using GymManagementSystemBLL.ViewModels.SessionViewModels;
using GymMangementBLL.Services.Interfaces;
using GymMangementBLL.ViewModels.SessionViewModels;
using GymMangementDAL.Entities;
using GymMangementDAL.Repositories.Interfaces;

namespace GymMangementBLL.Services.Classes
{
    public class SessionServices : ISessionServices
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IMapper mapper;

        public SessionServices(IUnitOfWork unitOfWork, IMapper mapper)
        {
            this.unitOfWork = unitOfWork;
            this.mapper = mapper;
        }

        public bool CreateSession(CreateSessionViewModel newSession)
        {
            try
            {
                if (!IsTrainerExists(newSession.TrainerId) || !IsCategoryExists(newSession.CategoryId) || !IsDateTimeValid(newSession.StartDate, newSession.EndDate))
                    return false;
                if (newSession.Capacity > 25 || newSession.Capacity < 0) return false;
                var session = mapper.Map<Session>(newSession);
                unitOfWork.SessionRepository.Add(session);
                return unitOfWork.SaveChanges() > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Create Session Faild {ex}");
                return false;
            }
        }

        public IEnumerable<SessionViewModel> GetAllSession()
        {
            var Sessions = unitOfWork.SessionRepository.GetAllSessionsWithTrainerAndCategory();
            if (!Sessions.Any()) return [];
            // return Sessions.Select(S => new SessionViewModel
            // {
            //     Id = S.Id,
            //     Description = S.Description,
            //     StartDate = S.StartAt,
            //     EndDate = S.EndAt,
            //     Capacity = S.Capacity,
            //     AvaliableSlots = S.Capacity - unitOfWork.SessionRepository.GetCountOfBookdSlots(S.Id),
            //     TrainerName = S.TrainerSession.Name,
            //     CategoryName = S.SessionCategory.CategoryName
            // });
            var MappedSessions = mapper.Map<IEnumerable<SessionViewModel>>(Sessions);
            foreach (var session in MappedSessions)
            {
                session.AvaliableSlots = Sessions.First(s => s.Id == session.Id).Capacity - unitOfWork.SessionRepository.GetCountOfBookdSlots(session.Id);
            }
            return MappedSessions;
        }

        public SessionViewModel? GetSessionDetails(int SessionId)
        {
            var Session = unitOfWork.SessionRepository.GetSessionsWithTrainerAndCategory(SessionId);
            if (Session is null) return null;
            var MappedSession = mapper.Map<Session, SessionViewModel>(Session);
            MappedSession.AvaliableSlots = Session.Capacity - unitOfWork.SessionRepository.GetCountOfBookdSlots(Session.Id);
            return MappedSession;
        }

        public UpdateSessionViewModel? GetSessionToUpdate(int SessionId)
        {
            var Session = unitOfWork.SessionRepository.GetById(SessionId);
            if (!IsSessionAvaliableForUpdate(Session)) return null;
            return mapper.Map<UpdateSessionViewModel>(Session);
        }

        public bool UpdateSession(int SessionId, UpdateSessionViewModel updatedSession)
        {
            try
            {
                var Session = unitOfWork.SessionRepository.GetById(SessionId);
                if (!IsSessionAvaliableForUpdate(Session)) return false;
                if (!IsTrainerExists(updatedSession.TrainerId)) return false;
                if (!IsDateTimeValid(updatedSession.StartDate, updatedSession.EndDate)) return false;
                mapper.Map(updatedSession, Session);
                Session!.UpdatedAt = DateTime.Now;
                unitOfWork.SessionRepository.Update(Session);
                return unitOfWork.SaveChanges() > 0;

            }
            catch (System.Exception ex)
            {
                Console.WriteLine($"Updated Session Failed {ex}");
                return false;
            }
        }
        public bool RemoveSession(int SessionId)
        {
            try
            {
                var Session = unitOfWork.SessionRepository.GetById(SessionId);
                if (!IsSessionAvaliableForRemoving(Session)) return false;
                unitOfWork.SessionRepository.Delete(Session!);
                return unitOfWork.SaveChanges() > 0;
            }
            catch (System.Exception ex)
            {
                Console.WriteLine($"Faild To Remove Session {ex}");
                throw;
            }
        }

        #region Helper - Methods
        private bool IsSessionAvaliableForUpdate(Session? session)
        {
            if (session is null) return false;
            if (session.EndAt < DateTime.Now) return false;
            if (session.StartAt <= DateTime.Now) return false;
            var HasActiveBooking = unitOfWork.SessionRepository.GetCountOfBookdSlots(session.Id) > 0;
            if (HasActiveBooking) return false;
            return true;
        }
        private bool IsSessionAvaliableForRemoving(Session? session)
        {

            if (session is null) return false;
            //started and not ended
            if (session.StartAt <= DateTime.Now && session.EndAt > DateTime.Now) return false;
            //upcoming
            if (session.StartAt > DateTime.Now) return false;

            var HasActiveBooking = unitOfWork.SessionRepository.GetCountOfBookdSlots(session.Id) > 0;
            if (HasActiveBooking) return false;
            return true;
        }
        private bool IsTrainerExists(int TrainerId)
        {
            return unitOfWork.GenericRepository<Trainer>().GetById(TrainerId) is not null;
        }

        private bool IsCategoryExists(int CategoryId)
        {
            return unitOfWork.GenericRepository<Category>().GetById(CategoryId) is not null;
        }
        private bool IsDateTimeValid(DateTime StartDate, DateTime EndDate)
        {
            return StartDate < EndDate;
        }

        public IEnumerable<TrainerSessionViewModel> GetAllTrainersForSession()
        {
             var trainers = unitOfWork.GenericRepository<Trainer>().GetAll();
            return mapper.Map<IEnumerable<TrainerSessionViewModel>>(trainers);
        }

        public IEnumerable<CategorySessionViewModel> GetAllCategoriesForCategory()
        {
            var trainers = unitOfWork.GenericRepository<Trainer>().GetAll();
            return mapper.Map<IEnumerable<CategorySessionViewModel>>(trainers);
        }

        #endregion
    }
}

