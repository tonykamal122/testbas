using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GymMangementBLL.Services.Interfaces;
using GymMangementBLL.ViewModels.MemberViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace GymMangementSystemPL.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberServices memberServices;

        public MemberController(IMemberServices memberServices)
        {
            this.memberServices = memberServices;
        }
        #region Get All Members
        public ActionResult Index()
        {
            var members = memberServices.GetAllMembers();
            return View(members);
        }
        #endregion

        #region Get Member Data
        public ActionResult MemberDetails(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Id Must but not less or equal to 0";
                return RedirectToAction(nameof(MemberController.Index));
            }
            var Member = memberServices.GetMemberDetails(id);
            if (Member is null)
            {
                TempData["ErrorMessage"] = "Member Not Found";

                return RedirectToAction(nameof(MemberController.Index));
            }
            else return View(Member);
        }
        #endregion

        #region Get HealthRecord Data
        public ActionResult HealthRecordDetails(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Id Must but not less or equal to 0";
                return RedirectToAction(nameof(MemberController.Index));
            }
            var HealthRecord = memberServices.GeMembertHealthRecordDetails(id);
            if (HealthRecord is null)
            {
                TempData["ErrorMessage"] = "HealthRecord Not Found";
                TempData["ErrorMessage"] = "HealthRecord Not Found";
                return RedirectToAction(nameof(Index));
            }
            else return View(HealthRecord);
        }
        #endregion
        #region Create Member
        [HttpGet]
        public ActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public ActionResult CreateMember(CreateMemberViewModel CreatedMember)
        {
            if (!ModelState.IsValid)
            {
                ModelState.AddModelError("DataInvalid", "Check Data And Missing Fields");
                return View(nameof(Create), CreatedMember);
            }
            bool Result = memberServices.CreateMember(CreatedMember);
            if (Result)
            {
                TempData["SuccessMessage"] = "Member Created Successfully";
            }
            else
            {
                TempData["ErrorMessage"] = "Member Created Failed , Check Phone and Email";
            }
            return RedirectToAction(nameof(Index));
        }
        #endregion
        #region Edit Member
        public ActionResult MemberEdit(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Id Must but not less or equal to 0";
                return RedirectToAction(nameof(MemberController.Index));
            }
            var Member = memberServices.GetMemberToUpdate(id);
            if (Member is null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(Member);
        }
        [HttpPost]
        public ActionResult MemberEdit([FromRoute] int id, MemberToUpdateViewModel memberToUpdate)
        {
            if (!ModelState.IsValid) return View(memberToUpdate);
            var Result = memberServices.MemberUpdateDetails(memberToUpdate, id);
            if (Result)
            {
                TempData["SuccessMessage"] = "Member Updated Successfully";
            }
            else
            {
                TempData["ErrorMessage"] = "Member Updated Failed";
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
                return RedirectToAction(nameof(MemberController.Index));
            }
            var Member = memberServices.GetMemberToUpdate(id);
            if (Member is null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction(nameof(Index));
            }
            ViewBag.MemberId = id;
            ViewBag.MemberName = Member.Name;
            return View();
        }
        [HttpPost]
        public ActionResult DeleteConfirmed([FromForm] int id)
        {
            var Result = memberServices.RemoveMemberDeatils(id);
            if (Result)
                TempData["SuccessMessage"] = "Member Deleted Successfully";
            else TempData["ErrorMessage"] = "Can't Delete The Member";
            return RedirectToAction(nameof(Index));
        }
        #endregion
    }
}