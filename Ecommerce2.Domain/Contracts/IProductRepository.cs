using Ecommerce2.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce2.Domain.Contracts
{
    public interface IProductRepository
    {
        public Product Get(int id);

        public IEnumerable<Product> GetAll();

        public void Add(Product product);
        public void Update(Product product);
        public void Delete(Product product);
    }
}
