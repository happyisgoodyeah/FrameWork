using System;
using UnityEditor;

namespace ET.Client
{
    internal static class PuzzleAuthoringEditorHelper
    {
        /// <summary>根据对象名称与资源路径填写尚未指定的标记字段</summary>
        public static void ApplyInferredDefaults(PuzzlePrefabAuthoring authoring, string prefabPath)
        {
            Undo.RecordObject(authoring, "应用配表标记默认值");
            if (authoring.configId <= 0)
            {
                int inferredId = authoring.InferConfigId();
                if (inferredId > 0) authoring.configId = inferredId;
            }
            if (string.IsNullOrWhiteSpace(authoring.configName)) authoring.configName = authoring.gameObject.name;
            if (string.IsNullOrWhiteSpace(authoring.prefabPathOverride)) authoring.prefabPathOverride = prefabPath;
            if (PrefabUtility.IsPartOfPrefabInstance(authoring))
            {
                PrefabUtility.RecordPrefabInstancePropertyModifications(authoring);
            }
            EditorUtility.SetDirty(authoring);
        }

        /// <summary>
        /// 优先采用标记填写的路径，否则从所属预制体推导配置路径
        /// </summary>
        /// <param name="authoring">目标预制体标记</param>
        /// <returns>配表使用的资源路径</returns>
        public static string ResolvePrefabPath(PuzzlePrefabAuthoring authoring)
        {
            string prefabPathOverride = authoring.prefabPathOverride;
            if (!string.IsNullOrWhiteSpace(prefabPathOverride))
            {
                return NormalizeAssetPath(prefabPathOverride);
            }

            string assetPath = AssetDatabase.GetAssetPath(authoring.gameObject);
            if (string.IsNullOrWhiteSpace(assetPath))
            {
                UnityEngine.Object prefabSource = PrefabUtility.GetCorrespondingObjectFromSource(authoring.gameObject);
                assetPath = AssetDatabase.GetAssetPath(prefabSource);
            }

            return NormalizeAssetPath(assetPath);
        }

        /// <summary>
        /// 将游戏预制体路径转换为配置使用的目录相对路径
        /// </summary>
        /// <param name="assetPath">Unity 资源路径</param>
        /// <returns>配置资源相对路径</returns>
        public static string NormalizeAssetPath(string assetPath)
        {
            if (string.IsNullOrWhiteSpace(assetPath))
            {
                return string.Empty;
            }

            string normalizedPath = assetPath.Trim().Replace('\\', '/');
            const string resourceRoot = "Packages/cn.etetet.gameplay/Resources/Prefab/";
            if (normalizedPath.StartsWith(resourceRoot, StringComparison.Ordinal))
            {
                normalizedPath = normalizedPath.Substring(resourceRoot.Length);
            }

            const string prefabExtension = ".prefab";
            if (normalizedPath.EndsWith(prefabExtension, StringComparison.OrdinalIgnoreCase))
            {
                normalizedPath = normalizedPath.Substring(0, normalizedPath.Length - prefabExtension.Length);
            }

            return normalizedPath.TrimStart('/');
        }
    }
}
