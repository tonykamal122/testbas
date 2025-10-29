using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GymMangementDAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymMangementDAL.Data.Configurations
{
    public class GymUserConfigurations<T> : IEntityTypeConfiguration<T> where T : GymUser
    {
        public void Configure(EntityTypeBuilder<T> builder)
        {
            builder.Property(X => X.Name)
                   .HasColumnType("varchar")
                   .HasMaxLength(50);

            builder.Property(X => X.Email)
                   .HasColumnType("varchar")
                   .HasMaxLength(100);

            builder.Property(X => X.Phone)
                   .HasColumnType("varchar")
                   .HasMaxLength(11);

            builder.ToTable(TB =>
            {
                TB.HasCheckConstraint("GymUserValidEmailCheck", "Email Like '_%@_%._%'");
                TB.HasCheckConstraint("GymUserValidPhoneCheck", "Phone Like '01%' and Phone Not Like '%[^0-9]%'");

            });

            builder.HasIndex(E => E.Email)
                   .IsUnique();

            builder.HasIndex(P => P.Phone)
                   .IsUnique();

            builder.OwnsOne(X => X.Address, AddressBuilder =>
            {
                AddressBuilder.Property(A => A.Street)
                              .HasColumnName("Street")
                              .HasColumnType("varchar")
                              .HasMaxLength(50);

                AddressBuilder.Property(A => A.City)
                              .HasColumnName("City")
                              .HasColumnType("varchar")
                              .HasMaxLength(50);

                AddressBuilder.Property(A => A.BuildingNumber)
                              .HasColumnName("BuildingNumber");
            });
        }
    }
}