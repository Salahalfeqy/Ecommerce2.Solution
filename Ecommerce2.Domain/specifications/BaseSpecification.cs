using Ecommerce2.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce2.Domain.specifications
{
    public class BaseSpecification<T> : ISpecifications<T> where T : BaseEntity
    {







        public Expression<Func<T, bool>>? Criteria { get; set; } = null;
        public List<Expression<Func<T, object>>> Includes { get; set; } = new List<Expression<Func<T, object>>>();


        // Get All

        public BaseSpecification()
        {
            //Includes
        }
        public BaseSpecification(Expression<Func<T,bool>>? CriteriaExpression)
        {
            Criteria = CriteriaExpression;
        }
    }

    
}
