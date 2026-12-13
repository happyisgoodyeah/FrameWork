using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using YIUIFramework;

namespace ET.Client
{
    /// <summary>
    /// 图鉴存档读取、列表刷新与拼图详情展示
    /// </summary>
    [FriendOf(typeof(ArchiveViewComponent))]
    [FriendOf(typeof(ArchiveItemContentComponent))]
    [FriendOf(typeof(ArchiveItemComponent))]
    public static partial class ArchiveViewComponentSystem
    {
        /// <summary>绑定返回按钮并初始化图鉴列表及竖直滚动</summary>
        [EntitySystem]
        private static void YIUIInitialize(this ArchiveViewComponent self)
        {
            self.Contents = new List<EntityRef<ArchiveItemContentComponent>>();
            GameMainPanelPanelComponentSystem.BindNavigationButton(self, self.u_ComU_BackButton, self.ReturnToMainMenu);
            self.ScrollRect = self.UIBase.OwnerGameObject.GetComponentInChildren<ScrollRect>(true);
            self.ScrollRect.horizontal = false;
            self.SelectItem(null);
        }

        /// <summary>释放列表、滚动容器及选中条目的引用</summary>
        [EntitySystem]
        private static void Destroy(this ArchiveViewComponent self)
        {
            self.Contents.Clear();
            self.ScrollRect = null;
            self.SelectedItem = default;
        }

        /// <summary>按配置顺序加载全部拼图，并从当前存档读取解锁状态</summary>
        /// <returns>存档与拼图数据就绪时返回 true</returns>
        [EntitySystem]
        private static async ETTask<bool> YIUIOpen(this ArchiveViewComponent self)
        {
            EntityRef<ArchiveViewComponent> selfRef = self;
            SaveDataRoot saveData = await GameplaySaveHelper.LoadGameplaySaveAsync(self.Root().GetComponent<SaveManagerComponent>());
            self = selfRef;
            if (self == null || saveData == null)
            {
                return false;
            }

            HashSet<int> unlockedIds = new HashSet<int>(saveData.GetComponent<PuzzleArchiveSaveDataComponent>().UnlockedPuzzleIds);
            List<PuzzleConfig> configs = PuzzleConfigCategory.Instance.DataList;
            ResourcesLoaderComponent loader = self.Root().GetComponent<ResourcesLoaderComponent>();
            var puzzles = new (PuzzleConfig Config, Sprite Sprite, bool IsUnlocked)[configs.Count];
            int unlockedCount = 0;
            for (int i = 0; i < configs.Count; ++i)
            {
                PuzzleConfig config = configs[i];
                Sprite sprite = await LoadPuzzleSpriteAsync(loader, config);
                self = selfRef;
                if (self == null)
                {
                    return false;
                }

                bool isUnlocked = unlockedIds.Contains(config.Id);
                puzzles[i] = (config, sprite, isUnlocked);
                unlockedCount += isUnlocked ? 1 : 0;
            }

            self.RefreshArchive(puzzles, unlockedCount);
            return true;
        }

        /// <summary>读取玩法预制体的主图供图鉴列表与详情共用</summary>
        /// <param name="loader">根场景的资源加载组件</param>
        /// <param name="config">图鉴条目对应的拼图配置</param>
        /// <returns>拼图预制体中的主图</returns>
        private static async ETTask<Sprite> LoadPuzzleSpriteAsync(ResourcesLoaderComponent loader, PuzzleConfig config)
        {
            string location = ResourceLocationHelper.ToAssetLocation(config.PrefabPath);
            GameObject prefab = await loader.LoadAssetAsync<GameObject>(location);
            if (prefab == null)
            {
                throw new InvalidOperationException($"图鉴拼图预制体加载失败：{location}");
            }

            Sprite sprite = PuzzleViewSystem.ResolveSpriteRenderer(prefab.transform, prefab.transform.Find("VisualRoot"))?.sprite;
            if (sprite == null)
            {
                throw new InvalidOperationException($"图鉴拼图预制体缺少主图：{location}");
            }

            return sprite;
        }

