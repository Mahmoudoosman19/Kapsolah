using Kapsolah.Core.Model.Medication;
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
        public DbSet<Medication> medications { get; set; }
        public DbSet<MedicationBrand> medicationsBrands { get; set; }
        public DbSet<MedicationCategory> medicationsCategories { get; set; } 
        
        #endregion

    }
}
