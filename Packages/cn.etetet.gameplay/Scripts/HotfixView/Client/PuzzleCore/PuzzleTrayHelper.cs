using UnityEngine;

namespace ET.Client
{
    /// <summary>提供关卡中各拼图实例的初始世界坐标</summary>
    public static class PuzzleTrayHelper
    {
        /// <summary>按实例在配表中的行序读取拼图根节点的初始世界坐标</summary>
        public static Vector3 ResolveTrayWorldPosition(PuzzleView view)
        {
            Puzzle piece = view.GetParent<Puzzle>();
            Grid grid = piece.GetParent<Grid>();
            puzzle layout = GridConfigCategory.Instance.Get(grid.GridConfigId).PuzzleList[piece.LayoutIndex];
            return new Vector3(layout.StartX, layout.StartY, 0f);
        }
    }
}
