using LanTian.Solution.Core.Domain;

/// <summary>
/// 跟进级别维护表
/// </summary>
public class LanTianFollowUpLevelInfo : BaseEntity
{
    /// <summary>
    /// 级别
    /// </summary>
    public string Level { get; private set; } = null!;

    private LanTianFollowUpLevelInfo() { }

    public LanTianFollowUpLevelInfo(string level)
    {
        Level = level;
    }

    public void ChangeLevel(string level)
    {
        Level = level;
    }
}