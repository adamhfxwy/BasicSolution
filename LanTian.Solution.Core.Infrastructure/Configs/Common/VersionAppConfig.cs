using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LanTian.Solution.Core.Infrastructure.Configs.Common
{
    internal class VersionAppConfig : IEntityTypeConfiguration<LanTianVersionApp>
    {
        public void Configure(EntityTypeBuilder<LanTianVersionApp> builder)
        {
            builder.ToTable("lan_tian_version_app");
            builder.Property(x => x.Id).HasColumnName("id").UseIdentityColumn().HasComment("id主键");
            builder.Property(x => x.CreateTime).HasColumnName("create_time").HasColumnType("timestamp").HasComment("创建时间");
            builder.Property(x => x.IsDeleted).HasColumnName("is_deleted").HasComment("软删  1-未删除 2-已删除");
            builder.Property(x => x.Version).HasColumnName("version").HasMaxLength(255).HasComment("app版本号");
            builder.Property(x => x.EditDate).HasColumnName("edit_date").HasColumnType("timestamp").HasComment("更新时间");
            builder.Property(x => x.IsUpdate).HasColumnName("is_update").HasComment("是否需要强制更新 0：不需要 1：需要");
            builder.Property(x => x.DataVersion).HasColumnName("data_version").HasMaxLength(255).HasComment("数据库版本");
            builder.Property(x => x.Source).HasColumnName("source").HasComment("类型 1:app");
        }
    }
}
