using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Fundo.Applications.Domain.Services
{
    public interface IService<M>
    {
        List<M> GetAll();
        List<M> FindBy(Expression<Func<M, bool>> predicate);
        Task<List<M>> GetAllAsync(params Expression<Func<M, Object>>[]? expand);
        Task<List<M>> FindByAsync(Expression<Func<M, bool>> predicate, params Expression<Func<M, Object>>[]? expand);
        Task<M?> GetByIdAsync(int id);
        M Create(M entity);
        Task<M> CreateAsync(M entity);
        List<M> CreateRange(List<M> entities);
        void Update(M entity);
        Task<int> UpdateAsync(M entity);
        void Delete(M entity);
        Task<int> DeleteAsync(M entity);
        void DeleteRange(List<M> entities);
        Task<int> DeleteRangeAsync(List<M> entities);
        M? FirstOrDefault(Expression<Func<M, bool>> predicate, params Expression<Func<M, Object>>[]? expand);
        Task<M?> FirstOrDefaultAsync(Expression<Func<M, bool>> predicate, params Expression<Func<M, Object>>[]? expand);
    }
}
