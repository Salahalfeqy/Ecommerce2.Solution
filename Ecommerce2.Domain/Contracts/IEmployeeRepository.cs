using Ecommerce2.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce2.Domain.Contracts
{
    public interface IEmployeeRepository
    {
        public Employee Get(int id);

        public IEnumerable<Employee> GetAll();

        public void Add(Employee employee);
        public void Update(Employee employee);
        public void Delete(Employee employee);

        
        
        

    }
}
