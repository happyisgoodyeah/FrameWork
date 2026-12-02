using UnityEngine;

namespace ET.Client
{
    /// <summary>
    /// Slot 数据实体创建完成后，为其创建对应的 SlotView。
    /// </summary>
    [Event(SceneType.Current)]
    public class AfterCreateSlot_CreateSlotView : AEvent<Scene, AfterCreateSlot>
    {
        /// <summary>
        /// 为棋盘格加载配置的预制体，为拼图格绑定现有节点
        /// </summary>
        protected override async ETTask Run(Scene scene, AfterCreateSlot args)
        {
            Slot slot = args.Slot;
            if (scene.IsDisposed || slot == null || slot.IsDisposed || slot.GetComponent<SlotView>() != null)
            {
                return;
            }

            EntityRef<Slot> slotRef = slot;
            GameObject prefab = null;
            if (slot.IsGridSlot())
            {
                SlotConfig slotConfig = SlotConfigCategory.Instance.Get(slot.SlotConfigId);
                string assetLocation = ResourceLocationHelper.ToAssetLocation(slotConfig.PrefabPath);
                prefab = await scene.GetComponent<ResourcesLoaderComponent>().LoadAssetAsync<GameObject>(assetLocation);
            }

            slot = slotRef;
            if (slot == null || slot.GetComponent<SlotView>() != null)
            {
                return;
            }

            slot.AddComponent<SlotView, GameObject>(prefab);
        }
    }
}
