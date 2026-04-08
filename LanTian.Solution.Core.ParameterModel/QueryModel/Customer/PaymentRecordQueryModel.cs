using LanTian.Solution.Core.ParameterModel.QueryModel;

public class PaymentRecordQueryModel : QueryBase
{
    /// <summary>
    /// 客户名称
    /// </summary>
    [SearchProperty("CustomerName")]
    [Navigation("CustomerData")]
    [ContainsProp]
    public string? CustomerName { get; set; }

    /// <summary>
    /// 项目名称
    /// </summary>
    [SearchProperty("ProjectName")]
    [Navigation("CustomerData")]
    [ContainsProp]
    public string? ProjectName { get; set; }

    /// <summary>
    /// 回款日期开始
    /// </summary>
    [SearchProperty("PaymentDate ")]
    [SearchDateStart]
    public string? BeginTime { get; set; }

    /// <summary>
    /// 回款日期结束
    /// </summary>
    [SearchProperty("PaymentDate ")]
    [SearchDateEnd]
    public string? EndTime { get; set; }

    /// <summary>
    /// 负责人id 
    /// </summary>
    [SearchProperty("EmployeeId ")]
    [Navigation("CustomerData")]
    public long? EmployeeId { get; set; }
}