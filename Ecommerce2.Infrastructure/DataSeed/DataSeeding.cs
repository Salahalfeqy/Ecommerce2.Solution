using Ecommerce2.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Ecommerce2.Infrastructure.DataSeed
{
    public  class DataSeeding
    {
       
        public static void AddData(Ecommerce2Context _ecommerce2Context)
        {

            if (_ecommerce2Context.Brands.Count() ==0)
            {

           
            var brands = File.ReadAllText("../Ecommerce2.Infrastructure/DataJson/brands.json");

            var brandsresult = JsonSerializer.Deserialize<List<Brand>>(brands);

            if (brandsresult?.Count()>0)
            {
                foreach (var brand in brandsresult)
                {
                    _ecommerce2Context.Brands.Add(brand);
                   
                }
            }
            }


            if (_ecommerce2Context.Categories.Count() == 0)
            {

            

            var categories = File.ReadAllText("../Ecommerce2.Infrastructure/DataJson/categories.json");

            var categoriesresult = JsonSerializer.Deserialize<List<Category>>(categories);

            if (categoriesresult?.Count() > 0)
            {
                foreach (var category in categoriesresult)
                {
                    _ecommerce2Context.Categories.Add(category);

                }
            }
            }



            if (_ecommerce2Context.Products.Count() == 0)
            {

            

            var products = File.ReadAllText("../Ecommerce2.Infrastructure/DataJson/products.json");

            var productsresult = JsonSerializer.Deserialize<List<Product>>(products);

            if (productsresult?.Count() > 0)
            {
                foreach (var product in productsresult)
                {
                    _ecommerce2Context.Products.Add(product);
                   
                }
            }
            }
            _ecommerce2Context.SaveChanges();
        }

        

    }
}
