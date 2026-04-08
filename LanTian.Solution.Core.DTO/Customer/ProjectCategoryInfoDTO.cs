public class ProjectCategoryInfoDTO
{
    public long Id { get; set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreateTime { get; set; }

    /// <summary>
    /// 类别名称
    /// </summary>
    public string CategoryName { get; set; } = null!;
}