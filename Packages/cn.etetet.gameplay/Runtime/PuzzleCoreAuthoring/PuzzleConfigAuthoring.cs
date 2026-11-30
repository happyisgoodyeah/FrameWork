using UnityEngine;

namespace ET.Client
{
    /// <summary>
    /// Puzzle 预制体配置导出标记
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class PuzzleConfigAuthoring : PuzzlePrefabAuthoring
    {
        public float cellSize = PuzzleLayoutConst.GridCellSize;

        [Tooltip("图鉴详情主图相对于原始尺寸的缩放倍率")]
        public float archivePreviewScale = 1f;

#if UNITY_EDITOR
        /// <summary>
        /// 编辑器重置时按对象名补齐易推断字段
        /// </summary>
        protected override void Reset()
        {
            base.Reset();
            cellSize = PuzzleLayoutConst.GridCellSize;
            archivePreviewScale = 1f;
        }
#endif
    }
}
