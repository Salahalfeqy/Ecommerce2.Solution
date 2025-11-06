using Ecommerce2.Domain.Entities;
using Ecommerce2.Domain.specifications;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce2.Infrastructure
{
    public class SpecificationEvaluator<TEntity> where TEntity : BaseEntity
    {
        public static IQueryable<TEntity> GetQuery(IQueryable<TEntity> inputQuery, ISpecifications<TEntity> specs) //DbContext.Set<T>
        {
            var query = inputQuery;

            if (specs.Criteria != null)
            {
                query = query.Where(specs.Criteria); //DbContext.Set<T>().where(p => p.id == id)
            }
            if (specs.Includes?.Count() > 0)
            {
                query = specs.Includes.Aggregate(query, (current, include) => current.Include(include));
                //DbContext.Set<T>.where(p => p.id == id ).Include(p=> p.brand).Include(p=> p.Type)
            }

            return query;
        }
    }
}
