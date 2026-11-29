using DG.Tweening;
using System.Collections.Generic;
using UnityEngine;

namespace ET.Client
{
    /// <summary>
    /// Puzzle 的场景表现组件，负责拼图主图片、碰撞体和预制体内结构节点绑定。
    /// </summary>
    [ComponentOf(typeof(Puzzle))]
    public class PuzzleView : Entity, IAwake<GameObject>, IDestroy
    {
        /// <summary>拼图场景结构和交互组件是否完整初始化</summary>
        public bool IsInitialized { get; set; }

        /// <summary>
        /// Puzzle 在场景中的根节点对象。
        /// </summary>
        public GameObject GameObject { get; set; }

        /// <summary>
        /// Puzzle 根节点的 Transform。
        /// </summary>
        public Transform Transform { get; set; }

        /// <summary>
        /// Puzzle 主图使用的 SpriteRenderer。
        /// </summary>
        public SpriteRenderer SpriteRenderer { get; set; }

        /// <summary>主图上播放待机和拎起动画的 Animator，静态拼图为空</summary>
        public Animator SpriteAnimator { get; set; }

        /// <summary>
        /// 用于和 Grid Slot 接触检测的多边形碰撞体。
        /// </summary>
        public PolygonCollider2D PolygonCollider2D { get; set; }

        /// <summary>
        /// 用于和 Grid 区域接触检测的主体碰撞体。
        /// </summary>
        public Collider2D BodyCollider2D { get; set; }

        /// <summary>
        /// Puzzle 预制体上的 Rigidbody2D。
        /// </summary>
        public Rigidbody2D Rigidbody2D { get; set; }

        /// <summary>
        /// 当前 Puzzle 原点格默认对应的 Slot 锚点。
        /// </summary>
        public Transform SlotAnchorTransform { get; set; }

        /// <summary>
        /// 当前 Puzzle prefab 中可用于匹配形状格的全部 Slot 锚点。
        /// </summary>
        public List<Transform> SlotAnchorTransforms { get; set; }

        /// <summary>
        /// 当前 Puzzle 表现层采用的移动模式。
        /// </summary>
        public PuzzleMoveMode MoveMode { get; set; }

        /// <summary>
        /// 当前用于驱动拼图旋转表现的 Tween。
        /// </summary>
        public Tweener RotationTween { get; set; }

        /// <summary>本次落位在当前拼图上创建的特效实例</summary>
        public GameObject PlacementEffectObject { get; set; }
    }
}
