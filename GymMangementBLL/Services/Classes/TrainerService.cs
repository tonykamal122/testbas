using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using GymMangementBLL.Services.Interfaces;
using GymMangementBLL.ViewModels.TrainerViewModels;
using GymMangementDAL.Entities;
using GymMangementDAL.Entities.Enums;
using GymMangementDAL.Repositories.Interfaces;
using Microsoft.IdentityModel.Tokens;

namespace GymMangementBLL.Services.Classes
{
    public class TrainerService : ITraincerService
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IMapper mapper;

        public TrainerService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            this.unitOfWork = unitOfWork;
            this.mapper = mapper;
        }

        public bool CreateTrainer(CreateTrainerViewModel createdTrainer)
        {
            try
            {
                if (IsEmailExists(createdTrainer.Email) || IsPhoneExists(createdTrainer.Phone))
                    return false;

                var trainer = mapper.Map<Trainer>(createdTrainer);

                unitOfWork.GenericRepository<Trainer>().Add(trainer);
                return unitOfWork.SaveChanges() > 0;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public IEnumerable<TrainerViewModel> GetAllTrainers()
        {
            var Trainers = unitOfWork.GenericRepository<Trainer>().GetAll();
            if (Trainers is null || !Trainers.Any()) return [];
            var MappedTrainers = mapper.Map<IEnumerable<TrainerViewModel>>(Trainers);
            return MappedTrainers;
        }

        public TrainerDetailsViewModel? GetTrainerDetails(int TrainerId)
        {
            var Repo = unitOfWork.GenericRepository<Trainer>();
            var Trainer = Repo.GetById(TrainerId);
            if (Trainer is null) return null;
            var MappedTrainer = mapper.Map<TrainerDetailsViewModel>(Trainer);
            return MappedTrainer;
        }

        public TrainerToUpdateViewModel? GetTrainerToUpdate(int TrainerId)
        {
            var Repo = unitOfWork.GenericRepository<Trainer>();
            var Trainer = Repo.GetById(TrainerId);
            if (Trainer is null) return null;
            var MappedTrainer = mapper.Map<TrainerToUpdateViewModel>(Trainer);
            return MappedTrainer;
        }

        public bool RemoveTrainer(int TrainerId)
        {
            var Repo = unitOfWork.GenericRepository<Trainer>();
            var Trainer = Repo.GetById(TrainerId);
            if (Trainer is null) return false;
            var HasActiveTrainerSession = unitOfWork.GenericRepository<Session>().GetAll(X => X.TrainerId == TrainerId && X.StartAt > DateTime.Now).Any();
            if (HasActiveTrainerSession) return false;
            try
            {
                Repo.Delete(Trainer);
                return unitOfWork.SaveChanges() > 0;
            }
            catch
            {
                return false;
            }
        }

        public bool UpdateTrainer(int TrainerId, TrainerToUpdateViewModel updatedTrainer)
        {
            try
            {
                if (IsEmailExists(updatedTrainer.Email) || IsPhoneExists(updatedTrainer.Phone))
                    return false;

                var trainerToUpdate = unitOfWork.GenericRepository<Trainer>().GetById(TrainerId);
                if (trainerToUpdate is null)
                    return false;

                mapper.Map(updatedTrainer, trainerToUpdate);

                unitOfWork.GenericRepository<Trainer>().Update(trainerToUpdate);
                return unitOfWork.SaveChanges() > 0;
            }
            catch (System.Exception)
            {
                return false;
            }
        }

        #region HelperMethods
        bool IsEmailExists(string email) => unitOfWork.GenericRepository<Trainer>().GetAll(T => T.Email == email).Any();
        bool IsPhoneExists(string phone) => unitOfWork.GenericRepository<Trainer>().GetAll(T => T.Phone == phone).Any();
        #endregion
    }
}