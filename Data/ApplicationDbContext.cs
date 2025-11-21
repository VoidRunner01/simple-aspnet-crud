using Microsoft.EntityFrameworkCore;
using simple_aspnet_crud.Models;
using System.Collections.Generic;

namespace simple_aspnet_crud.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }
    }
}
