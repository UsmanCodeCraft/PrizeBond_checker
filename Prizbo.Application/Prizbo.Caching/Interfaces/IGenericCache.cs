using System;
using System.Threading.Tasks;

namespace Prizbo.Caching
{
    public interface IGenericCache<TItem>
    {
        Task<TItem> GetOrCreate(object key, Func<Task<TItem>> createItem);
    }
}