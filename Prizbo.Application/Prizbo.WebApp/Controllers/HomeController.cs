using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Prizbo.Common;
using Prizbo.Services;
using Prizbo.WebApp.Models;

namespace Prizbo.WebApp.Controllers
{
    public class HomeController : Controller
    {
        public IPrizeBondDrawResultManager PrizeBondDrawResultManager { get; set; }
        public IDenominationManager DenominationManager { get; set; }

        public HomeController(IPrizeBondDrawResultManager prizeBondDrawResultManager,
            IDenominationManager denominationManager)
        {
            PrizeBondDrawResultManager = prizeBondDrawResultManager;
            DenominationManager = denominationManager;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<PartialViewResult> SearchPrizeBond(int denominationID, int drawNumber, IEnumerable<int> prizeBondNumbers)
        {
            var result = await PrizeBondDrawResultManager.SearchPrizeBondAsync(denominationID, drawNumber, prizeBondNumbers);
            return PartialView(result);
        }

        [HttpGet]
        public async Task<JsonResult> DominationDraws(int denominationID)
        {
            var result = await DenominationManager.GetDominationDraws(denominationID);
            return Json(result);
        }

        //public IActionResult Privacy()
        //{
        //    return View();
        //}

        //[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        //public IActionResult Error()
        //{
        //    return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        //}
    }
}
