using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GymMangementDAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymMangementDAL.Data.Configurations
{
    public class PlanConfigurations : IEntityTypeConfiguration<Plan>
    {
        public void Configure(EntityTypeBuilder<Plan> builder)
        {
            builder.Property(P => P.Name)
                   .HasColumnType("varchar")
                   .HasMaxLength(50);

            builder.Property(P => P.Description)
                   .HasColumnType("varchar")
                   .HasMaxLength(200);

            builder.Property(P => P.Price)
                   .HasColumnType("decimal")
                   .HasPrecision(10, 2);

            builder.ToTable(TB =>
            {
                TB.HasCheckConstraint("PlanDurationDaysCheck", "DurationDays > 0 AND DurationDays < 366");
            });
        }
    }
}