using System.Collections.Generic;
using UnityEngine;

namespace ET.Client
{
    /// <summary>根据拼图配置绘制图鉴中的占格图。</summary>
    public static class PuzzleIconHelper
    {
        /// <summary>在图鉴详情中表示已解锁拼图占据的格子和形状。</summary>
        public static void ShowPiece(IconGrid icon, PuzzleConfig config)
        {
            var cells = new List<Vector2Int>(config.SlotOffset.Count);
            foreach (var offset in config.SlotOffset)
            {
                cells.Add(new Vector2Int(offset[0], -offset[1]));
            }
            icon.SetShape(cells);
        }
    }
}

