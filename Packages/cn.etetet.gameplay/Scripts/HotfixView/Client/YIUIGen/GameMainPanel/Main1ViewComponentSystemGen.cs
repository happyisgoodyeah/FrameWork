using System;
using UnityEngine;
using YIUIFramework;
using System.Collections.Generic;

namespace ET.Client
{
    /// <summary>
    /// 由YIUI工具自动创建 请勿修改
    /// </summary>
    [FriendOf(typeof(YIUIChild))]
    [FriendOf(typeof(YIUIWindowComponent))]
    [FriendOf(typeof(YIUIViewComponent))]
    [EntitySystemOf(typeof(Main1ViewComponent))]
    public static partial class Main1ViewComponentSystem
    {
        [EntitySystem]
        private static void Awake(this Main1ViewComponent self)
        {
        }

        [EntitySystem]
        private static void YIUIBind(this Main1ViewComponent self)
        {
            self.UIBind();
        }

        private static void UIBind(this Main1ViewComponent self)
        {
            self.u_UIBase = self.GetParent<YIUIChild>();
            self.u_UIWindow = self.UIBase.GetComponent<YIUIWindowComponent>();
            self.u_UIView = self.UIBase.GetComponent<YIUIViewComponent>();
            self.UIWindow.WindowOption = EWindowOption.BanOpenTween|EWindowOption.BanCloseTween;
            self.UIView.ViewWindowType = EViewWindowType.View;
            self.UIView.StackOption = EViewStackOption.VisibleTween;

            self.u_ComArchiveEnterBtnButton = self.UIBase.ComponentTable.FindComponent<UnityEngine.UI.Button>("u_ComArchiveEnterBtnButton");
            self.u_ComExitBtnButton = self.UIBase.ComponentTable.FindComponent<UnityEngine.UI.Button>("u_ComExitBtnButton");
            self.u_ComU_SettingsBtn = self.UIBase.ComponentTable.FindComponent<UnityEngine.UI.Button>("u_ComU_SettingsBtn");
            self.u_ComU_PlayGameBtn = self.UIBase.ComponentTable.FindComponent<UnityEngine.UI.Button>("u_ComU_PlayGameBtn");

        }
    }
}
