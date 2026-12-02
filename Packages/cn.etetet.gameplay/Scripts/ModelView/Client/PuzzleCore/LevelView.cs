using UnityEngine;

namespace ET.Client
{
    /// <summary>
    /// 当前关卡的场景主题、UI 主题、落位与通关特效资源
    /// </summary>
    [ComponentOf(typeof(Grid))]
    public class LevelView : Entity, IAwake, ILateUpdate, IDestroy
    {
        public bool IsInitialized { get; set; }
        public SpriteRenderer Background { get; set; }
        public Transform BackgroundRoot { get; set; }
        public Camera BackgroundCamera { get; set; }
        public GameObject SceneObject { get; set; }
        public GameObject UIPrefab { get; set; }
        public GameObject UIObject { get; set; }
        public GameObject PlacementEffectPrefab { get; set; }
        public GameObject CompletionEffectPrefab { get; set; }
        public float PlacementEffectDuration { get; set; }
        public EntityRef<PuzzleView> LastPlacementView { get; set; }
    }
}
