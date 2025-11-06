using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce2.Domain.Entities
{
    public class Employee :BaseEntity
    {
        
        public string Name { get; set; }

        public string Adress { get; set; }
    }
}
