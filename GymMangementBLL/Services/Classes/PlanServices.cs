using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using GymMangementBLL.Services.Interfaces;
using GymMangementBLL.ViewModels.PlanViewModels;
using GymMangementDAL.Entities;
using GymMangementDAL.Repositories.Interfaces;

namespace GymMangementBLL.Services.Classes
{
    public class PlanServices : IPlanServices
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IMapper map;

        public PlanServices(IUnitOfWork unitOfWork, IMapper map)
        {
            this.unitOfWork = unitOfWork;
            this.map = map;
        }
        public IEnumerable<PlanViewModel> GetAllPlans()
        {
            var Plans = unitOfWork.GenericRepository<Plan>().GetAll();
            if (Plans is null || !Plans.Any()) return [];
            var MappedPlans = map.Map<IEnumerable<PlanViewModel>>(Plans);
            return MappedPlans;
        }

        public PlanViewModel? GetPlanById(int id)
        {
            var P = unitOfWork.GenericRepository<Plan>().GetById(id);
            if (P is null) return null;
            var MappedPlan = map.Map<PlanViewModel>(P);
            return MappedPlan;
        }

        public UpdatePlanViewModel? GetPlanToUpdate(int PlanId)
        {
            var P = unitOfWork.GenericRepository<Plan>().GetById(PlanId);
            if (P is null || P.IsActive == false || HasActiveMemberSession(PlanId)) return null;
            var MappedPlan = map.Map<UpdatePlanViewModel>(P);
            return MappedPlan;
        }

        public bool UpdatePlan(int PlanId, UpdatePlanViewModel updatedPlan)
        {
            var Plan = unitOfWork.GenericRepository<Plan>().GetById(PlanId);
            if (Plan is null || HasActiveMemberSession(PlanId)) return false;
            try
            {
                var MappedPlan = map.Map(updatedPlan, Plan);
                unitOfWork.GenericRepository<Plan>().Update(MappedPlan);
                return unitOfWork.SaveChanges() > 0;
            }
            catch (System.Exception)
            {
                return false;
            }
        }
        //Soft Delete
        public bool ToogleStatus(int PlanId)
        {
            var Repo = unitOfWork.GenericRepository<Plan>();
            var Plan = Repo.GetById(PlanId);
            if (Plan is null || HasActiveMemberSession(PlanId)) return false;
            Plan.IsActive = !Plan.IsActive;
            Plan.UpdatedAt = DateTime.Now;
            try
            {
                Repo.Update(Plan);
                return unitOfWork.SaveChanges() > 0;
            }
            catch (System.Exception)
            {

                return false;
            }
        }

        #region Helper Methods
        private bool HasActiveMemberSession(int PlanId)
        {
            var ActiveMemberShip = unitOfWork.GenericRepository<Membership>().GetAll(M => M.PlanId == PlanId && M.Status == "Active").Any();
            return ActiveMemberShip;
        }

        #endregion
    }
}