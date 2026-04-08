using LanTian.Solution.Core.ParameterModel.QueryModel;

public class FollowUpLevelInfoQueryModel : QueryBase
{
    /// <summary>
    /// 级别
    /// </summary>
    [SearchProperty("Level")]
    public string? Level { get; set; }
}