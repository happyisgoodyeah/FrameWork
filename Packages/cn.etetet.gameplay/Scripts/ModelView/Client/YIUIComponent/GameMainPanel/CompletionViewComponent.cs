namespace ET.Client
{
    /// <summary>通关页展示的已完成棋盘，在玩家选择去向时释放。</summary>
    public partial class CompletionViewComponent : Entity
    {
        public EntityRef<Grid> CompletedGrid { get; set; }
    }
}
