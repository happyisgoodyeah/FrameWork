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
    [EntitySystemOf(typeof(CompletionViewComponent))]
    public static partial class CompletionViewComponentSystem
    {
        [EntitySystem]
        private static void Awake(this CompletionViewComponent self)
        {
        }

        [EntitySystem]
        private static void YIUIBind(this CompletionViewComponent self)
        {
            self.UIBind();
        }

        private static void UIBind(this CompletionViewComponent self)
        {
            self.u_UIBase = self.GetParent<YIUIChild>();
            self.u_UIWindow = self.UIBase.GetComponent<YIUIWindowComponent>();
            self.u_UIView = self.UIBase.GetComponent<YIUIViewComponent>();
            self.UIWindow.WindowOption = EWindowOption.BanOpenTween|EWindowOption.BanCloseTween;
            self.UIView.ViewWindowType = EViewWindowType.View;
            self.UIView.StackOption = EViewStackOption.VisibleTween;

            self.u_ComU_LevelText = self.UIBase.ComponentTable.FindComponent<TMPro.TextMeshProUGUI>("u_ComU_LevelText");
            self.u_ComU_SelectBtn = self.UIBase.ComponentTable.FindComponent<UnityEngine.UI.Button>("u_ComU_SelectBtn");
            self.u_ComU_PreviousBtn = self.UIBase.ComponentTable.FindComponent<UnityEngine.UI.Button>("u_ComU_PreviousBtn");
            self.u_ComU_RestartBtn = self.UIBase.ComponentTable.FindComponent<UnityEngine.UI.Button>("u_ComU_RestartBtn");
            self.u_ComU_NextBtn = self.UIBase.ComponentTable.FindComponent<UnityEngine.UI.Button>("u_ComU_NextBtn");

        }
    }
}
