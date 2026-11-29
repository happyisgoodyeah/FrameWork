using System;
using System.Globalization;
using UnityEngine;
using UnityEditor;

namespace ET.Client
{
    /// <summary>
    /// Slot 配置导出标记的 Inspector 扩展
    /// </summary>
    [CustomEditor(typeof(SlotConfigAuthoring))]
    internal sealed class SlotConfigAuthoringEditor : UnityEditor.Editor
    {
        /// <summary>
        /// 绘制导出按钮
        /// </summary>
        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();

            EditorGUILayout.Space();
            SlotConfigAuthoring authoring = (SlotConfigAuthoring)this.target;
            string resolvedPrefabPath = PuzzleAuthoringEditorHelper.ResolvePrefabPath(authoring);

            using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
            {
                EditorGUILayout.LabelField("Luban 行预览", EditorStyles.boldLabel);
                EditorGUILayout.SelectableLabel(GetPreview(authoring, resolvedPrefabPath), EditorStyles.textArea, GUILayout.MinHeight(36f));
            }

            if (GUILayout.Button("复制 Slot 配表行"))
            {
                CopyLubanRow(authoring, resolvedPrefabPath);
            }

            if (GUILayout.Button("应用推断默认值"))
            {
                PuzzleAuthoringEditorHelper.ApplyInferredDefaults(authoring, resolvedPrefabPath);
            }
        }

        /// <summary>
        /// 复制当前 Slot 行到系统剪贴板
        /// </summary>
        /// <param name="authoring">目标导出标记</param>
        /// <param name="resolvedPrefabPath">已解析的 Slot 资源相对路径</param>
        private static void CopyLubanRow(SlotConfigAuthoring authoring, string resolvedPrefabPath)
        {
            string row = BuildLubanRow(authoring, resolvedPrefabPath, ResolveSpritePath(authoring));
            EditorGUIUtility.systemCopyBuffer = row;
            Debug.Log($"已复制 Slot 配表行: {row}", authoring);
        }

        /// <summary>
        /// 生成 Inspector 中的行预览
        /// </summary>
        /// <param name="authoring">目标导出标记</param>
        /// <param name="resolvedPrefabPath">已解析的 Slot 资源相对路径</param>
        /// <returns>预览文本</returns>
        private static string GetPreview(SlotConfigAuthoring authoring, string resolvedPrefabPath)
        {
            try
            {
                return BuildLubanRow(authoring, resolvedPrefabPath, ResolveSpritePath(authoring));
            }
            catch (Exception exception)
            {
                return exception.Message;
            }
        }

        /// <summary>
        /// 读取障碍外观根节点上精灵的资源路径
        /// </summary>
        private static string ResolveSpritePath(SlotConfigAuthoring authoring)
        {
            return !authoring.allowPlace && authoring.TryGetComponent(out SpriteRenderer renderer) && renderer.sprite != null
                    ? AssetDatabase.GetAssetPath(renderer.sprite)
                    : string.Empty;
        }

        /// <summary>
        /// 将槽位参数及障碍图片路径导出为 Slot.xlsx 配表行
        /// </summary>
        /// <param name="authoring">目标预制体标记</param>
        /// <param name="resolvedPrefabPath">已解析的 Slot 资源相对路径</param>
        /// <param name="spritePath">障碍图片的 Unity 资源路径</param>
        /// <returns>可直接复制到 Luban 表的行文本</returns>
        private static string BuildLubanRow(SlotConfigAuthoring authoring, string resolvedPrefabPath, string spritePath = "")
        {
            ValidateConfig(authoring, resolvedPrefabPath);

            string[] columns = authoring.includeLubanMarkerColumn
                    ? new[]
                    {
                            string.Empty,
                            FormatInt(authoring.configId),
                            NormalizeCell(authoring.configName),
                            FormatInt(authoring.x),
                            FormatInt(authoring.y),
                            NormalizeCell(resolvedPrefabPath),
                            FormatBool(authoring.allowPlace),
                            NormalizeCell(spritePath),
                    }
                    : new[]
                    {
                            FormatInt(authoring.configId),
                            NormalizeCell(authoring.configName),
                            FormatInt(authoring.x),
                            FormatInt(authoring.y),
                            NormalizeCell(resolvedPrefabPath),
                            FormatBool(authoring.allowPlace),
                            NormalizeCell(spritePath),
                    };

            return string.Join("\t", columns);
        }

        /// <summary>
        /// 校验当前字段是否足以生成 Slot 配置
        /// </summary>
        /// <param name="authoring">目标预制体标记</param>
        /// <param name="resolvedPrefabPath">已解析的 Slot 资源相对路径</param>
        private static void ValidateConfig(SlotConfigAuthoring authoring, string resolvedPrefabPath)
        {
            if (authoring.configId <= 0)
            {
                throw new InvalidOperationException($"{nameof(SlotConfigAuthoring)} config id is invalid: {authoring.configId}");
            }

            if (string.IsNullOrWhiteSpace(authoring.configName))
            {
                throw new InvalidOperationException($"{nameof(SlotConfigAuthoring)} config name is empty");
            }

            if (authoring.x <= 0 || authoring.y <= 0)
            {
                throw new InvalidOperationException($"{nameof(SlotConfigAuthoring)} size is invalid: {authoring.x}x{authoring.y}");
            }

            if (string.IsNullOrWhiteSpace(resolvedPrefabPath))
            {
                throw new InvalidOperationException($"{nameof(SlotConfigAuthoring)} prefab path is empty");
            }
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

        /// <summary>
        /// 按 Excel 可识别格式输出布尔值
        /// </summary>
        /// <param name="value">布尔值</param>
        /// <returns>布尔文本</returns>
        private static string FormatBool(bool value)
        {
            return value ? "TRUE" : "FALSE";
        }
    }
}
