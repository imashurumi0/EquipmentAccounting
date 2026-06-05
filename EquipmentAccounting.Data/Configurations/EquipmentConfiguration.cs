using EquipmentAccounting.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace EquipmentAccounting.Data.Configurations
{
    /// <summary>
    /// Конфигурация сущности Equipment для Entity Framework
    /// </summary>
    public class EquipmentConfiguration : IEntityTypeConfiguration<Equipment>
    {
        public void Configure(EntityTypeBuilder<Equipment> builder)
        {
            builder.ToTable("Equipment");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.Name).IsRequired().HasMaxLength(200);

            builder.Property(e => e.InventoryNumber).IsRequired().HasMaxLength(50);

            builder.HasIndex(e => e.InventoryNumber).IsUnique();

            builder.Property(e => e.Category).HasMaxLength(100);

            builder.Property(e => e.Unit).HasMaxLength(20).HasDefaultValue("шт");

            builder.Property(e => e.Price).HasPrecision(18, 2);
        }
    }
}
