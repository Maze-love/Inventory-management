using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Ims.Models;
using Microsoft.EntityFrameworkCore;

namespace Ims.Data
{
    public class ApplicationDbContext:DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext>options):base(options)
        {
           
        }
        public DbSet<Category>Category{get;set;}
        public DbSet<Product>Product{get;set;}

        public DbSet<User>Users{get;set;}
        public DbSet<Order>Orders{get;set;}

    }
}