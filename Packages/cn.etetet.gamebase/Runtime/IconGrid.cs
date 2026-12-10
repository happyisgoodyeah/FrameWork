using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Sprites;
using UnityEngine.UI;

namespace ET.Client
{
    /// <summary>用同一张图标绘制格子图案或一组状态标记，随 UI 矩形等比缩放。</summary>
    [AddComponentMenu("UI/Icon Grid")]
    public sealed class IconGrid : Image
    {
        [SerializeField, Min(1f)] private float maxCellSize = 36f;
        private readonly List<Vector2Int> cells = new List<Vector2Int>();
        private Vector2Int min;
        private Vector2Int max;
        private int activeStart;
        private int activeEnd;

        /// <summary>按给定的棋盘坐标居中绘制形状，允许负坐标和空形状。</summary>
        public void SetShape(IReadOnlyList<Vector2Int> points)
        {
            cells.Clear();
            for (int i = 0; i < points.Count; ++i)
            {
                cells.Add(points[i]);
            }
            Refresh(0, cells.Count);
        }

        /// <summary>绘制按行排列的标记。指定范围内的标记使用完整尺寸和颜色。</summary>
        /// <param name="total">标记总数。</param>
        /// <param name="first">第一个点亮标记的零基索引。</param>
        /// <param name="count">连续点亮的标记数。</param>
        /// <param name="columns">单行容纳的标记数。</param>
        public void SetMarkers(int total, int first, int count, int columns)
        {
            cells.Clear();
            columns = Mathf.Max(1, columns);
            for (int i = 0; i < total; ++i)
            {
                cells.Add(new Vector2Int(i % columns, -(i / columns)));
            }
            Refresh(first, count);
        }

        /// <summary>记录点亮范围和图形边界，通知 Canvas 刷新网格。</summary>
        private void Refresh(int first, int count)
        {
            activeStart = first;
            activeEnd = first + count;
            if (cells.Count > 0)
            {
                min = max = cells[0];
                for (int i = 1; i < cells.Count; ++i)
                {
                    min = Vector2Int.Min(min, cells[i]);
                    max = Vector2Int.Max(max, cells[i]);
                }
            }
            SetVerticesDirty();
        }

        /// <summary>在当前矩形中生成共用贴图的四边形，未点亮的标记更小、更淡。</summary>
        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            if (cells.Count == 0 || sprite == null) return;

            Rect rect = GetPixelAdjustedRect();
            Vector2Int size = max - min + Vector2Int.one;
            float step = Mathf.Min(maxCellSize, Mathf.Min(rect.width / size.x, rect.height / size.y));
            if (step <= 0f) return;

            Vector2 origin = rect.center - (Vector2)(min + max) * (step * 0.5f);
            Vector4 uv = DataUtility.GetOuterUV(sprite);
            Color inactive = color;
            inactive.a *= 0.48f;
            for (int i = 0; i < cells.Count; ++i)
            {
                bool active = i >= activeStart && i < activeEnd;
                Vector2 center = origin + (Vector2)cells[i] * step;
                float r = step * (active ? 0.47f : 0.32f);
                Color32 tint = active ? color : inactive;
                int start = mesh.currentVertCount;
                mesh.AddVert(center + new Vector2(-r, -r), tint, new Vector2(uv.x, uv.y));
                mesh.AddVert(center + new Vector2(-r,  r), tint, new Vector2(uv.x, uv.w));
                mesh.AddVert(center + new Vector2( r,  r), tint, new Vector2(uv.z, uv.w));
                mesh.AddVert(center + new Vector2( r, -r), tint, new Vector2(uv.z, uv.y));
                mesh.AddTriangle(start, start + 1, start + 2);
                mesh.AddTriangle(start + 2, start + 3, start);
            }
        }
    }
}

