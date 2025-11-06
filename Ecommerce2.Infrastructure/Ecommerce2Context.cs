using Ecommerce2.Domain.Entities;
using Ecommerce2.Infrastructure.Configurations;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce2.Infrastructure
{
    public class Ecommerce2Context: DbContext
    {
        private readonly DbContextOptions<Ecommerce2Context> _options;

        //Dependancy Injection : Ask CLR to inject object from Options for
        // Debndacy Injection : is a design pattern used to implement IoC, allowing the creation of dependent objects outside of a class and providing those objects to a class in different ways.
        
        public Ecommerce2Context(DbContextOptions<Ecommerce2Context> options) : base(options)
        {
            //var options = DbContextOptions<Ecommerce2Context>;
        }

        // a method to connect database after implementing dependancey injection  up 
        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{ 
        //    // to access app setting.json you need  
        //    optionsBuilder.;
        //}


        // a method to apply configurations from classes that inheryte from IEntityTypeConfiguration
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //modelBuilder.ApplyConfiguration(new ProductConfigs());
            //modelBuilder.ApplyConfiguration( new CategoryConfigs());
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }

        //DbSets : is a method of type DbSet that Represent Table in Database
        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Brand> Brands { get; set; }
        public DbSet<Employee> Employees { get; set; }



    }
}
