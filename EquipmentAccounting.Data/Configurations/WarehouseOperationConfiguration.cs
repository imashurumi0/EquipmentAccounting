using EquipmentAccounting.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

/// <summary>
/// Конфигурация сущности WarehouseOperation
/// </summary>
public class WarehouseOperationConfiguration : IEntityTypeConfiguration<WarehouseOperation>
{
    public void Configure(EntityTypeBuilder<WarehouseOperation> builder)
    {
        builder.ToTable("WarehouseOperations");

        builder.HasKey(o => o.Id);

        builder.HasOne(o => o.Equipment).WithMany(e => e.Operations).HasForeignKey(o => o.EquipmentId).OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(o => o.Document).WithMany(d => d.Operations).HasForeignKey(o => o.DocumentId).OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(o => o.User).WithMany(u => u.Operations).HasForeignKey(o => o.UserId).OnDelete(DeleteBehavior.Restrict);

        builder.Property(o => o.OperationDate).HasDefaultValueSql("GETDATE()");
    }
}
