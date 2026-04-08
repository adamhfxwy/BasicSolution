using LanTian.Solution.Core.ParameterModel.QueryModel;

public class ProjectCategoryInfoQueryModel : QueryBase
{
    /// <summary>
    /// 类别名称
    /// </summary>
    [SearchProperty("CategoryName")]
    public string? CategoryName { get; set; }
}