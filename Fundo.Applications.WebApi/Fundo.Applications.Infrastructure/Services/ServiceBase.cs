using Fundo.Applications.Domain.Services;
using Fundo.Applications.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Fundo.Applications.Infrastructure.Services
{
    public class ServiceBase<M> : IService<M> where M : class
    {
        protected readonly ApplicationDbContext _dbContext;
        public ServiceBase(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public List<M> GetAll()
        {
            return _dbContext.Set<M>().ToList();
        }

        public List<M> FindBy(Expression<Func<M, bool>> predicate)
        {
            return _dbContext.Set<M>().Where(predicate).ToList();
        }


        public async Task<List<M>> GetAllAsync(params Expression<Func<M, Object>>[]? expand)
        {
            var query = _dbContext.Set<M>().AsQueryable<M>();
            query = ExpandEntity(query, expand);
            return await query.ToListAsync();
        }

        public async Task<List<M>> FindByAsync(Expression<Func<M, bool>> predicate, params Expression<Func<M, Object>>[]? expand)
        {
            var query = _dbContext.Set<M>().Where(predicate);
            query = ExpandEntity(query, expand);
            return await query.ToListAsync();
        }


        public async Task<M?> GetByIdAsync(int id)
        {
            return await _dbContext.Set<M>().FindAsync(id);
        }

        public M? FirstOrDefault(Expression<Func<M, bool>> predicate, params Expression<Func<M, Object>>[]? expand)
        {
            var query = _dbContext.Set<M>().Where(predicate);
            query = ExpandEntity(query, expand);
            return query.FirstOrDefault();
        }

        public async Task<M?> FirstOrDefaultAsync(Expression<Func<M, bool>> predicate, params Expression<Func<M, Object>>[]? expand)
        {
            var query = _dbContext.Set<M>().Where(predicate);
            query = ExpandEntity(query, expand);
            return await query.FirstOrDefaultAsync();
        }


        public M Create(M entity)
        {
            ArgumentNullException.ThrowIfNull(entity);

            _dbContext.Set<M>().Add(entity);
            _dbContext.SaveChanges();
            return entity;
        }

        public async Task<M> CreateAsync(M entity)
        {
            ArgumentNullException.ThrowIfNull(entity);

            await _dbContext.Set<M>().AddAsync(entity);
            await _dbContext.SaveChangesAsync();

            return entity;
        }

        public List<M> CreateRange(List<M> entities)
        {
            ArgumentNullException.ThrowIfNull(entities);

            _dbContext.Set<M>().AddRange(entities);
            _dbContext.SaveChanges();
            return entities;
        }
        public void Update(M entity)
        {
            ArgumentNullException.ThrowIfNull(entity);

            _dbContext.Set<M>().Update(entity);
            _dbContext.SaveChanges();
        }

        public async Task<int> UpdateAsync(M entity)
        {
            ArgumentNullException.ThrowIfNull(entity);
            _dbContext.Set<M>().Update(entity);
            return await _dbContext.SaveChangesAsync();
        }

        public virtual void Delete(M entity)
        {
            ArgumentNullException.ThrowIfNull(entity);

            _dbContext.Set<M>().Remove(entity);
            _dbContext.SaveChanges();
        }

        public virtual async Task<int> DeleteAsync(M entity)
        {
            ArgumentNullException.ThrowIfNull(entity);

            _dbContext.Set<M>().Remove(entity);
            return await _dbContext.SaveChangesAsync();
        }

        public void DeleteRange(List<M> entities)
        {
            ArgumentNullException.ThrowIfNull(entities);

            _dbContext.Set<M>().RemoveRange(entities);
            _dbContext.SaveChanges();
        }

        public async Task<int> DeleteRangeAsync(List<M> entities)
        {
            ArgumentNullException.ThrowIfNull(entities);
            _dbContext.Set<M>().RemoveRange(entities);
            return await _dbContext.SaveChangesAsync();
        }
        protected IQueryable<M> ExpandEntity(IQueryable<M> query, params Expression<Func<M, Object>>[]? expand)
        {
            if (expand != null)
            {
                foreach (var expandItem in expand)
                {
                    var body = expandItem.Body;

                    if (body is MemberExpression memberExpression)
                    {
                        query = query.Include(expandItem);
                    }
                    else if (body is ConstantExpression constantExpression)
                    {
                        string? expandKey = constantExpression.Value?.ToString();
                        query = ExpandEntityByKey(query, expandKey);
                    }
                    else
                    {
                        throw new ArgumentException("Invalid expression");
                    }
                }
            }
            return query;
        }

        protected virtual IQueryable<M> ExpandEntityByKey(IQueryable<M> query, string? expandKey)
        {
            if (string.IsNullOrWhiteSpace(expandKey))
            {
                throw new ArgumentException("expandKey can´t be null or empty");
            }
            return query;
        }


    }
}
