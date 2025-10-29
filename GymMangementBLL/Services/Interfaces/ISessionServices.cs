using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GymManagementSystemBLL.ViewModels.SessionViewModels;
using GymMangementBLL.ViewModels.SessionViewModels;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;

namespace GymMangementBLL.Services.Interfaces
{
    public interface ISessionServices
    {
        IEnumerable<SessionViewModel> GetAllSession();
        SessionViewModel? GetSessionDetails(int SessionId);
        bool CreateSession(CreateSessionViewModel newSession);

        UpdateSessionViewModel? GetSessionToUpdate(int SessionId);
        bool UpdateSession(int SessionId, UpdateSessionViewModel updatedSession);

        bool RemoveSession(int SessionId);
         IEnumerable<TrainerSessionViewModel> GetAllTrainersForSession();
        IEnumerable<CategorySessionViewModel> GetAllCategoriesForCategory();
    }
}