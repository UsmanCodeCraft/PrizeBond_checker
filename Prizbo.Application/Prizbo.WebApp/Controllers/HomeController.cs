using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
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
            IPrizeBondManager prizeBondManager, IDenominationManager denominationManager)
        {
            PrizeBondDrawResultManager = prizeBondDrawResultManager;
            PrizeBondManager = prizeBondManager;
            DenominationManager = denominationManager;
        }

        /// <summary>
        /// Landing page
        /// </summary>
        /// <returns>Landing page</returns>
        [ResponseCache(Duration = 86400, Location = ResponseCacheLocation.Any, NoStore = false, VaryByHeader = "User-Agent")]
        public async Task<IActionResult> Index() =>
            View(await PrizeBondManager.GetPageLoadDataAsync());

        /// <summary>
        /// Search Prize Bond
        /// </summary>
        /// <param name="searchPB">Prize Bond Search Data</param>
        /// <returns>Partial View of search result</returns>
        [HttpPost]
        public async Task<PartialViewResult> SearchPrizeBond(SearchPB searchPB)
        {
            var data = await PrizeBondDrawResultManager.SearchPrizeBondAsync(searchPB.DenominationID, searchPB.DrawNumber, searchPB.PrizeBondNumbers);
            ViewBag.SearchAdditionalResult = JsonConvert.SerializeObject(data.SearchDonminationDrawRecords);
            return PartialView(data.SearchDataResult);
        }

        /// <summary>
        /// Get draw records for denominations 
        /// </summary>
        /// <param name="denominationID">Denomination ID</param>
        /// <returns>Partial View of drop down containing draw records</returns>
        [HttpGet]
        [ResponseCache(Duration = 86400, Location = ResponseCacheLocation.Any, NoStore = false)]
        public async Task<PartialViewResult> DenominationDraws([FromQuery] int denominationID) => 
            PartialView(await DenominationManager.GetDominationDrawsAsync(denominationID));        
    }
}
