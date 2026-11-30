using UnityEngine;

namespace ET.Client
{
    /// <summary>
    /// Slot 预制体配置导出标记
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class SlotConfigAuthoring : PuzzlePrefabAuthoring
    {
        public int x = 1;

        public int y = 1;

        public bool allowPlace = true;

#if UNITY_EDITOR
        /// <summary>
        /// 编辑器重置时按对象名补齐易推断字段
        /// </summary>
        protected override void Reset()
        {
            base.Reset();
            x = 1;
            y = 1;
            allowPlace = true;
        }
#endif
    }
}
