using UnityEngine;

namespace ET.Client
{
    /// <summary>
    /// 当前关卡的场景、音乐、UI 主题与拼图落位特效资源
    /// </summary>
    [ComponentOf(typeof(Grid))]
    public class LevelView : Entity, IAwake, ILateUpdate, IDestroy
    {
        public bool IsInitialized { get; set; }
        /// <summary>实际播放的音频配置键，退出关卡时用它撤销本次音乐请求。</summary>
        public string MusicKey { get; set; }
        public SpriteRenderer Background { get; set; }
        public Transform BackgroundRoot { get; set; }
        public Camera BackgroundCamera { get; set; }
        public GameObject SceneObject { get; set; }
        public GameObject UIPrefab { get; set; }
        public GameObject UIObject { get; set; }
        public GameObject PlacementEffectPrefab { get; set; }
        public float PlacementEffectDuration { get; set; }
        public EntityRef<PuzzleView> LastPlacementView { get; set; }
    }
}
