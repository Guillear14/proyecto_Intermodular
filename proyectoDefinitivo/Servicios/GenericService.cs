using di.proyecto.clase._2026.Datos.Repositorios;
using proyectoDefinitivo.Servicios.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace proyectoDefinitivo.Servicios
{
    public abstract class GenericService<T> : IGenericService<T>
        where T : class
    {
        protected readonly IGenericRepository<T> _repository;

        public GenericService(IGenericRepository<T> repository)
        {
            _repository = repository;
        }


        public abstract void Add(T entity);
        public abstract void AddRange(IEnumerable<T> entities);
        public abstract Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate, bool asNoTracking = true, CancellationToken cancellationToken = default, params Expression<Func<T, object>>[] includes);
        public abstract Task<T?> GetByIdAsync(object id, CancellationToken cancellationToken = default);
        public abstract Task<List<T>> ListAsync(Expression<Func<T, bool>>? predicate = null, bool asNoTracking = true, CancellationToken cancellationToken = default);
        public abstract IQueryable<T> Query(bool asNoTracking = true, params Expression<Func<T, object>>[] includes);
        public abstract void Remove(T entity);
        public abstract void RemoveRange(IEnumerable<T> entities);
        public abstract Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
        public abstract void Update(T entity);
        public abstract void UpdateRange(IEnumerable<T> entities);
    }
}