        /// <summary>填充图鉴列表，将收集标记均分到每行最多十二个的布局中，并显示选中条目。</summary>
        /// <param name="puzzles">图鉴中展示的全部拼图数据</param>
        /// <param name="unlockedCount">当前存档已解锁的图鉴条目数</param>
        private static void RefreshArchive(this ArchiveViewComponent self, IReadOnlyList<(PuzzleConfig Config, Sprite Sprite, bool IsUnlocked)> puzzles,
                int unlockedCount)
        {
            const int capacity = ArchiveItemContentComponent.Capacity;
            int rowCount = (puzzles.Count + capacity - 1) / capacity;
            while (self.Contents.Count < rowCount)
            {
                ArchiveItemContentComponent content = YIUIFactory.Instantiate<ArchiveItemContentComponent>(self.Scene(), self, self.ScrollRect.content);
                self.Contents.Add(content);
            }

            for (int i = 0; i < self.Contents.Count; ++i)
            {
                ArchiveItemContentComponent content = self.Contents[i];
                content.UIBase.SetActive(i < rowCount);
                if (i < rowCount)
                {
                    content.Fill(puzzles, i * capacity);
                }
            }

            const int maxMarkersPerRow = 12;
            int markerRows = Math.Max(1, (puzzles.Count + maxMarkersPerRow - 1) / maxMarkersPerRow);
            int markerColumns = (puzzles.Count + markerRows - 1) / markerRows;
            self.u_ComU_CollectionMarkers.SetMarkers(puzzles.Count, 0, unlockedCount, markerColumns);
            ArchiveItemContentComponent firstContent = rowCount > 0 ? self.Contents[0].Entity : null;
            self.SelectItem(firstContent?.Items[0].Entity);
            self.ScrollRect.StopMovement();
            LayoutRebuilder.ForceRebuildLayoutImmediate(self.ScrollRect.content);
            self.ScrollRect.verticalNormalizedPosition = 1f;
        }

        /// <summary>接收属于当前图鉴视图的条目点击事件</summary>
        [EntitySystem]
        private static async ETTask DynamicEvent(this ArchiveViewComponent self, ArchiveItemSelected args)
        {
            ArchiveItemComponent item = args.Item;
            if (item != null && item.UIBase.GetParent<ArchiveItemContentComponent>().UIBase.GetParent<ArchiveViewComponent>() == self)
            {
                self.SelectItem(item);
            }

            await ETTask.CompletedTask;
        }

        /// <summary>切换图鉴详情，用占格图或锁标记表达状态，将拼图预览限制在中央区域。</summary>
        /// <param name="self">图鉴视图。</param>
        /// <param name="item">选中的图鉴条目，传入 null 时隐藏详情。</param>
        private static void SelectItem(this ArchiveViewComponent self, ArchiveItemComponent item)
        {
            self.SelectedItem.Entity?.SetSelected(false);
            self.SelectedItem = EntityRefHelper.GetEntityRefSafety(item);
            self.u_ComU_SelectPuzzleImage.transform.parent.gameObject.SetActive(item != null);
            if (item == null)
            {
                return;
            }

            item.SetSelected(true);
            Image previewImage = self.u_ComU_SelectPuzzleImage;
            previewImage.sprite = item.u_ComU_PuzzleImage.sprite;
            previewImage.color = item.u_ComU_PuzzleImage.color;

            // Image 已在预览框内等比适配，配置尺寸较小时再缩小到目标大小。
            Rect previewArea = previewImage.rectTransform.rect;
            Vector2 nativeSize = previewImage.sprite.rect.size / previewImage.pixelsPerUnit;
            float fitScale = Mathf.Min(previewArea.width / nativeSize.x, previewArea.height / nativeSize.y);
            float scale = Mathf.Clamp01(item.PuzzleConfig.ArchivePreviewScale / fitScale);
            previewImage.rectTransform.localScale = Vector3.one * scale;

            self.u_ComU_Footprint.gameObject.SetActive(item.IsUnlocked);
            self.u_ComU_LockedIcon.gameObject.SetActive(!item.IsUnlocked);
            if (item.IsUnlocked) PuzzleIconHelper.ShowPiece(self.u_ComU_Footprint, item.PuzzleConfig);
        }

        /// <summary>在当前主面板内从图鉴返回主菜单</summary>
        private static async ETTask ReturnToMainMenu(this ArchiveViewComponent self)
        {
            GameMainPanelPanelComponent panel = self.UIBase.GetParent<GameMainPanelPanelComponent>();
            await panel.UIPanel.OpenViewAsync<Main1ViewComponent>();
        }
    }
}
