using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Prizbo.Entities;
using Prizbo.Models;
using Prizbo.Models.ViewModels;
using Prizbo.Repositories;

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

        public async Task<PrizeBondMultiple> SearchPrizeBondAsync(int denominationID, int drawNumber, IEnumerable<string> prizeBondNumbers)
        {
            var prizeBondResults = await PrizeBondDrawResultRepository.SearchPrizeBondAsync(denominationID, drawNumber, prizeBondNumbers);
            //var prizeBond = (await PrizeBondRepository.FindAsync(d => d.DenominationID == denominationID && d.DrawNumber == drawNumber, null, null, null, s => s.City, s => s.Denomination)).Items.FirstOrDefault();
            //var prizeBondDrawResults = (await PrizeBondDrawResultRepository.FindAsync(d => d.PrizeBondID == prizeBond.Id)).Items;
            //var results = new List<PrizeBondDrawResultsModel>();

            //foreach (var pbData in prizeBondDrawResults)
            //{
            //    results.Add(new PrizeBondDrawResultsModel()
            //    {
            //        PrizeBondNumber = pbData.PrizeBondNumber,
            //        RewardType = pbData.RewardType,
            //        RewardAmount = pbData.RewardType == 1 ? prizeBond.Denomination.FirstPrize : pbData.RewardType == 2 ? prizeBond.Denomination.SecondPrize : prizeBond.Denomination.ThirdPrize

            //    });
            //}

            //var data = new PrizeBondResult()
            //{
            //    DenominationID = prizeBond.DenominationID,
            //    DrawDate = prizeBond.DrawDate,
            //    DrawLocation = prizeBond.City.Name,
            //    DrawNumber = prizeBond.DrawNumber,
            //    PrizeBondDrawResultModels = results
            //};

            return prizeBondResults;
        }
    }
}