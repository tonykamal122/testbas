using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using GymMangementBLL.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace GymMangementSystemPL.Controllers
{
    public class HomeController : Controller
    {
        private readonly IAnalyticsServices analyticsServices;

        public HomeController(IAnalyticsServices analyticsServices)
        {
            this.analyticsServices = analyticsServices;
        }

        public ActionResult Index(int id)
        {
            var Data = analyticsServices.GetAnalyticsData();
            // return View(); //return default view for this action method
            // return View(); //return default view with passing model to it
            // return View("Hamda); //return specific view for this action method
            // return View("Index", Data); //return specific view with passing model to it

            //we will use the second one
            return View(Data);
        }

    }
}