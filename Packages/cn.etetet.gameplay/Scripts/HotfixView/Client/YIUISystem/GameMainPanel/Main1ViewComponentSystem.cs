using System;
using UnityEngine;
using YIUIFramework;
using System.Collections.Generic;

namespace ET.Client
{
    /// <summary>
    /// 主菜单按钮逻辑
    /// </summary>
    [FriendOf(typeof(Main1ViewComponent))]
    [FriendOf(typeof(GameMainPanelPanelComponent))]
    public static partial class Main1ViewComponentSystem
    {
        /// <summary>
        /// 初始化主菜单按钮的点击监听
        /// </summary>
        /// <param name="self">主菜单视图</param>
        [EntitySystem]
        private static void YIUIInitialize(this Main1ViewComponent self)
        {
            GameMainPanelPanelComponentSystem.BindNavigationButton(self, self.u_ComU_PlayGameBtn, self.OpenLevelSelect);
            GameMainPanelPanelComponentSystem.BindNavigationButton(self, self.u_ComU_SettingsBtn, self.OpenSettings);
            GameMainPanelPanelComponentSystem.BindNavigationButton(self, self.u_ComArchiveEnterBtnButton, self.OpenArchive);
            GameMainPanelPanelComponentSystem.BindNavigationButton(self, self.u_ComExitBtnButton, self.ExitGame);
        }

        /// <summary>
        /// 销毁主菜单视图
        /// </summary>
        /// <param name="self">主菜单视图</param>
        [EntitySystem]
        private static void Destroy(this Main1ViewComponent self)
        {
        }

        /// <summary>
        /// 打开主菜单视图
        /// </summary>
        /// <param name="self">主菜单视图</param>
        /// <returns>是否打开成功</returns>
        [EntitySystem]
        private static async ETTask<bool> YIUIOpen(this Main1ViewComponent self)
        {
            await ETTask.CompletedTask;
            return true;
        }

        /// <summary>
        /// 打开关卡选择视图
        /// </summary>
        /// <param name="self">主菜单视图</param>
        private static async ETTask OpenLevelSelect(this Main1ViewComponent self)
        {
            await self.YIUIRoot().OpenPanelAsync<GameMainPanelPanelComponent, EGameMainPanelPanelViewEnum>(EGameMainPanelPanelViewEnum.SelectLevelView);
        }

        /// <summary>
        /// 打开设置视图
        /// </summary>
        /// <param name="self">主菜单视图</param>
        private static async ETTask OpenSettings(this Main1ViewComponent self)
        {
            await self.YIUIRoot().OpenPanelAsync<GameMainPanelPanelComponent, EGameMainPanelPanelViewEnum>(EGameMainPanelPanelViewEnum.SettingsView);
        }

        /// <summary>
        /// 在当前主面板内打开图鉴视图
        /// </summary>
        /// <param name="self">主菜单视图</param>
        private static async ETTask OpenArchive(this Main1ViewComponent self)
        {
            GameMainPanelPanelComponent panel = self.UIBase.GetParent<GameMainPanelPanelComponent>();
            await panel.UIPanel.OpenViewAsync<ArchiveViewComponent>();
        }

        /// <summary>
        /// 退出当前游戏运行
        /// </summary>
        /// <param name="self">主菜单视图</param>
        private static async ETTask ExitGame(this Main1ViewComponent self)
        {
#if UNITY_EDITOR
            Log.Info("test");
            Log.Error("test");
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
            await ETTask.CompletedTask;
        }
    }
}
