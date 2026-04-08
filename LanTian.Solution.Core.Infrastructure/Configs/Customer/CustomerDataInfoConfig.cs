internal class CustomerDataInfoConfig : IEntityTypeConfiguration<LanTianCustomerDataInfo>
{
    public void Configure(EntityTypeBuilder<LanTianCustomerDataInfo> builder)
    {
        builder.ToTable("lantian_customer_data_info");

        builder.Property(x => x.Id).HasColumnName("id").UseIdentityColumn().HasComment("主键");

        builder.Property(x => x.CreateTime).HasColumnName("create_time")
            .HasColumnType("timestamp").HasComment("创建时间");

        builder.Property(x => x.IsDeleted).HasColumnName("is_deleted")
            .HasComment("软删  1-未删除 2-已删除");

        builder.Property(x => x.LevelId).HasColumnName("level_id").HasComment("级别id");
        builder.Property(x => x.CustomerName).HasColumnName("customer_name").HasMaxLength(255).HasComment("客户名称");
        builder.Property(x => x.Region).HasColumnName("region").HasMaxLength(255).HasComment("行政区域");
        builder.Property(x => x.UnitNature).HasColumnName("unit_nature").HasMaxLength(255).HasComment("单位性质");
        builder.Property(x => x.ProjectCategoryId).HasColumnName("project_category_id").HasComment("项目类别id");
        builder.Property(x => x.ProjectNumber).HasColumnName("project_number").HasMaxLength(255).HasComment("项目编号");
        builder.Property(x => x.ProjectName).HasColumnName("project_name").HasMaxLength(255).HasComment("项目名称");
        builder.Property(x => x.EmployeeId).HasColumnName("employee_id").HasComment("负责人id");
        builder.Property(x => x.ProjectYear).HasColumnName("project_year").HasComment("项目年度");
        builder.Property(x => x.Content).HasColumnName("content").HasComment("招标内容");
        builder.Property(x => x.Budget).HasColumnName("budget").HasPrecision(10, 2).HasComment("招标预算");
        builder.Property(x => x.WinningBidder).HasColumnName("winning_bidder").HasMaxLength(255).HasComment("中标单位");
        builder.Property(x => x.WinningAmount).HasColumnName("winning_amount").HasPrecision(10, 2).HasComment("中标金额（万元）");
        builder.Property(x => x.SigningDate).HasColumnName("signing_date").HasColumnType("timestamp").HasComment("合同签订时间");
        builder.Property(x => x.ExpirationDate).HasColumnName("expiration_date").HasColumnType("timestamp").HasComment("合同到期时间");
        builder.Property(x => x.ServicePeriod).HasColumnName("service_period").HasMaxLength(255).HasComment("服务期限");
        builder.Property(x => x.PaymentCollection).HasColumnName("payment_collection").HasPrecision(10, 2).HasComment("已回款");
        builder.Property(x => x.PaymentProgress).HasColumnName("payment_progress").HasPrecision(10, 2).HasComment("回款进度");
        builder.Property(x => x.AgentUnit).HasColumnName("agent_unit").HasMaxLength(255).HasComment("代理单位");
        builder.Property(x => x.AgentUnitContact).HasColumnName("agent_unit_contact").HasMaxLength(255).HasComment("代理机构联系方式");
        builder.Property(x => x.AgencyFee).HasColumnName("agency_fee").HasPrecision(10, 2).HasComment("代理费");
        builder.Property(x => x.IsPay).HasColumnName("is_pay").HasComment("是否缴纳 1-否  2-是");
        builder.Property(x => x.WebsiteLink).HasColumnName("website_link").HasMaxLength(255).HasComment("网站链接");
        builder.HasOne(x => x.ProjectCategoryInfo).WithMany().HasForeignKey(x => x.ProjectCategoryId);
        builder.HasOne(x => x.FollowUpLevelInfo).WithMany().HasForeignKey(x => x.LevelId);
        builder.HasOne(x => x.Employee).WithMany().HasForeignKey(x => x.EmployeeId);
    }
}