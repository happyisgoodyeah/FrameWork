using System;
using UnityEngine;
using YIUIFramework;
using System.Collections.Generic;

namespace ET.Client
{
    /// <summary>
    /// 设置视图逻辑
    /// </summary>
    [FriendOf(typeof(SettingsViewComponent))]
    public static partial class SettingsViewComponentSystem
    {
        /// <summary>
        /// 初始化设置视图
        /// </summary>
        /// <param name="self">设置视图</param>
        [EntitySystem]
        private static void YIUIInitialize(this SettingsViewComponent self)
        {
        }

        /// <summary>
        /// 销毁设置视图
        /// </summary>
        /// <param name="self">设置视图</param>
        [EntitySystem]
        private static void Destroy(this SettingsViewComponent self)
        {
        }

        /// <summary>
        /// 打开设置视图
        /// </summary>
        /// <param name="self">设置视图</param>
        /// <returns>是否打开成功</returns>
        [EntitySystem]
        private static async ETTask<bool> YIUIOpen(this SettingsViewComponent self)
        {
            await ETTask.CompletedTask;
            return true;
        }

        #region YIUIEvent开始

        /// <summary>
        /// 响应返回按钮并打开主菜单
        /// </summary>
        /// <param name="self">设置视图</param>
        [YIUIInvoke(SettingsViewComponent.OnEventBackBtnClickInvoke)]
        private static async ETTask OnEventBackBtnClickInvoke(this SettingsViewComponent self)
        {
            await self.YIUIRoot().OpenPanelAsync<GameMainPanelPanelComponent, EGameMainPanelPanelViewEnum>(EGameMainPanelPanelViewEnum.Main1View);
        }

        
        [YIUIInvoke(SettingsViewComponent.OnEventSliderChangeInvoke)]
        private static void OnEventSliderChangeInvoke(this SettingsViewComponent self, float audioSliderValue)
        {
            AudioSystem.SetVolume((int)EAudioType.BGM , audioSliderValue);
        }
        
        /// <summary>
        /// 按滑动条的值调整音效音量
        /// </summary>
        /// <param name="self">设置视图</param>
        /// <param name="volume">音效音量倍率，范围为 0 到 1</param>
        [YIUIInvoke(SettingsViewComponent.OnEventAudioEffectEventSliderChangeInvoke)]
        private static void OnEventAudioEffectEventSliderChangeInvoke(this SettingsViewComponent self, float volume)
        {
            AudioSystem.SetVolume((int)EAudioType.Sound, volume);
        }
        #endregion YIUIEvent结束
        
        
    }
}
