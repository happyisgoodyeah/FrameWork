using UnityEngine;

namespace ET.Client
{
    /// <summary>棋盘上唯一的提示表现。落点虚影独立于原拼图的短暂闪烁。</summary>
    [ComponentOf(typeof(Grid))]
    public class PuzzleHintView : Entity, IAwake<PuzzleHint>, IDestroy
    {
        public PuzzleHint Target { get; set; }
        /// <summary>用于拖动时对齐目标的虚影，组件释放时一并销毁。</summary>
        public SpriteRenderer Renderer { get; set; }
    }
}
