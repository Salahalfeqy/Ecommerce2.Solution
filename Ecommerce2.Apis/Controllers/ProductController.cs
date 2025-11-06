using Ecommerce2.Domain.Contracts;
using Ecommerce2.Domain.Entities;
using Ecommerce2.Domain.specifications;
using Ecommerce2.Infrastructure.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce2.Apis.Controllers
{
    
    public class ProductController : BaseApiController
    {
        private readonly IGenericRepository<Product> _productRepo;

        public ProductController(IGenericRepository<Product> ProductRepo)
        {
            _productRepo = ProductRepo;
        }

        [HttpGet("{id}")]
        public ActionResult<Product> GetById(int id)
        {var specs = new BaseSpecification<Product>(p => p.Id== id);
            var product = _productRepo.GetWithSpecs(specs);
            
            return Ok(product);

        }
        [HttpGet]
        public ActionResult<Product> GetAll()
        {
            var products = _productRepo.GetAll();
           
            return Ok(products);

        }
    }
}
