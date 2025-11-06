using Ecommerce2.Domain.Contracts;
using Ecommerce2.Domain.Entities;
using Ecommerce2.Domain.specifications;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce2.Infrastructure.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T> where T : BaseEntity
    {
        private readonly Ecommerce2Context _ecommerce2Context;

        public GenericRepository(Ecommerce2Context ecommerce2Context)
        {
            _ecommerce2Context = ecommerce2Context;
        }
        public void Add(T item)
        {
            _ecommerce2Context.Set<T>().Add(item);
            _ecommerce2Context.SaveChanges();
        }

        public void Delete(T item)
        {
            _ecommerce2Context.Set<T>().Remove(item);
            _ecommerce2Context.SaveChanges();
        }

        public  T Get(int id)
        {
            return _ecommerce2Context.Set<T>().Find(id);
        }


        public IEnumerable<T> GetAll()
        {
            return _ecommerce2Context.Set<T>().ToList();
        }


        public void Update(T item)
        {
            _ecommerce2Context.Set<T>().Update(item);
            _ecommerce2Context.SaveChanges();
        }
        public T? GetWithSpecs(ISpecifications<T> specs)
        {
            return SpecificationEvaluator<T>.GetQuery(_ecommerce2Context.Set<T>(), specs).FirstOrDefault();
            //=>ApplySpecifications(specs).FirstOrDefault()
        }
        public IEnumerable<T> GetAllWithSpecs(ISpecifications<T> specs)
        {
            return SpecificationEvaluator<T>.GetQuery(_ecommerce2Context.Set<T>(), specs).ToList();
            //=>ApplySpecifications(specs).ToList()

        }

        //private IQueryable<T> ApplySpecifications(ISpecifications<T> specs)
        //    => SpecificationEvaluator<T>.GetQuery(_ecommerce2Context.Set<T>(), specs);
        
    }
}
