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
        /// 为棋盘格加载预制体和障碍配置图片，为拼图格绑定现有节点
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
            Sprite obstacleSprite = null;
            if (slot.IsGridSlot())
            {
                SlotConfig slotConfig = PuzzleCoreHelper.GetSlotConfig(slot.SlotConfigId);
                string assetLocation = ResourceLocationHelper.ToAssetLocation(slotConfig.PrefabPath);
                prefab = await scene.GetComponent<ResourcesLoaderComponent>().LoadAssetAsync<GameObject>(assetLocation);
                slot = slotRef;
                if (slot == null || slot.GetComponent<SlotView>() != null)
                {
                    return;
                }

                if (slot.IsBlocked())
                {
                    if (string.IsNullOrWhiteSpace(slotConfig.SpritePath))
                    {
                        throw new UnityException($"障碍格 {slotConfig.Id} 缺少 SpritePath");
                    }

                    obstacleSprite = await slot.Scene().GetComponent<ResourcesLoaderComponent>().LoadAssetAsync<Sprite>(slotConfig.SpritePath);
                    if (obstacleSprite == null)
                    {
                        throw new UnityException($"障碍格 {slotConfig.Id} 无法加载图片: {slotConfig.SpritePath}");
                    }
                }
            }

            slot = slotRef;
            if (slot == null || slot.GetComponent<SlotView>() != null)
            {
                return;
            }

            slot.AddComponent<SlotView, GameObject, Sprite>(prefab, obstacleSprite);
        }
    }
}
