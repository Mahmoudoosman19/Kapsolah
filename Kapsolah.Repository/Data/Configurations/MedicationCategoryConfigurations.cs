using Kapsolah.Core.Model.Medication;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kapsolah.Repository.Data.Configurations
{
    public class MedicationCategoryConfigurations : IEntityTypeConfiguration<MedicationCategory>
    {
        public void Configure(EntityTypeBuilder<MedicationCategory> builder)
        {
            builder.Property(c => c.Name)
                .IsRequired();
        }
    }
}
