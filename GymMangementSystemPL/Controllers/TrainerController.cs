using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GymMangementBLL.Services.Interfaces;
using GymMangementBLL.ViewModels.TrainerViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace GymMangementSystemPL.Controllers
{
    public class TrainerController : Controller
    {
        private readonly ITraincerService traincerService;

        public TrainerController(ITraincerService traincerService)
        {
            this.traincerService = traincerService;
        }
        #region Get All Trainers
        public ActionResult Index()
        {
            return View(traincerService.GetAllTrainers());
        }
        #endregion
        #region Add Trainer
        public ActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Create(CreateTrainerViewModel CreatedTrainer)
        {
            if (!ModelState.IsValid)
            {
                ModelState.AddModelError("DataInvalid", "Check Data And Missing Fields");
                return View(nameof(Create), CreatedTrainer);
            }
            bool Result = traincerService.CreateTrainer(CreatedTrainer);
            if (Result)
            {
                TempData["SuccessMessage"] = "trainer  Created Successfully";
            }
            else
            {
                TempData["ErrorMessage"] = "trainer  Created Failed , Check Phone and Email";
            }
            return RedirectToAction(nameof(Index));
        }
        #endregion
        #region GetTrainerData
        public ActionResult TrainerDetails(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Id Must but not less or equal to 0";
                return RedirectToAction(nameof(TrainerController.Index));
            }
            var trainer = traincerService.GetTrainerDetails(id);
            if (trainer is null)
            {
                TempData["ErrorMessage"] = "trainer  Not Found";

                return RedirectToAction(nameof(TrainerController.Index));
            }
            else return View(trainer);
        }
        #endregion

        #region Edit Trainer
        public ActionResult TrainerEdit(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Id Must but not less or equal to 0";
                return RedirectToAction(nameof(TrainerController.Index));
            }
            var Trainer = traincerService.GetTrainerToUpdate(id);
            if (Trainer is null)
            {
                TempData["ErrorMessage"] = "Trainer Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(Trainer);
        }
        [HttpPost]
        public ActionResult TrainerEdit([FromRoute] int id, TrainerToUpdateViewModel TrainerToUpdate)
        {
            if (!ModelState.IsValid) return View(TrainerToUpdate);
            var Result = traincerService.UpdateTrainer(id, TrainerToUpdate);
            if (Result)
            {
                TempData["SuccessMessage"] = "Trainer Updated Successfully";
            }
            else
            {
                TempData["ErrorMessage"] = "Trainer Updated Failed";
            }
            return RedirectToAction(nameof(Index));
        }
        #endregion
        #region Delete
        public ActionResult Delete(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Id Must but not less or equal to 0";
                return RedirectToAction(nameof(TrainerController.Index));
            }
            var Trainer = traincerService.GetTrainerToUpdate(id);
            if (Trainer is null)
            {
                TempData["ErrorMessage"] = "Trainer Not Found";
                return RedirectToAction(nameof(Index));
            }
            ViewBag.TrainerId = id;
            ViewBag.TrainerName = Trainer.Name;
            return View();
        }
        [HttpPost]
        public ActionResult DeleteConfirmed([FromForm] int id)
        {
            var Result = traincerService.RemoveTrainer(id);
            if (Result)
                TempData["SuccessMessage"] = "Trainer Deleted Successfully";
            else TempData["ErrorMessage"] = "Can't Delete The Trainer";
            return RedirectToAction(nameof(Index));
        }
        #endregion
    }

}