using Otel.Data.Abstract;
using System.Linq.Expressions;

namespace Otel.Data
{
    public class Repository<T> : IRepository<T> where T : class, new()
    {
        protected readonly MyContext MyContext;

        private static object _lockSync = new object();

        public Repository(MyContext myContext)
        {
            MyContext = myContext;

            if (MyContext == null)
            {
                lock (_lockSync)
                {
                    if (MyContext == null)
                    {
                        MyContext = new MyContext();
                    }
                }
            }
        }
        public IQueryable<T> GetAll()
        {
            try
            {
                return MyContext.Set<T>();
            }
            catch (Exception ex)
            {
                throw new Exception($"veriler alınamadı: {ex.Message}");
            }
        }

        public async Task<T> UpdateAsync(T entity)
        {
            if (entity == null)
            {
                throw new ArgumentNullException($"{nameof(AddAsync)} varlık null olmamalıdır");
            }

            try
            {
                MyContext.Update(entity);
                await MyContext.SaveChangesAsync();

                return entity;
            }
            catch (Exception ex)
            {
                throw new Exception($"{nameof(entity)} güncellenemedi: {ex.Message}");
            }
        }

        public int Delete(T obj)
        {
            MyContext.Remove(obj);
            return Save();
        }

        public T Find(Expression<Func<T, bool>> where)
        {
            return MyContext.Set<T>().FirstOrDefault(where)!;
        }

        public int Insert(T obj)
        {
            MyContext.Add(obj);
            return Save();

        }

        public async Task<T> AddAsync(T entity)
        {
            if (entity == null)
            {
                throw new ArgumentNullException($"{nameof(AddAsync)} varlık null olmamalıdır");
            }

            try
            {
                await MyContext.AddAsync(entity);
                await MyContext.SaveChangesAsync();

                return entity;
            }
            catch (Exception ex)
            {
                throw new Exception($"{nameof(entity)} kaydedilemedi: {ex.Message}");
            }
        }

        public List<T> List()
        {
            return MyContext.Set<T>().ToList();
        }

        public List<T> List(Expression<Func<T, bool>> where)
        {
            return MyContext.Set<T>().Where(where).ToList();
        }

        public IQueryable<T> ListQueryable()
        {
            return MyContext.Set<T>().AsQueryable<T>();
        }

        public int Save()
        {
            return MyContext.SaveChanges();
        }

        public int Update(T obj)
        {
            return Save();
        }
    }
}
