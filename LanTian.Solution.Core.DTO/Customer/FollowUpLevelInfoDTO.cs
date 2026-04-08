public class FollowUpLevelInfoDTO
{
    public long Id { get; set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreateTime { get; set; }

    /// <summary>
    /// 级别
    /// </summary>
    public string Level { get; set; } = null!;
}