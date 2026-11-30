namespace ET.Client
{
    /// <summary>预制体烘焙与运行时布局共用的空间尺寸</summary>
    public static class PuzzleLayoutConst
    {
        /// <summary>相邻格中心的世界间距</summary>
        public const float GridCellSize = 3f;

        /// <summary>烘焙托盘中心与棋盘中心的水平距离</summary>
        public const float TrayWorldX = 15f;

        /// <summary>同一托盘相邻槽位的垂直间距</summary>
        public const float TraySlotPitch = 7.5f;
    }
}
