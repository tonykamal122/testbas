using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using GymMangementBLL.Services.Interfaces;
using GymMangementBLL.ViewModels.PlanViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace GymMangementSystemPL.Controllers
{

    public class PlanController : Controller
    {
        private readonly IPlanServices planServices;

        public PlanController(IPlanServices planServices)
        {
            this.planServices = planServices;
        }

        #region Get All PLans
        public ActionResult Index()
        {
            var Plans = planServices.GetAllPlans();
            return View(Plans);
        }
        #endregion
        #region Show Details
        public ActionResult PlanDetails(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Invalid Id";
                return RedirectToAction(nameof(Index));
            }

            var Plan = planServices.GetPlanById(id);
            if (Plan == null)
            {
                TempData["ErrorMessage"] = "Plan Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(Plan);
        }

        #endregion
        #region Edit Details
        public ActionResult Edit(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Invalid Id";
                return RedirectToAction(nameof(Index));
            }

            var Plan = planServices.GetPlanToUpdate(id);
            if (Plan is null)
            {
                TempData["ErrorMessage"] = "Plan Can't Be Updated";
                return RedirectToAction(nameof(Index));
            }
            return View(Plan);
        }
        [HttpPost]
        public ActionResult Edit([FromRoute] int id, UpdatePlanViewModel updatedPlan)
        {
            if (!ModelState.IsValid)
            {
                ModelState.AddModelError("DataInvalid", "Check Data Validation");
                return View(nameof(Edit), updatedPlan);
            }

            bool Result = planServices.UpdatePlan(id, updatedPlan);
            if (Result)
            {
                TempData["SuccessMessage"] = "Plan Updated Successfully";
            }
            else
            {
                TempData["ErrorMessage"] = "Plan Update Failed, Please Try Again";
            }
            return RedirectToAction(nameof(Index));
        }
        #endregion
        #region  Toggle Status
        [HttpPost]
        public ActionResult Activate(int id)
        {
            var Result = planServices.ToogleStatus(id);
            if (Result)
            {
                TempData["SuccessMessage"] = "Plan Status Toggled Successfully";
            }
            else
            {
                TempData["ErrorMessage"] = "Plan Status Toggle Failed, Please Try Again";
            }
            return RedirectToAction(nameof(Index));
        }
        #endregion
    }
}