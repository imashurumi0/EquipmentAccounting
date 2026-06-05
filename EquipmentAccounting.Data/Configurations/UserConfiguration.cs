using EquipmentAccounting.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace EquipmentAccounting.Data.Configurations
{
    /// <summary>
    /// Конфигурация сущности User
    /// </summary>
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("Users");

            builder.HasKey(u => u.Id);

            builder.Property(u => u.Login).IsRequired().HasMaxLength(50);

            builder.HasIndex(u => u.Login).IsUnique();

            builder.Property(u => u.PasswordHash).IsRequired().HasMaxLength(255);

            builder.Property(u => u.FullName).IsRequired().HasMaxLength(150);
        }
    }
}
