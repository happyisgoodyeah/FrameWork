using System;
using UnityEngine;
using YIUIFramework;
using System.Collections.Generic;

namespace ET.Client
{
    /// <summary>
    /// 关卡内视图逻辑
    /// </summary>
    [FriendOf(typeof(GameViewComponent))]
    public static partial class GameViewComponentSystem
    {
        /// <summary>
        /// 绑定提示和重开操作，并创建不拦截输入的关卡主题挂点
        /// </summary>
        /// <param name="self">关卡内视图</param>
        [EntitySystem]
        private static void YIUIInitialize(this GameViewComponent self)
        {
            self.u_ComU_HintBtn.onClick.AddListener(self.ShowHint);
            GameMainPanelPanelComponentSystem.BindNavigationButton(self, self.u_ComU_RestartBtn, self.RestartCurrentLevel);
            GameObject themeRoot = new GameObject("ThemeUIRoot", typeof(RectTransform), typeof(CanvasGroup));
            themeRoot.layer = self.UIBase.OwnerGameObject.layer;
            self.ThemeUIRoot = themeRoot.GetComponent<RectTransform>();
            self.ThemeUIRoot.SetParent(self.UIBase.OwnerRectTransform, false);
            self.ThemeUIRoot.anchorMin = Vector2.zero;
            self.ThemeUIRoot.anchorMax = Vector2.one;
            self.ThemeUIRoot.offsetMin = Vector2.zero;
            self.ThemeUIRoot.offsetMax = Vector2.zero;
            self.ThemeUIRoot.SetAsFirstSibling();
            CanvasGroup canvasGroup = themeRoot.GetComponent<CanvasGroup>();
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;
            self.ThemeLevelView = default;
        }

        /// <summary>
        /// 解除提示按钮监听，释放当前视图承载的主题 UI 和动态挂点
        /// </summary>
        /// <param name="self">关卡内视图</param>
        [EntitySystem]
        private static void Destroy(this GameViewComponent self)
        {
            if (self.u_ComU_HintBtn != null) self.u_ComU_HintBtn.onClick.RemoveListener(self.ShowHint);
            LevelView levelView = self.ThemeLevelView;
            if (levelView != null) levelView.ReleaseUI();
            if (self.ThemeUIRoot != null) UnityEngine.Object.Destroy(self.ThemeUIRoot.gameObject);
            self.ThemeUIRoot = null;
            self.ThemeLevelView = default;
        }

        /// <summary>
        /// 在关卡就绪后显示本关的主题
        /// </summary>
        /// <param name="self">关卡内视图</param>
        /// <returns>是否打开成功</returns>
        [EntitySystem]
        private static async ETTask<bool> YIUIOpen(this GameViewComponent self)
        {
            Grid grid = self.Root().CurrentScene().GetGrid();
            if (grid == null || !grid.IsReady)
            {
                throw new InvalidOperationException("打开关卡 UI 前必须完成关卡创建");
            }
            self.ShowLevelTheme(grid);
            await ETTask.CompletedTask;
            return true;
        }

        /// <summary>
        /// 将当前棋盘的主题挂到关卡视图，供初次进入和重开时复用。
        /// </summary>
        private static void ShowLevelTheme(this GameViewComponent self, Grid grid)
        {
            LevelView levelView = grid.GetComponent<LevelView>();
            levelView.ShowUI(self.ThemeUIRoot);
            self.ThemeLevelView = levelView;
        }

        /// <summary>向当前棋盘请求落点虚影，需要调整摆法时由棋盘同步标记原拼图。</summary>
        private static void ShowHint(this GameViewComponent self)
        {
            self.Root().CurrentScene()?.GetGrid()?.ShowPuzzleHint();
        }

        /// <summary>
        /// 用当前关卡配置重建棋盘，创建成功后在原视图继续游戏。加载失败时回到选关页。
        /// </summary>
        private static async ETTask RestartCurrentLevel(this GameViewComponent self)
        {
            Scene scene = self.Root().CurrentScene();
            Grid grid = scene?.GetGrid();
            if (grid == null) return;

            EntityRef<GameViewComponent> selfRef = self;
            try
            {
                grid = await PuzzleLevelRuntimeHelper.StartLevelAsync(scene, grid.GridConfigId);
            }
            catch (Exception exception)
            {
                Log.Error(exception);
                self = selfRef;
                if (self != null)
                {
                    await self.YIUIRoot().OpenPanelAsync<GameMainPanelPanelComponent, EGameMainPanelPanelViewEnum>(EGameMainPanelPanelViewEnum.SelectLevelView);
                }
                return;
            }

            self = selfRef;
            if (self != null && grid != null) self.ShowLevelTheme(grid);
        }

        #region YIUIEvent开始

        /// <summary>
        /// 响应返回按钮并退出当前关卡
        /// </summary>
        /// <param name="self">关卡内视图</param>
        [YIUIInvoke(GameViewComponent.OnEventBackBtnClickInvoke)]
        private static async ETTask OnEventBackBtnClickInvoke(this GameViewComponent self)
        {
            PuzzleLevelRuntimeHelper.ClearCurrentLevel(self.Root().CurrentScene());
            await self.YIUIRoot().OpenPanelAsync<GameMainPanelPanelComponent, EGameMainPanelPanelViewEnum>(EGameMainPanelPanelViewEnum.SelectLevelView);
        }

        #endregion YIUIEvent结束
    }
}
