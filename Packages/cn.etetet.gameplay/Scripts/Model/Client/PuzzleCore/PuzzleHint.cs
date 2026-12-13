namespace ET.Client
{
    /// <summary>分别引导托盘拼图上板、已放拼图换位，或先将无法直接换位的拼图移回托盘。</summary>
    public enum PuzzleHintKind : byte
    {
        None,
        Placement,
        Adjustment,
        ReturnToTray
    }

    /// <summary>提示始终指向同一块拼图。棋盘落点使用原点格坐标，托盘落点由该实例的布局配置决定。</summary>
    public struct PuzzleHint
    {
        public PuzzleHintKind Kind;
        public long PuzzleId;
        public int AnchorX;
        public int AnchorY;
        public PuzzleRotation Rotation;

        /// <summary>按行编码的目标格下标，用于试排和检查原提示是否仍然可用。</summary>
        public int[] Cells;
    }
}
