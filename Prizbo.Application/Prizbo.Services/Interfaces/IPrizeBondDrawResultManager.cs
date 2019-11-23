using Prizbo.Common.Enumerations;
using Prizbo.Entities;
using Prizbo.Models;
using Prizbo.Models.ViewModels;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Prizbo.Services
{
    public interface IPrizeBondDrawResultManager : IManager<PrizeBondDrawResultModel>
    {
        Task<PrizeBondMultiple> SearchPrizeBondAsync(int denominationID, int drawNumber, IEnumerable<string> prizeBondNumbers);
        Task<IEnumerable<PrizeBondResult>> GetPrizeBondAsync(int denominationID, int drawNumber);
    }
}