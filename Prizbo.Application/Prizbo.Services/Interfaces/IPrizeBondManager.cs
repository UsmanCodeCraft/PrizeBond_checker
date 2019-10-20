using Prizbo.Entities;
using Prizbo.Models;
using System.Threading.Tasks;

namespace Prizbo.Services
{
    public interface IPrizeBondManager : IManager<PrizeBondModel>
    {
        Task<PrizeBond> GetLastPrizeBondAsync();
    }
}