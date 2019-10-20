using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Prizbo.Services;
using Prizbo.WebApp.Models;

namespace Prizbo.WebApp.Controllers
{
    public class HomeController : Controller
    {
        public IPrizeBondDrawResultManager PrizeBondDrawResultManager { get; set; }
        public IPrizeBondManager PrizeBondManager { get; set; }
        public IDenominationManager DenominationManager { get; set; }

        public HomeController(IPrizeBondDrawResultManager prizeBondDrawResultManager,
            IPrizeBondManager prizeBondManager,
            IDenominationManager denominationManager)
        {
            PrizeBondDrawResultManager = prizeBondDrawResultManager;
            PrizeBondManager = prizeBondManager;
            DenominationManager = denominationManager;
        }

        /// <summary>
        /// Landing page
        /// </summary>
        /// <returns>Landing page</returns>
        [ResponseCache(Duration = 999999999, Location = ResponseCacheLocation.Any, NoStore = false)]
        public async Task<IActionResult> Index()
        {
            var lastPrizeBond = await PrizeBondManager.GetLastPrizeBondAsync();
            var lastPrizeBondDenominations = await DenominationManager.GetDominationDraws(lastPrizeBond.DenominationID);

            var data = new IndexPageVM
            {
                LastPrizeBond = lastPrizeBond,
                LastPrizeBondDenominationDraws = lastPrizeBondDenominations
            };

            return View(data);
        }

        /// <summary>
        /// Search Prize Bond
        /// </summary>
        /// <param name="searchPB">Prize Bond Search Data</param>
        /// <returns>Partial View of search result</returns>
        [HttpPost]
        public async Task<PartialViewResult> SearchPrizeBond(SearchPB searchPB)
        {
            var result = await PrizeBondDrawResultManager.SearchPrizeBondAsync(searchPB.DenominationID, searchPB.DrawNumber, searchPB.PrizeBondNumbers);
            return PartialView(result);
        }

        /// <summary>
        /// Get draw records for denominations 
        /// </summary>
        /// <param name="denominationID">Denomination ID</param>
        /// <returns>Partial View of dropdown containing draw records</returns>
        [HttpGet]
        public async Task<PartialViewResult> DenominationDraws([FromQuery] int denominationID)
        {
            var result = await DenominationManager.GetDominationDraws(denominationID);
            return PartialView(result);
        }
    }
}
