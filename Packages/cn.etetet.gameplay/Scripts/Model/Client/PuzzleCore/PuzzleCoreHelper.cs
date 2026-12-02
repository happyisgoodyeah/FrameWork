namespace ET.Client
{
    /// <summary>
    /// 根据玩法配置解析章节主题和棋盘格类型
    /// </summary>
    public static class PuzzleCoreHelper
    {
        /// <summary>按关卡在选关列表中的顺序获取所属章节的主题</summary>
        /// <param name="gridConfig">当前关卡配置</param>
        /// <returns>当前章节的场景和 UI 主题配置</returns>
        public static ChapterThemeConfig GetChapterTheme(GridConfig gridConfig)
        {
            int levelIndex = GridConfigCategory.Instance.DataList.IndexOf(gridConfig);
            if (levelIndex < 0)
            {
                throw new System.InvalidOperationException($"关卡 {gridConfig.Id} 未列入选关列表");
            }

            int chapter = levelIndex / PuzzleCoreConst.LevelsPerChapter + 1;
            return ChapterThemeConfigCategory.Instance.GetOrDefault(chapter)
                    ?? throw new System.InvalidOperationException($"第 {chapter} 章缺少主题配置，关卡 {gridConfig.Id}");
        }

        /// <summary>
        /// 根据格子配置的放置规则确定棋盘格类型
        /// </summary>
        /// <param name="slotConfigId">格子配置 ID</param>
        /// <returns>棋盘格的运行时类型</returns>
        public static SlotType ResolveGridSlotType(int slotConfigId)
        {
            SlotConfig slotConfig = SlotConfigCategory.Instance.GetOrDefault(slotConfigId)
                    ?? throw new System.InvalidOperationException($"slot config not found: {slotConfigId}");
            return slotConfig.AllowPlace ? SlotType.GridPlaceable : SlotType.GridBlocked;
        }
    }
}
