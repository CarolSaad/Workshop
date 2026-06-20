using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using LMS.BLL.Helper;
using LMS.DAL.Database;
using Microsoft.EntityFrameworkCore;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace LMS.BLL.Repository
{
    public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : class, new()
    {
        ApplicationContext _db;
        IQueryable<TEntity> _dbSet;

        public GenericRepository(ApplicationContext db)
        {
            _db = db;
            _dbSet = _db.Set<TEntity>();
        }

        public async Task<IEnumerable<TEntity>> GetAllAsync(
            Expression<Func<TEntity, bool>>? filter = null,
            Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>? orderBy = null,
            List<Expression<Func<TEntity, object>>>? includeProperties = null,
            int? skip = null,
            int? take = null)
        {
            IQueryable<TEntity> query = _dbSet;

            if (filter != null)
                query = query.Where(filter);

            if (includeProperties != null)
                foreach (var includeProperty in includeProperties)
                    query = query.Include(includeProperty);

            if (orderBy != null)
                query = orderBy(query);

            if (skip.HasValue)
                query = query.Skip(skip.Value);

            if (take.HasValue)
                query = query.Take(take.Value);

            return await query.ToListAsync();
        }

        public async Task<TEntity> GetByAsync(
        Expression<Func<TEntity, bool>>? filter = null,
        List<Expression<Func<TEntity, object>>>? includeProperties = null)
        {
            IQueryable<TEntity> query = _dbSet;

            if (filter != null)
            {
                query = query.Where(filter);
            }

            if (includeProperties != null)
            {
                foreach (var includeProperty in includeProperties)
                {
                    query = query.Include(includeProperty);
                }
            }

            return await query.FirstOrDefaultAsync();
        }

        public bool Create(TEntity obj)
        {
            try
            {
                _db.Add(obj);
                return true;
            }
            catch (Exception ex)
            {
                ExceptionLogger.Logs(ex.InnerException.Message);
                return false;
            }
        }

        public bool Delete(TEntity obj)
        {
            try
            {
                _db.Update(obj);
                return true;
            }
            catch (Exception ex)
            {
                ExceptionLogger.Logs(ex.InnerException.Message);
                return false;
            }
        }

        public bool Update(TEntity obj)
        {
            try
            {
                _db.Update(obj);
                return true;
            }
            catch (Exception ex)
            {
                ExceptionLogger.Logs(ex.InnerException.Message);
                return false;
            }
        }

        public async Task<bool> SaveAsync()
        {
            try
            {
                await _db.SaveChangesAsync();
                return true;
            }
            catch(Exception ex)
            {
                ExceptionLogger.Logs(ex.InnerException.Message);
                return false; 
            }
        }
    }

    public interface IGenericRepository<TEntity> where TEntity : class, new()
    {
        public Task<IEnumerable<TEntity>> GetAllAsync(
            Expression<Func<TEntity, bool>>? filter = null,
            Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>? orderBy = null,
            List<Expression<Func<TEntity, object>>>? includeProperties = null,
            int? skip = null,
            int? take = null);
        public Task<TEntity> GetByAsync(
            Expression<Func<TEntity, bool>>? filter = null,
            List<Expression<Func<TEntity, object>>>? includeProperties = null);
        public bool Create(TEntity obj);
        public bool Update(TEntity obj);
        public bool Delete(TEntity obj);
        public Task<bool> SaveAsync();
        
    }
}
