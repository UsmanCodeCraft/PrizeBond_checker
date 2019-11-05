using System;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.Extensions.Caching.Memory;
using Prizbo.Entities;
using Prizbo.Models;
using Prizbo.Repositories;
using Prizbo.WebApp.Models;
using Prizbo.Caching;
using Prizbo.Common.Cache;
using System.Collections.Generic;

namespace Prizbo.Services
{
    public class PrizeBondManager : ManagerBase<PrizeBondModel, PrizeBond>, IPrizeBondManager
    {
        private readonly IPrizeBondRepository PrizeBondRepository;
        private readonly IDenominationRepository DenominationRepository;
        private readonly IScheduleRepository ScheduleRepository;
        private readonly IMemoryCache MemoryCache;
        private readonly IPrizeBondCache PrizeBondCache;
        private readonly IPrizeBondEnumerableCache PrizeBondEnumerableCache;
        private readonly IScheduleEnumerableCache ScheduleEnumerableCache;

        public PrizeBondManager(IPrizeBondRepository repository, IDenominationRepository denominationRepository,
            IScheduleRepository scheduleRepository, IMemoryCache memoryCache, IPrizeBondCache prizeBondCache,
            IPrizeBondEnumerableCache prizeBondEnumerableCache, IScheduleEnumerableCache scheduleEnumerableCache, IMapper mapper) :base(repository, mapper)
        {
            PrizeBondRepository = repository;
            DenominationRepository = denominationRepository;
            ScheduleRepository = scheduleRepository;
            PrizeBondEnumerableCache = prizeBondEnumerableCache;
            PrizeBondCache = prizeBondCache;
            MemoryCache = memoryCache;
            ScheduleEnumerableCache = scheduleEnumerableCache;
        }

        public async Task<PrizeBond> GetLastPrizeBondAsync()
        {
            return await PrizeBondRepository.GetLastPrizeBondAsync();
        }

        public async Task<IndexPageVM> GetPageLoadDataAsync()
        {
            var lastPrizeBond = await PrizeBondCache.GetOrCreate(CacheKeys.GetLastPrizeBondKey, async () => await this.GetLastPrizeBondAsync());

            var dominationDrawKey = string.Format(CacheKeys.GetDominationDrawKey, lastPrizeBond.DenominationID);
            var lastPrizeBondDenominations = await PrizeBondEnumerableCache.GetOrCreate(dominationDrawKey, async () => await DenominationRepository.GetDominationDrawsAsync(lastPrizeBond.DenominationID));            
            var schedules = await ScheduleEnumerableCache.GetOrCreate(CacheKeys.GetSiblingScheduleKey, async () => await ScheduleRepository.GetSiblingSchedulesAsync());
            var currentDate = DateTime.Now;

            var previousSchedules = schedules.Where(x=>x.Date < currentDate).ToList();
            var nextSchedules = schedules.Where(s => s.Date > currentDate).ToList();

            return new IndexPageVM
            {
                LastPrizeBond = lastPrizeBond,
                LastPrizeBondDenominationDraws = lastPrizeBondDenominations,
                NextSchedules = nextSchedules,
                PreviousSchedules = previousSchedules,
                LastScheduled = previousSchedules.OrderByDescending(s => s.Date).FirstOrDefault(),
                NextScheduled = previousSchedules.OrderBy(s => s.Date).FirstOrDefault()
            };
        }
    }
}