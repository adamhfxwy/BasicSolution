public class PaymentRecordChangeModel
{
    public long? Id { get; set; }

    /// <summary>
    /// 回款日期
    /// </summary>
    public string? PaymentDate { get; set; }

    /// <summary>
    /// 金额 
    /// </summary>
    public decimal? Amount { get; set; }

    /// <summary>
    /// 客户数据id
    /// </summary>
    public long? CustomerDataId { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string? Remark { get; set; }
}