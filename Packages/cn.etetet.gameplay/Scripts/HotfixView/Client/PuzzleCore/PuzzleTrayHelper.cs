using UnityEngine;

namespace ET.Client
{
    /// <summary>
    /// 按棋盘和拼图的边缘计算托盘初始位置
    /// </summary>
    public static class PuzzleTrayHelper
    {
        /// <summary>
        /// 按初始朝向的占格高度纵向排列拼图，并与棋盘保持半格间距
        /// </summary>
        /// <param name="view">已绑定主图和初始朝向的拼图表现</param>
        /// <returns>拼图根节点的初始世界坐标</returns>
        public static Vector3 ResolveTrayWorldPosition(PuzzleView view)
        {
            Puzzle puzzle = view.GetParent<Puzzle>();
            Grid grid = puzzle.GetParent<Grid>();
            GridView gridView = grid.GetComponent<GridView>();
            bool isLeft = puzzle.Tray == PuzzleTrayId.Left;
            float direction = isLeft ? -1f : 1f;

            float totalHeight = 0f;
            float aboveCenter = 0f;
            float gap = gridView.CellSize * 0.5f;
            foreach (puzzle piece in PuzzleCoreHelper.GetGridConfig(grid.GridConfigId).PuzzleList)
            {
                if (piece.Tray != puzzle.Tray) continue;
                int axis = (piece.InitialRotation & 1) == 0 ? 1 : 0;
                int min = 0;
                int max = 0;
                foreach (var offset in PuzzleCoreHelper.GetPuzzleConfig(piece.Id).SlotOffset)
                {
                    min = Mathf.Min(min, offset[axis]);
                    max = Mathf.Max(max, offset[axis]);
                }

                float height = (max - min + 1) * gridView.CellSize;
                totalHeight += height + gap;
                if (piece.SlotIndex < puzzle.TraySlotIndex) aboveCenter += height + gap;
                if (piece.SlotIndex == puzzle.TraySlotIndex) aboveCenter += height * 0.5f;
            }
            float y = (totalHeight - gap) * 0.5f - aboveCenter;

            float gridHalfWidth = grid.Width * gridView.CellSize * 0.5f;
            Vector3 position = gridView.SlotRoot.TransformPoint(new Vector3(direction * (gridHalfWidth + gap), y, 0f));

            // 主图相对根节点可能偏移，按靠近棋盘的一侧对齐
            Bounds bounds = view.SpriteRenderer.bounds;
            float innerEdgeX = isLeft ? bounds.max.x : bounds.min.x;
            position.x += view.Transform.position.x - innerEdgeX;
            position.y += view.Transform.position.y - bounds.center.y;
            return position;
        }
    }
}
