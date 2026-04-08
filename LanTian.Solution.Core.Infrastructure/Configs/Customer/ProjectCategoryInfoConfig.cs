internal class ProjectCategoryInfoConfig : IEntityTypeConfiguration<LanTianProjectCategoryInfo>
{
    public void Configure(EntityTypeBuilder<LanTianProjectCategoryInfo> builder)
    {
        builder.ToTable("lantian_project_category_info");

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .UseIdentityColumn()
            .HasComment("主键");

        builder.Property(x => x.CreateTime)
            .HasColumnName("create_time")
            .HasColumnType("timestamp")
            .HasComment("创建时间");

        builder.Property(x => x.IsDeleted)
            .HasColumnName("is_deleted")
            .HasComment("软删  1-未删除 2-已删除");

        builder.Property(x => x.CategoryName)
            .HasColumnName("category_name")
            .HasMaxLength(255)
            .HasComment("类别名称");
    }
}