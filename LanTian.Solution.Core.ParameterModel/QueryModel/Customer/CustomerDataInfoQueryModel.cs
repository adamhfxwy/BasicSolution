using LanTian.Solution.Core.ParameterModel.QueryModel;

public class CustomerDataInfoQueryModel : QueryBase
{
    /// <summary>
    /// 客户名称
    /// </summary>
    [SearchProperty("CustomerName")]
    [ContainsProp]
    public string? CustomerName { get; set; }

    /// <summary>
    /// 项目名称
    /// </summary>
    [SearchProperty("ProjectName")]
    [ContainsProp]
    public string? ProjectName { get; set; }

    /// <summary>
    /// 级别id
    /// </summary>
    [SearchProperty("LevelId")]
    public long? LevelId { get; set; }

    /// <summary>
    /// 项目类别id
    /// </summary>
    [SearchProperty("ProjectCategoryId")]
    public long? ProjectCategoryId { get; set; }

    /// <summary>
    /// 项目编号
    /// </summary>
    [SearchProperty("ProjectNumber")]
    public string? ProjectNumber { get;  set; }

    /// <summary>
    /// 负责人id
    /// </summary>
    [SearchProperty("EmployeeId")]
    public long? EmployeeId { get;  set; }

    /// <summary>
    /// 招标内容
    /// </summary>
    [SearchProperty("Content")]
    [ContainsProp]
    public string? Content { get;  set; }

    /// <summary>
    /// 中标单位
    /// </summary>
    [SearchProperty("WinningBidder")]
    [ContainsProp]
    public string? WinningBidder { get;  set; }

    /// <summary>
    /// 服务期限
    /// </summary>
    [SearchProperty("ServicePeriod")]
    [ContainsProp]
    public string? ServicePeriod { get;  set; }

    /// <summary>
    /// 代理单位
    /// </summary>
    [SearchProperty("AgentUnit")]
    [ContainsProp]
    public string? AgentUnit { get;  set; }

    /// <summary>
    /// 代理机构联系方式
    /// </summary>
    [SearchProperty("AgentUnitContact")]
    [ContainsProp]
    public string? AgentUnitContact { get;  set; }

    /// <summary>
    /// 项目年度（2025、2026）
    /// </summary>
    [SearchProperty("ProjectYear")]
    public int? ProjectYear { get;  set; }
    /// <summary>
    /// 合同签订时间
    /// </summary>
    [SearchProperty("SigningDate")]
    [SearchDateStart]
    public string? SigningDate { get;  set; }
    /// <summary>
    /// 合同到期时间
    /// </summary>
    [SearchProperty("ExpirationDate")]
    [SearchDateEnd]
    public string? ExpirationDate { get; set; }


}