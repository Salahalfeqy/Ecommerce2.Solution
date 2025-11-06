using Ecommerce2.Domain.Entities;
using Ecommerce2.Domain.specifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce2.Domain.Contracts
{
    public interface IGenericRepository <T> where T:BaseEntity 
    {
        public T Get(int id);

        public IEnumerable<T> GetAll();
        public T GetWithSpecs(ISpecifications<T> specs);

        public IEnumerable<T> GetAllWithSpecs(ISpecifications<T> specs);



        public void Add(T item);
        public void Update(T item);
        public void Delete(T item);
    }
}
