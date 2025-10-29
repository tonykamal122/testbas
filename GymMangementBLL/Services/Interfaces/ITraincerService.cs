using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GymMangementBLL.ViewModels.TrainerViewModels;

namespace GymMangementBLL.Services.Interfaces
{
    public interface ITraincerService
    {
        //Get All Members
        IEnumerable<TrainerViewModel> GetAllTrainers();
        //hadelo el model el haydef feha we a7fzha fel db as a trainer
        bool CreateTrainer(CreateTrainerViewModel createdTrainer);
        //get trainer we ha3rdo 3la asas details trainerview model
        TrainerDetailsViewModel? GetTrainerDetails(int TrainerId);
        //hadel el data men el trainer el yad2r y3adlha wa a3rdha 
        TrainerToUpdateViewModel? GetTrainerToUpdate(int TrainerId);
        //hakhoud el data el gdedea law updated men el trainertoupdate we a7otha fe trainer gdeed
        bool UpdateTrainer(int TrainerId, TrainerToUpdateViewModel updatedTrainer);
        //remove by id sahla
        bool RemoveTrainer(int TrainerId);
    }
}