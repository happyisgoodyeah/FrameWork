namespace ET.Client
{
    /// <summary>
    /// 图鉴条目的拼图配置和解锁状态
    /// </summary>
    public partial class ArchiveItemComponent : Entity
    {
        public PuzzleConfig PuzzleConfig;
        public bool IsUnlocked;
    }
}
