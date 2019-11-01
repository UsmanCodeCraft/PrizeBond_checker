using System;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Prizbo.Entities;
using Prizbo.Models;
using Prizbo.Repositories;
using Prizbo.WebApp.Models;

namespace Prizbo.Services
{
    public class PrizeBondManager : ManagerBase<PrizeBondModel, PrizeBond>, IPrizeBondManager
    {
        private readonly IPrizeBondRepository PrizeBondRepository;
        private readonly IDenominationRepository DenominationRepository;
        private readonly IScheduleRepository ScheduleRepository;

        public PrizeBondManager(IPrizeBondRepository repository, IDenominationRepository denominationRepository,
            IScheduleRepository scheduleRepository, IMapper mapper) :base(repository, mapper)
        {
            PrizeBondRepository = repository;
            DenominationRepository = denominationRepository;
            ScheduleRepository = scheduleRepository;
        }

        public async Task<PrizeBond> GetLastPrizeBondAsync()
        {
            return await PrizeBondRepository.GetLastPrizeBondAsync();
        }

        public async Task<IndexPageVM> GetPageLoadDataAsync()
        {
            var lastPrizeBond = await this.GetLastPrizeBondAsync();
            var lastPrizeBondDenominations = await DenominationRepository.GetDominationDraws(lastPrizeBond.DenominationID);
            var schedules = await ScheduleRepository.GetSiblingSchedules();
            var currentDate = DateTime.Now;

            var previousSchedules = schedules.Where(x=>x.Date < currentDate);
            var nextSchedules = schedules.Where(s => s.Date > currentDate);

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