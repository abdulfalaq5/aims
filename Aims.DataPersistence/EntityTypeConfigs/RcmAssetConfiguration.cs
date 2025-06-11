using HCML.Mechanical.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.ValueGeneration;
using System;
using System.Diagnostics.CodeAnalysis;
using HCML.Data.Models;

namespace Aims.DataPersistence.EntityTypeConfigs
{
    public class AuditEventConfiguration : IEntityTypeConfiguration<AuditEvent>
    {
        public void Configure(EntityTypeBuilder<AuditEvent> builder)
        {
            builder.ToTable("Event");
            builder.Property(x=> x.InsertedDate).HasDefaultValueSql("GETUTCDATE()");//.HasValueGenerator(typeof(DateTimeGenerator));
        }
    }

    public class DateTimeGenerator : ValueGenerator
    {
        public override bool GeneratesTemporaryValues => false;

        protected override object NextValue([NotNullAttribute] EntityEntry entry)
        {
            if(entry.GetType()==typeof(DateTime))
                return "GETUTCDATE()";
            return "";
        }
    }

    public class RcmAssetConfiguration : IEntityTypeConfiguration<RCMAsset>
    {
        public void Configure(EntityTypeBuilder<RCMAsset> builder)
        {
            builder.HasIndex(d => new { d.SAPNumber, d.FuncLoc }).IsUnique();
            builder.HasMany(x=> x.MaintenanceTasks).WithOne(d=> d.RCMAsset);
            builder.HasMany(x => x.RecertificationTasks).WithOne(d => d.RCMAsset);

        }
    }

    public class ManHourConfiguration : IEntityTypeConfiguration<ManHour>
    {
        public void Configure(EntityTypeBuilder<ManHour> builder)
        {
          builder.HasIndex(x=>new{x.AssetType,x.AssetSubType, x.InspectionScope }).IsUnique();
        }
    }
}
