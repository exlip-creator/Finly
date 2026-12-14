using Finly.Dtos;

namespace Finly.Services
{
    public interface IService<TCreate, TRead, TUpdate, TId, TQuery>
        where TCreate : class
        where TRead : class
        where TId : struct
        where TQuery : QueryList
    {
        Task<ICollection<TRead>> GetAllAsync();
        Task<TRead> GetByIdAsync(TId id);
        Task<CreateResult<TRead>> CreateAsync(TCreate request);
        Task<TRead> UpdateAsync(TId id, TUpdate request);
        Task<bool> DeleteAsync(TId id);
    }
}