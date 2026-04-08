public class CustomerDataInfoChangeModel
{
    public long? Id { get; set; }

    /// <summary>
    /// 级别id
    /// </summary>
    public long? LevelId { get;  set; }
    /// <summary>
    /// 客户名称
    /// </summary>
    public string CustomerName { get;  set; } = null!;
    /// <summary>
    /// 行政区域
    /// </summary>
    public string? Region { get;  set; }
    /// <summary>
    /// 单位性质
    /// </summary>
    public string? UnitNature { get;  set; }
    /// <summary>
    /// 项目类别id
    /// </summary>
    public long? ProjectCategoryId { get;  set; }
    /// <summary>
    /// 项目编号
    /// </summary>
    public string? ProjectNumber { get;  set; }
    /// <summary>
    /// 项目名称
    /// </summary>
    public string? ProjectName { get;  set; }
    /// <summary>
    /// 负责人id
    /// </summary>
    public long? EmployeeId { get;  set; }
    /// <summary>
    /// 项目年度（2025、2026）
    /// </summary>
    public int? ProjectYear { get;  set; }
    /// <summary>
    /// 招标内容
    /// </summary>
    public string? Content { get;  set; }
    /// <summary>
    /// 招标预算
    /// </summary>
    public decimal? Budget { get;  set; }
    /// <summary>
    /// 中标单位
    /// </summary>
    public string? WinningBidder { get;  set; }
    /// <summary>
    /// 中标金额（万元）
    /// </summary>
    public decimal? WinningAmount { get;  set; }
    /// <summary>
    /// 合同签订时间
    /// </summary>
    public string? SigningDate { get;  set; }
    /// <summary>
    /// 合同到期时间
    /// </summary>
    public string? ExpirationDate { get;  set; }
    /// <summary>
    /// 服务期限
    /// </summary>
    public string? ServicePeriod { get;  set; }
    /// <summary>
    /// 已回款
    /// </summary>
    public decimal? PaymentCollection { get;  set; }
    /// <summary>
    /// 代理单位
    /// </summary>
    public string? AgentUnit { get;  set; }
    /// <summary>
    /// 代理机构联系方式
    /// </summary>
    public string? AgentUnitContact { get;  set; }
    /// <summary>
    /// 代理费
    /// </summary>
    public decimal? AgencyFee { get;  set; }
    /// <summary>
    /// 是否缴纳 1-否  2-是
    /// </summary>
    public YesOrNoEnum? IsPay { get;  set; }
    /// <summary>
    /// 网站链接
    /// </summary>
    public string? WebsiteLink { get;  set; }
}