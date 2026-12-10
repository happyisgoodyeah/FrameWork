using System.Globalization;
using YIUIFramework;

namespace ET.Client
{
    /// <summary>
    /// 关卡格交互逻辑
    /// </summary>
    [FriendOf(typeof(LevelSlotComponent))]
    public static partial class LevelSlotComponentSystem
    {
        /// <summary>
        /// 初始化关卡格
        /// </summary>
        /// <param name="self">关卡格</param>
        [EntitySystem]
        private static void YIUIInitialize(this LevelSlotComponent self)
        {
        }

        /// <summary>
        /// 销毁关卡格
        /// </summary>
        /// <param name="self">关卡格</param>
        [EntitySystem]
        private static void Destroy(this LevelSlotComponent self)
        {
        }

        /// <summary>
        /// 显示关卡序号和锁定或通关标记，并同步按钮可用状态。
        /// </summary>
        /// <param name="self">关卡格</param>
        /// <param name="isUnlocked">是否解锁</param>
        /// <param name="isPassed">是否通关</param>
        /// <param name="gridConfigId">进入关卡时使用的棋盘配置 ID。</param>
        /// <param name="levelNumber">从 1 开始、跨页连续的关卡序号。</param>
        public static void SetSlotState(this LevelSlotComponent self, bool isUnlocked, bool isPassed, int gridConfigId, int levelNumber)
        {
            self.IsUnlocked = isUnlocked;
            self.IsPassed = isPassed;
            self.GridConfigId = gridConfigId;
            self.u_ComU_MaskRect.gameObject.SetActive(!isUnlocked);
            self.u_ComU_LevelSlotBtn.enabled = isUnlocked;
            self.u_ComU_LevelSlotBtn.interactable = isUnlocked;
            self.u_ComU_IsPassRect.gameObject.SetActive(isPassed);
            self.u_ComU_LevelCountText.SetText(levelNumber.ToString(CultureInfo.InvariantCulture));
        }

        #region YIUIEvent开始

        /// <summary>
        /// 响应已解锁关卡的点击并切换到游戏视图
        /// </summary>
        /// <param name="self">关卡格</param>
        [YIUIInvoke(LevelSlotComponent.OnEventClickLevelInvoke)]
        private static async ETTask OnEventClickLevelInvoke(this LevelSlotComponent self)
        {
            if (!self.IsUnlocked)
            {
                await ETTask.CompletedTask;
                return;
            }

            Scene root = self.Root();
            Scene currentScene = root.CurrentScene();
            if (currentScene == null || currentScene.IsDisposed)
            {
                Log.Error("Puzzle scene is not prepared");
                return;
            }

            if (!currentScene.IsPuzzleViewReady())
            {
                Log.Error($"Puzzle scene is not ready: {currentScene.Name}");
                return;
            }

            EntityRef<LevelSlotComponent> selfRef = self;
            int gridConfigId = self.GridConfigId;
            Grid grid = await PuzzleLevelRuntimeHelper.StartLevelAsync(currentScene, gridConfigId);
            self = selfRef;
            if (grid == null || self == null)
            {
                return;
            }

            await self.DynamicEvent(root, new SelectLevelView_LevelSlotGoGrid()
            {
                GridConfigId = gridConfigId,
            });
        }

        #endregion YIUIEvent结束
    }
}
