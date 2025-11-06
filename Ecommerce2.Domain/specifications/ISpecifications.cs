using Ecommerce2.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce2.Domain.specifications
{
    public interface ISpecifications<T> where T : BaseEntity
        
    {
        // signature for each and every spec
        // _ecommerce2Context.Set<Product>().where(p => p.id == id ).Include(p=> p.brand).Include(p=> p.Category).FirstorDefualt async() as T

        public Expression<Func<T, bool>>? Criteria {  get; set; }
        public List<Expression<Func<T, Object>>> Includes {  get; set; }
    }
}
