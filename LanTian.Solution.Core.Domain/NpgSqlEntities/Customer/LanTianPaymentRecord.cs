using LanTian.Solution.Core.Domain;

/// <summary>
/// 回款记录表
/// </summary>
public class LanTianPaymentRecord : BaseEntity
{
    /// <summary>
    /// 回款日期
    /// </summary>
    public DateTime PaymentDate { get; private set; }

    /// <summary>
    /// 金额
    /// </summary>
    public decimal Amount { get; private set; }

    /// <summary>
    /// 客户数据id
    /// </summary>
    public long CustomerDataId { get; private set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string? Remark { get; private set; }

    /// <summary>
    /// 客户数据导航属性
    /// </summary>
    public LanTianCustomerDataInfo? CustomerData { get; private set; }
    private LanTianPaymentRecord() { }

    public LanTianPaymentRecord(
        DateTime paymentDate,
        decimal amount,
        long customerDataId,
        string remark)
    {
        PaymentDate = paymentDate;
        Amount = amount;
        CustomerDataId = customerDataId;
        Remark = remark;
    }

    public void ChangePaymentDate(DateTime paymentDate)
    {
        PaymentDate = paymentDate;
    }

    public void ChangeAmount(decimal amount)
    {
        Amount = amount;
    }

    public void ChangeCustomerDataId(long customerDataId)
    {
        CustomerDataId = customerDataId;
    }
    public void ChangeRemark(string remark)
    {
        Remark = remark;
    }
}