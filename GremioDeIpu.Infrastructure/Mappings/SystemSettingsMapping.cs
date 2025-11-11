using GremioDeIpu.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace GremioDeIpu.Infrastructure.Mappings;

public static class SystemSettingMapping
{
    public static void ApplySystemSettingMapping(this ModelBuilder modelBuilder)
    {
        var e = modelBuilder.Entity<SystemSetting>();

        e.ToTable("system_settings");

        e.HasKey(x => x.Id);

        e.Property(x => x.Id).HasColumnName("id");
        e.Property(x => x.SettingKey).HasColumnName("setting_key").IsRequired();
        e.Property(x => x.SettingValue).HasColumnName("setting_value");
        e.Property(x => x.CreatedAt).HasColumnName("created_at");
        e.Property(x => x.UpdatedAt).HasColumnName("updated_at");
    }
}