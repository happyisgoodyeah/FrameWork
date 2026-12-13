using UnityEngine;

namespace ET.Client
{
    /// <summary>
    /// 加载章节主题与关卡特效并管理关卡表现实例
    /// </summary>
    [EntitySystemOf(typeof(LevelView))]
    public static partial class LevelViewSystem
    {
        private const int LevelMusicPriority = 20;

        /// <summary>初始化关卡表现引用，清除上次使用的音乐键。</summary>
        [EntitySystem]
        private static void Awake(this LevelView self)
        {
            self.IsInitialized = false;
            self.MusicKey = null;
            self.SceneObject = null;
            self.UIPrefab = null;
            self.UIObject = null;
            self.PlacementEffectPrefab = null;
            self.PlacementEffectDuration = 0f;
            self.LastPlacementView = default;
        }

        /// <summary>加载章节主题与落位特效，预载通关铃声，按当前场景主题播放音乐。</summary>
        /// <param name="self">当前关卡的表现组件</param>
        /// <param name="config">当前关卡配置</param>
        public static async ETTask LoadAsync(this LevelView self, GridConfig config)
        {
            EntityRef<LevelView> selfRef = self;
            Scene scene = self.Scene();
            ResourcesLoaderComponent loader = scene.GetComponent<ResourcesLoaderComponent>();
            PuzzleSceneRoot sceneRoot = scene.GetComponent<PuzzleSceneRoot>();
            ChapterThemeConfig theme = PuzzleCoreHelper.GetChapterTheme(config);
            Sprite gridBackground = null;
            if (!string.IsNullOrEmpty(theme.ThemeScenePrefabPath))
            {
                GameObject prefab = await loader.LoadAssetAsync<GameObject>(ResourceLocationHelper.ToAssetLocation(theme.ThemeScenePrefabPath));
                self = selfRef;
                if (self == null) return;
                self.SceneObject = UnityEngine.Object.Instantiate(prefab, sceneRoot.SceneRoot, false);
                self.SceneObject.name = "ThemeScene";
                if (self.SceneObject.TryGetComponent(out ReferenceCollector bindings))
                {
                    self.Background = bindings.Get<SpriteRenderer>("Background");
                    self.BackgroundRoot = bindings.Get<Transform>("BackgroundRoot");
                    self.BackgroundCamera = sceneRoot.GameCamera;
                    if (self.Background == null || self.Background.sprite == null || self.BackgroundRoot == null ||
                        self.BackgroundCamera == null || !self.BackgroundCamera.orthographic)
                    {
                        throw new UnityException($"主题缺少有效的背景绑定或正交相机: {theme.ThemeScenePrefabPath}");
                    }
                    self.FitBackground();
                    gridBackground = bindings.Get<Sprite>("GridBackground");
                    if (gridBackground == null)
                    {
                        throw new UnityException($"主题缺少 GridBackground 棋盘底图: {theme.ThemeScenePrefabPath}");
                    }
                }
            }

            self.GetParent<Grid>().GetComponent<GridView>().ApplyBackground(gridBackground);
            if (!string.IsNullOrEmpty(theme.ThemeUIPrefabPath))
            {
                GameObject prefab = await loader.LoadAssetAsync<GameObject>(ResourceLocationHelper.ToAssetLocation(theme.ThemeUIPrefabPath));
                self = selfRef;
                if (self == null) return;
                if (prefab.GetComponent<RectTransform>() == null)
                {
                    throw new UnityException($"主题 UI 预制体根节点必须是 RectTransform: {theme.ThemeUIPrefabPath}");
                }
                self.UIPrefab = prefab;
            }

            if (!string.IsNullOrEmpty(config.PlacementEffectPrefabPath))
            {
                GameObject prefab = await loader.LoadAssetAsync<GameObject>(ResourceLocationHelper.ToAssetLocation(config.PlacementEffectPrefabPath));
                self = selfRef;
                if (self == null) return;
                Animator animator = prefab.GetComponent<Animator>();
                AnimationClip[] clips = animator != null && animator.runtimeAnimatorController != null
                        ? animator.runtimeAnimatorController.animationClips : null;
                if (clips == null || clips.Length != 1 || clips[0].isLooping || clips[0].length <= 0f)
                {
                    throw new UnityException($"落位特效需要一个非循环的动画片段: {config.PlacementEffectPrefabPath}");
                }
                self.PlacementEffectDuration = clips[0].length;
                self.PlacementEffectPrefab = prefab;
            }
            // 提前载入铃声，使通关页首次打开时就能与入场动画同步播放。
            await loader.LoadAssetAsync<AudioClip>(AudioConfigCategory.Instance.Get(nameof(EAudioKeys.LevelComplete)).AudioNames[0]);
            self = selfRef;
            if (self == null) return;
            self.MusicKey = theme.MusicKey;
            if (string.IsNullOrEmpty(self.MusicKey) || AudioConfigCategory.Instance.GetOrDefault(self.MusicKey) == null)
            {
                Log.Warning($"章节 {theme.Id} 的背景音乐配置无效，使用默认关卡音乐。配置键为 {self.MusicKey}");
                self.MusicKey = nameof(EAudioKeys.bg1);
            }
            AudioMgr.Inst.PlayMusic(self.MusicKey, LevelMusicPriority, isConfig: true);
            self.IsInitialized = true;
        }

