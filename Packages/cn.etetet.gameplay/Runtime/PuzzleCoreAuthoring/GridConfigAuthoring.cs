using UnityEngine;

namespace ET.Client
{
    /// <summary>
    /// Grid 预制体配置导出和反建标记
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class GridConfigAuthoring : PuzzlePrefabAuthoring
    {
        public int width = 3;

        public int height = 3;

        public float cellSize = PuzzleLayoutConst.GridCellSize;

        public string gridWorkbookPath = "Packages/cn.etetet.yiuilubangen/Luban/Config/Datas/Grid.xlsx";

        public string slotWorkbookPath = "Packages/cn.etetet.yiuilubangen/Luban/Config/Datas/Slot.xlsx";

        public string puzzleWorkbookPath = "Packages/cn.etetet.yiuilubangen/Luban/Config/Datas/Puzzle.xlsx";

        public string slotRootName = "SlotTransform";

        public string puzzleRootName = "PuzzleTransform";

#if UNITY_EDITOR
        /// <summary>
        /// 编辑器重置时按对象名补齐易推断字段
        /// </summary>
        protected override void Reset()
        {
            base.Reset();
            width = 3;
            height = 3;
            cellSize = PuzzleLayoutConst.GridCellSize;
            prefabPathOverride = $"Grid/{this.gameObject.name}";
            gridWorkbookPath = "Packages/cn.etetet.yiuilubangen/Luban/Config/Datas/Grid.xlsx";
            slotWorkbookPath = "Packages/cn.etetet.yiuilubangen/Luban/Config/Datas/Slot.xlsx";
            puzzleWorkbookPath = "Packages/cn.etetet.yiuilubangen/Luban/Config/Datas/Puzzle.xlsx";
            slotRootName = "SlotTransform";
            puzzleRootName = "PuzzleTransform";
        }
#endif
    }
}
