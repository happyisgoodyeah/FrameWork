using System.Globalization;
using UnityEngine;

namespace ET.Client
{
    /// <summary>保存拼图配表标记共用的预制体字段</summary>
    public abstract class PuzzlePrefabAuthoring : MonoBehaviour
    {
        public int configId;
        public string configName;
        public string prefabPathOverride;
        public bool includeLubanMarkerColumn = true;

#if UNITY_EDITOR
        /// <summary>重置时按预制体名称初始化配表标识</summary>
        protected virtual void Reset()
        {
            configId = InferConfigId();
            configName = gameObject.name;
            includeLubanMarkerColumn = true;
        }

        /// <summary>
        /// 从名称末尾解析数字
        /// </summary>
        /// <returns>末尾数字，不存在时返回 0</returns>
        public int InferConfigId()
        {
            string name = gameObject.name;
            if (string.IsNullOrWhiteSpace(name))
            {
                return 0;
            }

            int startIndex = name.Length;
            while (startIndex > 0 && char.IsDigit(name[startIndex - 1]))
            {
                --startIndex;
            }

            if (startIndex == name.Length)
            {
                return 0;
            }

            string numberText = name.Substring(startIndex);
            return int.TryParse(numberText, NumberStyles.Integer, CultureInfo.InvariantCulture, out int value) ? value : 0;
        }
#endif
    }
}