        /// <summary>相机移动或视口变化时保持背景覆盖画面</summary>
        [EntitySystem]
        private static void LateUpdate(this LevelView self)
        {
            if (self.BackgroundCamera != null) self.FitBackground();
        }

        /// <summary>按相机视口等比缩放主题并对齐背景中心</summary>
        private static void FitBackground(this LevelView self)
        {
            Camera camera = self.BackgroundCamera;
            Vector2 size = self.Background.sprite.bounds.size;
            float height = 2f * camera.orthographicSize;
            Vector3 scale = Vector3.one * Mathf.Max(height * camera.aspect / size.x, height / size.y);
            if (self.BackgroundRoot.localScale != scale) self.BackgroundRoot.localScale = scale;

            Vector3 offset = Vector3.ProjectOnPlane(camera.transform.position - self.Background.bounds.center, camera.transform.forward);
            if (offset != Vector3.zero) self.BackgroundRoot.position += offset;
        }

        /// <summary>在关卡 UI 打开时挂载主题装饰，复用本关已有的实例</summary>
        /// <param name="self">当前关卡的表现组件</param>
        /// <param name="parent">GameView 的主题 UI 挂点</param>
        public static void ShowUI(this LevelView self, RectTransform parent)
        {
            if (!self.IsInitialized) throw new UnityException("关卡主题资源尚未加载完成");
            if (self.UIPrefab == null) return;
            if (self.UIObject == null)
            {
                self.UIObject = UnityEngine.Object.Instantiate(self.UIPrefab, parent, false);
                self.UIObject.name = "ThemeUI";
            }
            else
            {
                self.UIObject.transform.SetParent(parent, false);
            }
        }

        /// <summary>关卡 UI 视图释放时清除主题实例，保留资源供再次打开使用</summary>
        /// <param name="self">当前关卡的表现组件</param>
        public static void ReleaseUI(this LevelView self)
        {
            if (self.UIObject == null) return;
            self.UIObject.SetActive(false);
            UnityEngine.Object.Destroy(self.UIObject);
            self.UIObject = null;
        }

        /// <summary>停止本关实际播放的音乐，释放主题、背景和特效资源引用。</summary>
        [EntitySystem]
        private static void Destroy(this LevelView self)
        {
            if (self.IsInitialized)
            {
                AudioMgr.Inst.StopMusic(self.MusicKey, LevelMusicPriority, isConfig: true);
            }
            self.MusicKey = null;
            self.IsInitialized = false;
            if (self.SceneObject != null)
            {
                self.SceneObject.SetActive(false);
                UnityEngine.Object.Destroy(self.SceneObject);
            }
            self.Background = null;
            self.BackgroundRoot = null;
            self.BackgroundCamera = null;
            self.ReleaseUI();
            self.SceneObject = null;
            self.UIObject = null;
            self.UIPrefab = null;
            self.PlacementEffectPrefab = null;
            self.PlacementEffectDuration = 0f;
            self.LastPlacementView = default;
        }
    }
}
