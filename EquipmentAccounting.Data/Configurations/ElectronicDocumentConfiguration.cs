using EquipmentAccounting.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace EquipmentAccounting.Data.Configurations
{
    /// <summary>
    /// Конфигурация сущности ElectronicDocument
    /// </summary>
    public class ElectronicDocumentConfiguration : IEntityTypeConfiguration<ElectronicDocument>
    {
        public void Configure(EntityTypeBuilder<ElectronicDocument> builder)
        {
            builder.ToTable("ElectronicDocuments");

            builder.HasKey(d => d.Id);

            builder.Property(d => d.DocumentNumber).IsRequired().HasMaxLength(50);

            builder.HasIndex(d => d.DocumentNumber).IsUnique();

            builder.HasOne(d => d.Counterparty).WithMany(c => c.Documents).HasForeignKey(d => d.CounterpartyId).OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(d => d.CreatedByUser).WithMany(u => u.CreatedDocuments).HasForeignKey(d => d.CreatedByUserId).OnDelete(DeleteBehavior.Restrict);

            builder.Property(d => d.DocumentDate).HasDefaultValueSql("GETDATE()");
        }
    }
}
