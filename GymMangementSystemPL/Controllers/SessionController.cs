using GymManagementSystemBLL.ViewModels.SessionViewModels;
using GymMangementBLL.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagementPL.Controllers
{
    public class SessionController : Controller
    {
        private readonly ISessionServices sessionServies;

        public SessionController(ISessionServices sessionServies)
        {
            this.sessionServies = sessionServies;
        }
        public IActionResult Index()
        {
            var sessions = sessionServies.GetAllSession();
            return View(sessions);
        }

        public ActionResult Details(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Invalid Session Id";
                return RedirectToAction(actionName: nameof(Index));
            }
            var session = sessionServies.GetSessionDetails(id);
            if (session is null)
            {
                TempData["ErrorMessage"] = "Session Not Found";
                return RedirectToAction(actionName: nameof(Index));
            }
            return View(session);
        }

        public ActionResult Create()
        {
            LoadDropdownForCategories();
            LoadDropdownForTrainers();
            return View();

        }
        [HttpPost]

        public ActionResult Create(CreateSessionViewModel createseeesion)
        {
            if (!ModelState.IsValid)
            {

                LoadDropdownForCategories();
                LoadDropdownForTrainers();
                return View(createseeesion);

            }
            bool isCreated = sessionServies.CreateSession(createseeesion);
            if (isCreated)
            {

                TempData["SuccessMessage"] = "Session Created Successfully";
                return RedirectToAction(actionName: nameof(Index));
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to Create Session";
                LoadDropdownForCategories();
                LoadDropdownForTrainers();
                return View(createseeesion);

            }
        }
        public ActionResult Edit(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Invalid Session Id";
                return RedirectToAction(actionName: nameof(Index));
            }

            var session = sessionServies.GetSessionToUpdate(id);
            if (session is null)
            {

                TempData["ErrorMessage"] = "Session Not Found Or You Can't Update It";
                return RedirectToAction(actionName: nameof(Index));
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]

        public ActionResult Edit([FromRoute] int id, UpdateSessionViewModel UpdatedSession)
        {

            if (!ModelState.IsValid)
            {
                LoadDropdownForTrainers();
                return View(model: UpdatedSession);
            }

            var result = sessionServies.UpdateSession(id, UpdatedSession);

            if (result)
            {
                TempData["SuccessMessage"] = "Session Updated";
            }
            else
            {
                TempData["ErrorMessage"] = "Session Failed To updated";
            }


            return RedirectToAction(actionName: nameof(Index));
        }

        public ActionResult Delete(int id)
        {

            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Invalid Session Id";
                return RedirectToAction(actionName: nameof(Index));
            }
            var session = sessionServies.GetSessionDetails(id);


            if (session is null)
            {
                TempData["ErrorMessage"] = "Session Not Found";
                return RedirectToAction(actionName: nameof(Index));
            }
            ViewBag.SessionId = session.Id;
            return View();
        }
        [HttpPost]
        public ActionResult DeleteConfirmed(int id)
        {

            var result = sessionServies.RemoveSession(id);

            if (result)
            {
                TempData["SuccessMessage"] = "Session Deleted";
            }
            else
            {
                TempData["ErrorMessage"] = "Session Can not Be Deleted";
            }

            return RedirectToAction(actionName: nameof(Index));
        }

        #region HelperMethods

        private void LoadDropdownForTrainers()
        {


            var trainers = sessionServies.GetAllSession();
            ViewBag.trainers = new SelectList(trainers, "Id", "Name");


        }

        private void LoadDropdownForCategories()
        {
            var categories = sessionServies.GetAllCategoriesForCategory();
            ViewBag.categories = new SelectList(categories, "Id", "Name");
        }
        #endregion
    }
}
