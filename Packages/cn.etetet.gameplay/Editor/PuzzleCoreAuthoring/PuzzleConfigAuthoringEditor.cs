using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityEditor;

namespace ET.Client
{
    /// <summary>
    /// Puzzle 配置导出标记的 Inspector 扩展
    /// </summary>
    [CustomEditor(typeof(PuzzleConfigAuthoring))]
    internal sealed class PuzzleConfigAuthoringEditor : UnityEditor.Editor
    {
        /// <summary>
        /// 绘制导出按钮
        /// </summary>
        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();

            EditorGUILayout.Space();
            PuzzleConfigAuthoring authoring = (PuzzleConfigAuthoring)this.target;
            string resolvedPrefabPath = PuzzleAuthoringEditorHelper.ResolvePrefabPath(authoring);
            string resolvedSlotOffset = GetInferredSlotOffset(authoring);

            using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
            {
                EditorGUILayout.LabelField("Luban 行预览", EditorStyles.boldLabel);
                EditorGUILayout.SelectableLabel(GetPreview(authoring, resolvedPrefabPath, resolvedSlotOffset), EditorStyles.textArea, GUILayout.MinHeight(36f));
            }

            if (GUILayout.Button("复制 Puzzle 配表行"))
            {
                CopyLubanRow(authoring, resolvedPrefabPath, resolvedSlotOffset);
            }

            if (GUILayout.Button("应用推断默认值"))
            {
                PuzzleAuthoringEditorHelper.ApplyInferredDefaults(authoring, resolvedPrefabPath);
            }
        }

        /// <summary>
        /// 复制当前 Puzzle 行到系统剪贴板
        /// </summary>
        /// <param name="authoring">目标导出标记</param>
        /// <param name="resolvedPrefabPath">已解析的 Puzzle 资源相对路径</param>
        /// <param name="resolvedSlotOffset">已解析的形状格偏移文本</param>
        private static void CopyLubanRow(PuzzleConfigAuthoring authoring, string resolvedPrefabPath, string resolvedSlotOffset)
        {
            string row = BuildLubanRow(authoring, resolvedPrefabPath, resolvedSlotOffset);
            EditorGUIUtility.systemCopyBuffer = row;
            Debug.Log($"已复制 Puzzle 配表行: {row}", authoring);
        }

        /// <summary>
        /// 生成 Inspector 中的行预览
        /// </summary>
        /// <param name="authoring">目标导出标记</param>
        /// <param name="resolvedPrefabPath">已解析的 Puzzle 资源相对路径</param>
        /// <param name="resolvedSlotOffset">已解析的形状格偏移文本</param>
        /// <returns>预览文本</returns>
        private static string GetPreview(PuzzleConfigAuthoring authoring, string resolvedPrefabPath, string resolvedSlotOffset)
        {
            try
            {
                return BuildLubanRow(authoring, resolvedPrefabPath, resolvedSlotOffset);
            }
            catch (Exception exception)
            {
                return exception.Message;
            }
        }

        /// <summary>
        /// 从子锚点解析形状格偏移文本
        /// </summary>
        /// <param name="authoring">目标导出标记</param>
        /// <returns>形状格偏移文本</returns>
        private static string GetInferredSlotOffset(PuzzleConfigAuthoring authoring)
        {
            try
            {
                return BuildInferredSlotOffsetText(authoring);
            }
            catch (Exception exception)
            {
                return exception.Message;
            }
        }

        /// <summary>
        /// 根据当前字段生成可粘贴到 Puzzle.xlsx 的制表符行
        /// </summary>
        /// <param name="authoring">目标预制体标记</param>
        /// <param name="resolvedPrefabPath">已解析的 Puzzle 资源相对路径</param>
        /// <param name="resolvedSlotOffset">已解析的形状格偏移文本</param>
        /// <returns>可直接复制到 Luban 表的行文本</returns>
        private static string BuildLubanRow(PuzzleConfigAuthoring authoring, string resolvedPrefabPath, string resolvedSlotOffset)
        {
            ValidateConfig(authoring, resolvedPrefabPath, resolvedSlotOffset);

            string[] columns = authoring.includeLubanMarkerColumn
                    ? new[]
                    {
                            string.Empty,
                            FormatInt(authoring.configId),
                            NormalizeCell(authoring.configName),
                            NormalizeCell(resolvedPrefabPath),
                            NormalizeCell(resolvedSlotOffset),
                            authoring.archivePreviewScale.ToString(CultureInfo.InvariantCulture),
                    }
                    : new[]
                    {
                            FormatInt(authoring.configId),
                            NormalizeCell(authoring.configName),
                            NormalizeCell(resolvedPrefabPath),
                            NormalizeCell(resolvedSlotOffset),
                            authoring.archivePreviewScale.ToString(CultureInfo.InvariantCulture),
                    };

            return string.Join("\t", columns);
        }

