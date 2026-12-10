using System;
using System.Globalization;

namespace ET.Client
{
    /// <summary>展示保存成功的关卡，处理重玩、相邻关卡和选关导航。</summary>
    [FriendOf(typeof(CompletionViewComponent))]
    public static partial class CompletionViewComponentSystem
    {
        /// <summary>为页面按钮绑定导航操作。缓存的页面只绑定一次。</summary>
        [EntitySystem]
        private static void YIUIInitialize(this CompletionViewComponent self)
        {
            GameMainPanelPanelComponentSystem.BindNavigationButton(self, self.u_ComU_PreviousBtn, async () => await self.EnterLevel(-1));
            GameMainPanelPanelComponentSystem.BindNavigationButton(self, self.u_ComU_RestartBtn, async () => await self.EnterLevel(0));
            GameMainPanelPanelComponentSystem.BindNavigationButton(self, self.u_ComU_NextBtn, async () => await self.EnterLevel(1));
            GameMainPanelPanelComponentSystem.BindNavigationButton(self, self.u_ComU_SelectBtn, self.ReturnToSelect);
        }

        /// <summary>显示与选关页一致的关卡序号，按存档更新按钮并播放通关铃声。</summary>
        [EntitySystem]
        private static async ETTask<bool> YIUIOpen(this CompletionViewComponent self)
        {
            Grid grid = self.Root().CurrentScene()?.GetGrid();
            if (grid == null || !grid.CompletionPublished) return false;

            self.CompletedGrid = grid;
            GridConfigCategory configs = GridConfigCategory.Instance;
            int levelNumber = configs.DataList.IndexOf(configs.Get(grid.GridConfigId)) + 1;
            self.u_ComU_LevelText.SetText(levelNumber.ToString(CultureInfo.InvariantCulture));
            self.u_ComU_PreviousBtn.interactable = self.GetAvailableLevelId(grid, -1) > 0;
            self.u_ComU_NextBtn.interactable = self.GetAvailableLevelId(grid, 1) > 0;
            (self.u_ComU_NextBtn.interactable ? self.u_ComU_NextBtn : self.u_ComU_RestartBtn).Select();
            AudioMgr.Inst.Play2DAudio(nameof(EAudioKeys.LevelComplete), isConfig: true);
            await ETTask.CompletedTask;
            return true;
        }

        /// <summary>查找相对本关的目标，只有已解锁的关卡才可从通关页进入。</summary>
        /// <param name="self">当前通关页。</param>
        /// <param name="grid">本次通关对应的棋盘。</param>
        /// <param name="offset">上一关、本关、下一关分别为 -1、0、1。</param>
        /// <returns>可进入的关卡配置 ID，无可用目标时为 0。</returns>
        private static int GetAvailableLevelId(this CompletionViewComponent self, Grid grid, int offset)
        {
            int target = LevelProgressSaveDataComponentSystem.GetLevelConfigIdAtOffset(grid.GridConfigId, offset);
            var progress = GameplaySaveHelper.GetCurrentLevelProgress(self.Root().GetComponent<SaveManagerComponent>());
            return target > 0 && progress != null && progress.IsLevelUnlocked(target) ? target : 0;
        }

        /// <summary>释放本次展示的棋盘并从配置创建目标关卡。创建失败时回到选关页。</summary>
        /// <param name="self">当前通关页。</param>
        /// <param name="offset">相对已完成关卡的行数，0 表示重新开始。</param>
        private static async ETTask EnterLevel(this CompletionViewComponent self, int offset)
        {
            Grid completed = self.CompletedGrid;
            if (completed == null) return;
            int target = self.GetAvailableLevelId(completed, offset);
            if (target == 0) return;

            Scene scene = completed.Scene();
            EntityRef<Scene> sceneRef = scene;
            EntityRef<CompletionViewComponent> selfRef = self;
            // 同步交出本次棋盘，使连续点击的其他按钮在首次 await 前就失效。
            self.CompletedGrid = default;
            completed.Dispose();
            Grid next = null;
            try
            {
                next = await PuzzleLevelRuntimeHelper.StartLevelAsync(scene, target);
            }
            catch (Exception exception)
            {
                Log.Error(exception);
            }

            self = selfRef;
            scene = sceneRef;
            if (self == null || scene == null || scene.GetGrid() != next || !self.UIBase.ActiveSelf) return;
            var destination = next != null ? EGameMainPanelPanelViewEnum.GameView : EGameMainPanelPanelViewEnum.SelectLevelView;
            await self.YIUIRoot().OpenPanelAsync<GameMainPanelPanelComponent, EGameMainPanelPanelViewEnum>(destination);
        }

        /// <summary>主动离开通关页，清理完成的棋盘并显示已更新的选关列表。</summary>
        private static async ETTask ReturnToSelect(this CompletionViewComponent self)
        {
            Grid completed = self.CompletedGrid;
            if (completed == null) return;
            self.CompletedGrid = default;
            completed.Dispose();
            await self.YIUIRoot().OpenPanelAsync<GameMainPanelPanelComponent, EGameMainPanelPanelViewEnum>(EGameMainPanelPanelViewEnum.SelectLevelView);
        }

        /// <summary>移除页面缓存的棋盘引用，棋盘本身由当前关卡场景管理。</summary>
        [EntitySystem]
        private static void Destroy(this CompletionViewComponent self)
        {
            self.CompletedGrid = default;
        }
    }
}
