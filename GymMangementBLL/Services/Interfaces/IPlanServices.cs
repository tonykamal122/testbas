using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GymMangementBLL.ViewModels.PlanViewModels;
using GymMangementDAL.Entities;

namespace GymMangementBLL.Services.Interfaces
{
    public interface IPlanServices
    {
        IEnumerable<PlanViewModel> GetAllPlans();
        PlanViewModel? GetPlanById(int id);
        UpdatePlanViewModel? GetPlanToUpdate(int PlanId);
        bool UpdatePlan(int PlanId, UpdatePlanViewModel updatedPlan);
        bool ToogleStatus(int PlanId);
    }
}