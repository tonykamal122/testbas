using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GymMangementDAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymMangementDAL.Data.Configurations
{
    public class SessionConfigurations : IEntityTypeConfiguration<Session>
    {
        public void Configure(EntityTypeBuilder<Session> builder)
        {
            builder.ToTable(TB =>
            {
                TB.HasCheckConstraint("SessionCapcityCheck", "[Capacity] BETWEEN 1 AND 25");
                TB.HasCheckConstraint("SessionEndDateCheck", "[EndAt] > [StartAt]");
            });

            builder.HasOne(S => S.SessionCategory)
                   .WithMany(C => C.Sessions)
                   .HasForeignKey(C => C.CategoryId);

            builder.HasOne(X => X.TrainerSession)
                   .WithMany(X => X.Sessions)
                   .HasForeignKey(X => X.TrainerId);       
        }
    }
}