        /// <summary>
        /// 从子锚点自动生成形状格偏移文本
        /// </summary>
        /// <param name="authoring">目标预制体标记</param>
        /// <returns>形状格偏移文本</returns>
        private static string BuildInferredSlotOffsetText(PuzzleConfigAuthoring authoring)
        {
            List<Vector2Int> offsets = CollectSlotOffsets(authoring);
            ValidateSlotOffsets(offsets);
            return FormatSlotOffsets(offsets);
        }

        /// <summary>
        /// 从子 BoxCollider2D 锚点收集形状格偏移
        /// </summary>
        /// <param name="authoring">目标预制体标记</param>
        /// <returns>形状格偏移列表</returns>
        private static List<Vector2Int> CollectSlotOffsets(PuzzleConfigAuthoring authoring)
        {
            if (authoring.cellSize <= 0f)
            {
                throw new InvalidOperationException($"{nameof(PuzzleConfigAuthoring)} cell size is invalid: {authoring.cellSize}");
            }

            List<Vector2Int> offsets = new List<Vector2Int>();
            BoxCollider2D[] boxColliders = authoring.GetComponentsInChildren<BoxCollider2D>(true);
            foreach (BoxCollider2D boxCollider in boxColliders)
            {
                if (boxCollider == null || boxCollider.transform == authoring.transform)
                {
                    continue;
                }

                Vector3 localPosition = authoring.transform.InverseTransformPoint(boxCollider.transform.position);
                offsets.Add(ToSlotOffset(authoring, localPosition));
            }

            if (offsets.Count == 0)
            {
                offsets.Add(Vector2Int.zero);
            }

            offsets.Sort(CompareSlotOffset);
            return offsets;
        }

        /// <summary>
        /// 将本地坐标转换为离散形状格偏移
        /// </summary>
        /// <param name="authoring">目标预制体标记</param>
        /// <param name="localPosition">锚点相对 Puzzle 根节点的本地坐标</param>
        /// <returns>离散形状格偏移</returns>
        private static Vector2Int ToSlotOffset(PuzzleConfigAuthoring authoring, Vector3 localPosition)
        {
            float rawX = localPosition.x / authoring.cellSize;
            float rawY = -localPosition.y / authoring.cellSize;
            int offsetX = Mathf.RoundToInt(rawX);
            int offsetY = Mathf.RoundToInt(rawY);
            if (Mathf.Abs(rawX - offsetX) > 0.01f || Mathf.Abs(rawY - offsetY) > 0.01f)
            {
                throw new InvalidOperationException($"{nameof(PuzzleConfigAuthoring)} slot anchor is not aligned to grid: {localPosition}");
            }

            return new Vector2Int(offsetX, offsetY);
        }

        /// <summary>
        /// 校验当前字段是否足以生成 Puzzle 配置
        /// </summary>
        /// <param name="authoring">目标预制体标记</param>
        /// <param name="resolvedPrefabPath">已解析的 Puzzle 资源相对路径</param>
        /// <param name="resolvedSlotOffset">已解析的形状格偏移文本</param>
        private static void ValidateConfig(PuzzleConfigAuthoring authoring, string resolvedPrefabPath, string resolvedSlotOffset)
        {
            if (authoring.configId <= 0)
            {
                throw new InvalidOperationException($"{nameof(PuzzleConfigAuthoring)} config id is invalid: {authoring.configId}");
            }

            if (string.IsNullOrWhiteSpace(authoring.configName))
            {
                throw new InvalidOperationException($"{nameof(PuzzleConfigAuthoring)} config name is empty");
            }

            if (string.IsNullOrWhiteSpace(resolvedPrefabPath))
            {
                throw new InvalidOperationException($"{nameof(PuzzleConfigAuthoring)} prefab path is empty");
            }

            if (!(authoring.archivePreviewScale > 0f) || float.IsInfinity(authoring.archivePreviewScale))
            {
                throw new InvalidOperationException($"{nameof(PuzzleConfigAuthoring)} archive preview scale is invalid: {authoring.archivePreviewScale}");
            }

            ValidateSlotOffsetText(resolvedSlotOffset);
        }

