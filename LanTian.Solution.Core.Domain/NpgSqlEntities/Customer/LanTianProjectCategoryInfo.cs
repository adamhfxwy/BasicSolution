using LanTian.Solution.Core.Domain;

/// <summary>
/// 项目类型维护表
/// </summary>
public class LanTianProjectCategoryInfo : BaseEntity
{
    /// <summary>
    /// 类别名称
    /// </summary>
    public string CategoryName { get; private set; } = null!;

    private LanTianProjectCategoryInfo() { }

    public LanTianProjectCategoryInfo(string categoryName)
    {
        CategoryName = categoryName;
    }

    public void ChangeCategoryName(string categoryName)
    {
        CategoryName = categoryName;
    }
}