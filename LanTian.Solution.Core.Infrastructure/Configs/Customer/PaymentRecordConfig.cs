internal class PaymentRecordConfig : IEntityTypeConfiguration<LanTianPaymentRecord>
{
    public void Configure(EntityTypeBuilder<LanTianPaymentRecord> builder)
    {
        builder.ToTable("lantian_payment_record");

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

        builder.Property(x => x.PaymentDate)
            .HasColumnName("payment_date")
            .HasColumnType("timestamp")
            .HasComment("回款日期");

        builder.Property(x => x.Amount)
            .HasColumnName("amount")
            .HasPrecision(10, 2)
            .HasComment("金额");

        builder.Property(x => x.CustomerDataId)
            .HasColumnName("customer_data_id")
            .HasComment("客户数据id");

        builder.Property(x => x.Remark)
        .HasColumnName("remark")
        .HasComment("备注");

        builder.HasOne(x => x.CustomerData).WithMany().HasForeignKey(x => x.CustomerDataId);
    }
}