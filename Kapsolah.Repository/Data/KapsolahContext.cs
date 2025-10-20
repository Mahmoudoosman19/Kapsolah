using Kapsolah.Core.Model.Product;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Kapsolah.Repository.Data
{
    public class KapsolahContext : DbContext
    {
        #region CTOR
        public KapsolahContext(DbContextOptions<KapsolahContext> Options) : base(Options)
        {

        }
        #endregion

        #region Methods
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        } 
        #endregion

        #region DB_Sets
        public DbSet<Product> products { get; set; }
        public DbSet<ProductBrand> productsBrands { get; set; }
        public DbSet<ProductCategory> productsCategories { get; set; } 
        
        #endregion

    }
}
