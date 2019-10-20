using Prizbo.Common.Enumerations;
using Prizbo.Entities;
using Prizbo.Models;
using Prizbo.Models.ViewModels;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Prizbo.Services
{
    public interface IPrizeBondDrawResultManager : IManager<PrizeBondDrawResultModel>
    {
        Task<IEnumerable<PrizeBondResult>> SearchPrizeBondAsync(int denominationID, int drawNumber, IEnumerable<string> prizeBondNumbers);
    }
}