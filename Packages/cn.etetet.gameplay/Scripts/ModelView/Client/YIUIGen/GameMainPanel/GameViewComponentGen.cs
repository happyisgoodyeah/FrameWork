using System;
using UnityEngine;
using YIUIFramework;
using System.Collections.Generic;

namespace ET.Client
{

    /// <summary>
    /// 由YIUI工具自动创建 请勿修改
    /// </summary>
    [YIUI(EUICodeType.View)]
    [ComponentOf(typeof(YIUIChild))]
    public partial class GameViewComponent : Entity, IDestroy, IAwake, IYIUIBind, IYIUIInitialize, IYIUIOpen
    {
        public const string PkgName = "GameMainPanel";
        public const string ResName = "GameView";

        public EntityRef<YIUIChild> u_UIBase;
        public YIUIChild UIBase => u_UIBase;
        public EntityRef<YIUIWindowComponent> u_UIWindow;
        public YIUIWindowComponent UIWindow => u_UIWindow;
        public EntityRef<YIUIViewComponent> u_UIView;
        public YIUIViewComponent UIView => u_UIView;
        public UnityEngine.UI.Button u_ComU_BackBtn;
        public UnityEngine.UI.Button u_ComU_RestartBtn;
        public UnityEngine.UI.Button u_ComU_HintBtn;
        public UITaskEventP0 u_EventBackBtnClick;
        public UITaskEventHandleP0 u_EventBackBtnClickHandle;
        public const string OnEventBackBtnClickInvoke = "GameViewComponent.OnEventBackBtnClickInvoke";

    }
}