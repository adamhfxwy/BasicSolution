internal class FollowUpLevelInfoConfig : IEntityTypeConfiguration<LanTianFollowUpLevelInfo>
{
    public void Configure(EntityTypeBuilder<LanTianFollowUpLevelInfo> builder)
    {
        builder.ToTable("lantian_follow_up_level_info");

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

        builder.Property(x => x.Level)
            .HasColumnName("level")
            .HasMaxLength(255)
            .HasComment("级别");
    }
}