        /// <summary>
        /// 校验形状格偏移文本
        /// </summary>
        /// <param name="slotOffsetText">形状格偏移文本</param>
        private static void ValidateSlotOffsetText(string slotOffsetText)
        {
            if (string.IsNullOrWhiteSpace(slotOffsetText))
            {
                throw new InvalidOperationException($"{nameof(PuzzleConfigAuthoring)} slot offset is empty");
            }

            HashSet<Vector2Int> offsets = new HashSet<Vector2Int>();
            bool hasOrigin = false;
            string[] offsetTexts = slotOffsetText.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (string offsetText in offsetTexts)
            {
                string[] values = offsetText.Split(',');
                if (values.Length != 2
                    || !int.TryParse(values[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out int offsetX)
                    || !int.TryParse(values[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out int offsetY))
                {
                    throw new InvalidOperationException($"{nameof(PuzzleConfigAuthoring)} slot offset is invalid: {slotOffsetText}");
                }

                Vector2Int offset = new Vector2Int(offsetX, offsetY);
                if (!offsets.Add(offset))
                {
                    throw new InvalidOperationException($"{nameof(PuzzleConfigAuthoring)} slot offset duplicated: {offsetX},{offsetY}");
                }

                hasOrigin |= offset == Vector2Int.zero;
            }

            if (!hasOrigin)
            {
                throw new InvalidOperationException($"{nameof(PuzzleConfigAuthoring)} slot offset must contain 0,0");
            }
        }

        /// <summary>
        /// 校验自动收集到的形状格偏移
        /// </summary>
        /// <param name="offsets">形状格偏移列表</param>
        private static void ValidateSlotOffsets(List<Vector2Int> offsets)
        {
            if (offsets == null || offsets.Count == 0)
            {
                throw new InvalidOperationException($"{nameof(PuzzleConfigAuthoring)} slot offset is empty");
            }

            HashSet<Vector2Int> uniqueOffsets = new HashSet<Vector2Int>();
            bool hasOrigin = false;
            foreach (Vector2Int offset in offsets)
            {
                if (!uniqueOffsets.Add(offset))
                {
                    throw new InvalidOperationException($"{nameof(PuzzleConfigAuthoring)} slot offset duplicated: {offset.x},{offset.y}");
                }

                hasOrigin |= offset == Vector2Int.zero;
            }

            if (!hasOrigin)
            {
                throw new InvalidOperationException($"{nameof(PuzzleConfigAuthoring)} slot offset must contain 0,0");
            }
        }

        /// <summary>
        /// 将形状格偏移列表格式化为 Luban 单元格文本
        /// </summary>
        /// <param name="offsets">形状格偏移列表</param>
        /// <returns>Luban 单元格文本</returns>
        private static string FormatSlotOffsets(List<Vector2Int> offsets)
        {
            List<string> values = new List<string>(offsets.Count);
            foreach (Vector2Int offset in offsets)
            {
                values.Add($"{FormatInt(offset.x)},{FormatInt(offset.y)}");
            }

            return string.Join(";", values);
        }

        /// <summary>
        /// 对形状格偏移排序，原点优先，其余格按距离和坐标稳定排序
        /// </summary>
        /// <param name="left">左侧偏移</param>
        /// <param name="right">右侧偏移</param>
        /// <returns>排序比较结果</returns>
        private static int CompareSlotOffset(Vector2Int left, Vector2Int right)
        {
            if (left == Vector2Int.zero)
            {
                return right == Vector2Int.zero ? 0 : -1;
            }

            if (right == Vector2Int.zero)
            {
                return 1;
            }

            int leftDistance = left.sqrMagnitude;
            int rightDistance = right.sqrMagnitude;
            if (leftDistance != rightDistance)
            {
                return leftDistance.CompareTo(rightDistance);
            }

            int yCompare = left.y.CompareTo(right.y);
            return yCompare != 0 ? yCompare : left.x.CompareTo(right.x);
        }

        /// <summary>
        /// 将单元格文本规整为单行内容
        /// </summary>
        /// <param name="value">原始文本</param>
        /// <returns>规整后的单元格文本</returns>
        private static string NormalizeCell(string value)
        {
            return value?.Replace('\t', ' ').Replace('\r', ' ').Replace('\n', ' ').Trim() ?? string.Empty;
        }

        /// <summary>
        /// 按无区域格式输出整数
        /// </summary>
        /// <param name="value">整数值</param>
        /// <returns>整数文本</returns>
        private static string FormatInt(int value)
        {
            return value.ToString(CultureInfo.InvariantCulture);
        }
    }
}
