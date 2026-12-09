namespace ET.Client
{
    /// <summary>
    /// 保存通关进度和图鉴解锁后打开结算页，保留当前棋盘供玩家查看。
    /// </summary>
    [Event(SceneType.Current)]
    public class PuzzleLevelCompleted_ShowCompletionView : AEvent<Scene, PuzzleLevelCompleted>
    {
        /// <summary>
        /// 保存成功并播完最后一块拼图的落位效果后，显示该棋盘的通关页。
        /// </summary>
        /// <param name="scene">当前关卡逻辑场景</param>
        /// <param name="args">关卡完成事件</param>
        protected override async ETTask Run(Scene scene, PuzzleLevelCompleted args)
        {
            EntityRef<Grid> completedGrid = args.Grid;
            EntityRef<Scene> sceneRef = scene;
            Scene root = scene.Root();
            EntityRef<PuzzleView> landingViewRef = args.Grid.GetComponent<LevelView>().LastPlacementView;
            SaveResult saveResult;
            try
            {
                saveResult = await GameplaySaveHelper.CompleteLevelAsync(root.GetComponent<SaveManagerComponent>(), args.GridConfigId);
            }
            catch (System.Exception exception)
            {
                Log.Error($"保存关卡完成与图鉴解锁异常: gridConfigId={args.GridConfigId} {exception}");
                return;
            }

            if (saveResult != SaveResult.Success)
            {
                Log.Error($"保存关卡完成与图鉴解锁失败: gridConfigId={args.GridConfigId} result={saveResult}");
                return;
            }

            scene = sceneRef;
            Grid grid = completedGrid;
            if (scene == null || grid == null)
            {
                return;
            }

            PuzzleView landingView = landingViewRef;
            if (landingView != null)
            {
                await landingView.WaitForPlacementEffectAsync();
            }

            scene = sceneRef;
            grid = completedGrid;
            if (scene == null || grid == null)
            {
                return;
            }

            YIUIMgrComponent manager = scene.YIUIMgr();
            EntityRef<YIUIMgrComponent> managerRef = manager;
            long block = manager.BanLayerOptionForever();
            try
            {
                await scene.YIUIRoot().OpenPanelAsync<GameMainPanelPanelComponent, EGameMainPanelPanelViewEnum>(EGameMainPanelPanelViewEnum.CompletionView);
            }
            finally
            {
                managerRef.Entity?.RecoverLayerOptionForever(block);
            }
        }
    }
}
