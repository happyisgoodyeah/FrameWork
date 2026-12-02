using UnityEngine;
using YIUIFramework;

namespace ET.Client
{
    /// <summary>
    /// 图鉴拼图条目的展示与点击
    /// </summary>
    [FriendOf(typeof(ArchiveItemComponent))]
    public static partial class ArchiveItemComponentSystem
    {
        /// <summary>让条目和留白都以未选中状态初始化</summary>
        [EntitySystem]
        private static void YIUIInitialize(this ArchiveItemComponent self)
        {
            self.SetSelected(false);
        }

        /// <summary>释放条目持有的拼图配置并清空解锁状态</summary>
        [EntitySystem]
        private static void Destroy(this ArchiveItemComponent self)
        {
            self.PuzzleConfig = null;
            self.IsUnlocked = false;
        }

        /// <summary>绑定拼图配置和主图，并根据解锁状态展示剪影或原图</summary>
        /// <param name="self">图鉴条目</param>
        /// <param name="config">拼图配置</param>
        /// <param name="sprite">拼图主图</param>
        /// <param name="isUnlocked">拼图是否已解锁</param>
        public static void BindPuzzle(this ArchiveItemComponent self, PuzzleConfig config, Sprite sprite, bool isUnlocked)
        {
            self.PuzzleConfig = config;
            self.IsUnlocked = isUnlocked;
            self.u_ComU_NameText.SetText(self.GetDisplayName());
            self.u_ComU_PuzzleImage.sprite = sprite;
            self.u_ComU_PuzzleImage.color = isUnlocked ? Color.white : Color.black;
            self.u_ComU_PuzzleImage.preserveAspect = true;
        }

        /// <summary>获取图鉴列表和详情共用的拼图名称</summary>
        public static string GetDisplayName(this ArchiveItemComponent self)
        {
            return self.IsUnlocked ? self.PuzzleConfig.Name : "？？？";
        }

        /// <summary>切换条目的选中背景</summary>
        public static void SetSelected(this ArchiveItemComponent self, bool selected)
        {
            self.u_ComU_Select.gameObject.SetActive(selected);
        }

        /// <summary>响应有效条目的点击并通知图鉴视图</summary>
        [YIUIInvoke(ArchiveItemComponent.OnEventU_ButtonClickInvoke)]
        private static ETTask OnEventU_ButtonClickInvoke(this ArchiveItemComponent self)
        {
            if (self.PuzzleConfig == null)
            {
                return ETTask.CompletedTask;
            }

            return self.DynamicEvent(self.Root(), new ArchiveItemSelected { Item = self });
        }
    }
}
