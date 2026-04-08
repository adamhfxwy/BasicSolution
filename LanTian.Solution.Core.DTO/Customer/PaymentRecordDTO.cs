public class PaymentRecordDTO
{
    public long Id { get; set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreateTime { get; set; }

    /// <summary>
    /// 回款日期
    /// </summary>
    public DateTime PaymentDate { get; set; }

    /// <summary>
    /// 金额
    /// </summary>
    public decimal Amount { get; set; }

    /// <summary>
    /// 客户名称
    /// </summary>
    public string? CustomerName { get; set; }

    /// <summary>
    /// 项目名称
    /// </summary>
    public string? ProjectName { get; set; }

    /// <summary>
    /// 合同到期时间
    /// </summary>
    public DateTime? ExpirationDate { get; set; }

    /// <summary>
    /// 负责人姓名
    /// </summary>
    public string? EmployeeName { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string? Remark { get;  set; }
    /// <summary>
    /// 客户数据id
    /// </summary>
    public long CustomerDataId { get; set; }
}