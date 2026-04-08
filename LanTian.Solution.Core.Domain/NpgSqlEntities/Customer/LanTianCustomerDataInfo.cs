using LanTian.Solution.Core.Domain;

/// <summary>
/// 客户数据维护表
/// </summary>
public class LanTianCustomerDataInfo : BaseEntity
{
    /// <summary>
    /// 级别id
    /// </summary>
    public long? LevelId { get; private set; }
    /// <summary>
    /// 客户名称
    /// </summary>
    public string CustomerName { get; private set; } = null!;
    /// <summary>
    /// 行政区域
    /// </summary>
    public string? Region { get; private set; }
    /// <summary>
    /// 单位性质
    /// </summary>
    public string? UnitNature { get; private set; }
    /// <summary>
    /// 项目类别id
    /// </summary>
    public long? ProjectCategoryId { get; private set; }
    /// <summary>
    /// 项目编号
    /// </summary>
    public string? ProjectNumber { get; private set; }
    /// <summary>
    /// 项目名称
    /// </summary>
    public string? ProjectName { get; private set; }
    /// <summary>
    /// 负责人id
    /// </summary>
    public long? EmployeeId { get; private set; }
    /// <summary>
    /// 项目年度（2025、2026）
    /// </summary>
    public int? ProjectYear { get; private set; }
    /// <summary>
    /// 招标内容
    /// </summary>
    public string? Content { get; private set; }
    /// <summary>
    /// 招标预算
    /// </summary>
    public decimal? Budget { get; private set; }
    /// <summary>
    /// 中标单位
    /// </summary>
    public string? WinningBidder { get; private set; }
    /// <summary>
    /// 中标金额（万元）
    /// </summary>
    public decimal? WinningAmount { get; private set; }
    /// <summary>
    /// 合同签订时间
    /// </summary>
    public DateTime? SigningDate { get; private set; }
    /// <summary>
    /// 合同到期时间
    /// </summary>
    public DateTime? ExpirationDate { get; private set; }
    /// <summary>
    /// 服务期限
    /// </summary>
    public string? ServicePeriod { get; private set; }
    /// <summary>
    /// 已回款
    /// </summary>
    public decimal? PaymentCollection { get; private set; } 
    /// <summary>
    /// 回款进度
    /// </summary>
    public decimal? PaymentProgress { get; private set; }
    /// <summary>
    /// 代理单位
    /// </summary>
    public string? AgentUnit { get; private set; }
    /// <summary>
    /// 代理机构联系方式
    /// </summary>
    public string? AgentUnitContact { get; private set; }
    /// <summary>
    /// 代理费
    /// </summary>
    public decimal? AgencyFee { get; private set; } 
    /// <summary>
    /// 是否缴纳 1-否  2-是
    /// </summary>
    public YesOrNoEnum? IsPay { get; private set; }
    /// <summary>
    /// 网站链接
    /// </summary>
    public string? WebsiteLink { get; private set; }

    /// <summary>
    /// 项目类型导航属性
    /// </summary>
    public LanTianProjectCategoryInfo? ProjectCategoryInfo { get; private set; }
    /// <summary>
    /// 跟进级别导航属性
    /// </summary>
    public LanTianFollowUpLevelInfo? FollowUpLevelInfo { get; private set; }

    /// <summary>
    /// 负责人导航属性
    /// </summary>
    public LanTianEmployee? Employee { get; private set; }
    private LanTianCustomerDataInfo() { }

    public LanTianCustomerDataInfo(
        long? levelId,
        string customerName,
        string? region,
        string? unitNature,
        long? projectCategoryId,
        string? projectNumber,
        string? projectName,
        long? employeeId,
        int? projectYear,
        string? content,
       
        string? winningBidder,
      
        DateTime? signingDate,
        DateTime? expirationDate,
        string? servicePeriod,
     
        string? agentUnit,
        string? agentUnitContact,  
        YesOrNoEnum? isPay,
        string? websiteLink,
        decimal? agencyFee,
        decimal? budget,
        decimal? paymentCollection,
        decimal? winningAmount)
    {
        LevelId = levelId;
        CustomerName = customerName;
        Region = region;
        UnitNature = unitNature;
        ProjectCategoryId = projectCategoryId;
        ProjectNumber = projectNumber;
        ProjectName = projectName;
        EmployeeId = employeeId;
        ProjectYear = projectYear;
        Content = content;
        Budget = budget.HasValue ? budget : 0;
        WinningBidder = winningBidder;
        WinningAmount = winningAmount.HasValue ? winningAmount : 0;
        SigningDate = signingDate;
        ExpirationDate = expirationDate;
        ServicePeriod = servicePeriod;
        PaymentCollection = paymentCollection.HasValue ? paymentCollection : 0;
        AgentUnit = agentUnit;
        AgentUnitContact = agentUnitContact;
        AgencyFee = agencyFee.HasValue? agencyFee :0;
        IsPay = isPay;
        WebsiteLink = websiteLink;
        if (paymentCollection > 0 && winningAmount > 0)
        {
            ChangePaymentProgress();
        }
    }

    public void ChangeLevelId(long? levelId) => LevelId = levelId;

    public void ChangeCustomerName(string customerName) => CustomerName = customerName;

    public void ChangeRegion(string region) => Region = region;

    public void ChangeUnitNature(string unitNature) => UnitNature = unitNature;

    public void ChangeProjectCategoryId(long projectCategoryId) => ProjectCategoryId = projectCategoryId;

    public void ChangeProjectNumber(string projectNumber) => ProjectNumber = projectNumber;

    public void ChangeProjectName(string projectName) => ProjectName = projectName;

    public void ChangeEmployeeId(long employeeId) => EmployeeId = employeeId;

    public void ChangeProjectYear(int projectYear) => ProjectYear = projectYear;

    public void ChangeContent(string content) => Content = content;

    public void ChangeBudget(decimal budget) => Budget = budget;

    public void ChangeWinningBidder(string winningBidder) => WinningBidder = winningBidder;

    public void ChangeWinningAmount(decimal winningAmount) => WinningAmount = winningAmount;

    public void ChangeSigningDate(DateTime signingDate) => SigningDate = signingDate;

    public void ChangeExpirationDate(DateTime expirationDate) => ExpirationDate = expirationDate;

    public void ChangeServicePeriod(string servicePeriod) => ServicePeriod = servicePeriod;

    public void ChangePaymentCollection(decimal paymentCollection) => PaymentCollection += paymentCollection;

    /// <summary>
    /// 计算并更新回款率
    /// 回款率 = 已回款金额 / 中标总金额
    /// </summary>
    public void ChangePaymentProgress()
    {
        // 防御：中标金额为0或空，避免除0异常
        if (WinningAmount <= 0)
        {
            PaymentProgress = 0;
            return;
        }

        // 转成百分比
        PaymentProgress = Math.Round((PaymentCollection.Value / WinningAmount.Value) * 100, 2);
    }

    public void ChangeAgentUnit(string agentUnit) => AgentUnit = agentUnit;

    public void ChangeAgentUnitContact(string agentUnitContact) => AgentUnitContact = agentUnitContact;

    public void ChangeAgencyFee(decimal agencyFee) => AgencyFee = agencyFee;

    public void ChangeIsPay(YesOrNoEnum isPay) => IsPay = isPay;

    public void ChangeWebsiteLink(string websiteLink) => WebsiteLink = websiteLink;
}