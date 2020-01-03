using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;

using Prizbo.Common;
using Prizbo.Entities;
using Prizbo.Models;
using Prizbo.Models.ViewModels;
using Prizbo.Repositories;

using static Prizbo.Common.Common;

namespace Prizbo.Services
{
    public class PrizeBondDrawResultManager : ManagerBase<PrizeBondDrawResultModel, PrizeBondDrawResult>, IPrizeBondDrawResultManager
    {
        private readonly IPrizeBondDrawResultRepository PrizeBondDrawResultRepository;
        private readonly IPrizeBondRepository PrizeBondRepository;

        public PrizeBondDrawResultManager(IPrizeBondDrawResultRepository repository,
            IPrizeBondRepository prizeBondRepository, IMapper mapper) : base(repository, mapper)
        {
            PrizeBondDrawResultRepository = repository;
            PrizeBondRepository = prizeBondRepository;
        }

        public async Task<IEnumerable<PrizeBondResult>> GetPrizeBondAsync(int denominationID, int drawNumber)
        {
            var result = await PrizeBondRepository.FindAsync(s => s.DenominationID == denominationID && s.DrawNumber == drawNumber, null, null, null, s => s.DrawResults, s => s.City, s => s.Denomination);
            var prizebond = result.Items.FirstOrDefault();
            var formattedResult = new List<PrizeBondResult>();

            foreach (var data in result.Items.FirstOrDefault().DrawResults)
            {
                var pbResult = new PrizeBondResult
                {
                    DrawDate = prizebond.DrawDate,
                    DrawLocation = prizebond.City.Name,
                    DrawNumber = prizebond.DrawNumber,
                    PrizeBondNumber = data.PrizeBondNumber,
                    PrizeBondPosition = data.RewardType,
                    PrizeBondRewardAmount = (data.RewardType == 1) ? prizebond.Denomination.FirstPrize : (data.RewardType == 2) ? prizebond.Denomination.SecondPrize : prizebond.Denomination.ThirdPrize
                };

                pbResult.PrizeBondPositionFormatted = pbResult.PrizeBondPosition.OrdinalToString();
                pbResult.DrawDateFormatted = pbResult.DrawDate.ToString(DEFAULT_DATE_FORMAT);
                pbResult.PrizeBondRewardAmountFormatted = pbResult.PrizeBondRewardAmount.ToString("C", new CultureInfo(DEFAULT_CURRENCY_CULTURE));
                formattedResult.Add(pbResult);
            }

            return formattedResult;
        }        

        public async Task<PrizeBondMultiple> SearchPrizeBondAsync(int denominationID, int drawNumber, IEnumerable<string> prizeBondNumbers) =>
            await PrizeBondDrawResultRepository.SearchPrizeBondAsync(denominationID, drawNumber, prizeBondNumbers.Where(s => !string.IsNullOrEmpty(s)));
    }
}